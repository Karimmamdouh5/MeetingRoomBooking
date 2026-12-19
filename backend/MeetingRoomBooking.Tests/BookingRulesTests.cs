using MeetingRoomBooking.Api.Entities;
using MeetingRoomBooking.Api.Errors;
using MeetingRoomBooking.Api.Services;
using Xunit;

namespace MeetingRoomBooking.Tests;

public sealed class BookingRulesTests
{
    private static DateTime At(int hour, int minute = 0, int day = 20) => new(2030, 5, day, hour, minute, 0);

    [Theory]
    [InlineData(9, 11, true)]
    [InlineData(11, 13, true)]
    [InlineData(10, 12, true)]
    [InlineData(10, 11, true)]
    [InlineData(9, 13, true)]
    [InlineData(8, 10, false)]
    [InlineData(12, 14, false)]
    [InlineData(13, 14, false)]
    public void Overlap_handles_half_open_intervals(int start, int end, bool expected)
    {
        var existing = new Booking { RoomId = 1, StartTime = At(10), EndTime = At(12) };
        Assert.Equal(expected, BookingRules.Overlaps(1, At(start), At(end)).Compile()(existing));
    }

    [Fact]
    public void Same_slot_is_allowed_in_another_room()
    {
        var existing = new Booking { RoomId = 2, StartTime = At(10), EndTime = At(12) };
        Assert.False(BookingRules.Overlaps(1, At(10), At(12)).Compile()(existing));
    }

    [Theory]
    [InlineData(8, 12)]
    [InlineData(16, 20)]
    [InlineData(10, 11)]
    public void Valid_bookings_include_working_hour_boundaries(int start, int end) =>
        BookingRules.Validate(At(start), At(end), At(7));

    [Theory]
    [InlineData(10, 10)]
    [InlineData(11, 10)]
    [InlineData(7, 9)]
    [InlineData(19, 21)]
    [InlineData(10, 15)]
    public void Invalid_intervals_return_bad_request(int start, int end)
    {
        var error = Assert.Throws<ApiException>(() => BookingRules.Validate(At(start), At(end), At(6)));
        Assert.Equal(400, error.StatusCode);
    }

    [Fact]
    public void Four_hours_and_one_minute_is_rejected() =>
        Assert.Throws<ApiException>(() => BookingRules.Validate(At(8), At(12, 1), At(7)));

    [Fact]
    public void Past_start_is_rejected() =>
        Assert.Throws<ApiException>(() => BookingRules.Validate(At(10), At(12), At(10, 1)));

    [Fact]
    public void Booking_starting_now_is_allowed() =>
        BookingRules.Validate(At(10), At(11), At(10));

    [Fact]
    public void Cross_day_booking_is_rejected() =>
        Assert.Throws<ApiException>(() => BookingRules.Validate(At(19), At(8, 0, 21), At(7)));

    [Fact]
    public void Zoned_input_is_rejected() =>
        Assert.Throws<ApiException>(() => BookingRules.Validate(
            DateTime.SpecifyKind(At(10), DateTimeKind.Utc), At(12), At(7)));

    [Fact]
    public void Missing_dates_are_rejected() =>
        Assert.Throws<ApiException>(() => BookingRules.Validate(default, At(12), At(7)));
}
