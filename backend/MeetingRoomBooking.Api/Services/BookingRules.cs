using System.Linq.Expressions;
using MeetingRoomBooking.Api.Entities;
using MeetingRoomBooking.Api.Errors;

namespace MeetingRoomBooking.Api.Services;

public static class BookingRules
{
    public static readonly TimeOnly OpeningTime = new(8, 0);
    public static readonly TimeOnly ClosingTime = new(20, 0);
    public static readonly TimeSpan MaximumDuration = TimeSpan.FromHours(4);

    public static void Validate(DateTime start, DateTime end, DateTime now)
    {
        if (start.Kind != DateTimeKind.Unspecified || end.Kind != DateTimeKind.Unspecified)
            throw new ApiException(400, "Send meeting times as office-local date and time without a time zone offset.");
        if (start == default || end == default)
            throw new ApiException(400, "Start time and end time are required.");
        if (end <= start)
            throw new ApiException(400, "End time must be after start time.");
        if (start < now)
            throw new ApiException(400, "A booking cannot start in the past.");
        if (start.Date != end.Date)
            throw new ApiException(400, "Start and end must be on the same day.");
        if (TimeOnly.FromDateTime(start) < OpeningTime ||
            TimeOnly.FromDateTime(end) > ClosingTime)
            throw new ApiException(400, "Bookings must be within working hours (08:00–20:00).");
        if (end - start > MaximumDuration)
            throw new ApiException(400, "A booking cannot be longer than four hours.");
    }

    // Half-open intervals [start, end): adjacent bookings do not overlap.
    // Reuse this predicate in the EF query and unit tests to avoid divergent logic.
    public static Expression<Func<Booking, bool>> Overlaps(int roomId, DateTime start, DateTime end) =>
        booking => booking.RoomId == roomId &&
            booking.StartTime < end && start < booking.EndTime;
}
