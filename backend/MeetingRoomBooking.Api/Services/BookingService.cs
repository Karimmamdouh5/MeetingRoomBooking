using System.Data;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.DTOs;
using MeetingRoomBooking.Api.Entities;
using MeetingRoomBooking.Api.Errors;
using MeetingRoomBooking.Api.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Api.Services;

public sealed class BookingService(AppDbContext db, TimeProvider clock, TimeZoneInfo officeTimeZone)
    : IBookingService
{
    public async Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct)
    {
        if (request.RoomId <= 0 || string.IsNullOrWhiteSpace(request.Title) ||
            string.IsNullOrWhiteSpace(request.BookedBy) ||
            request.Title.Length > 120 || request.BookedBy.Length > 120)
            throw new ApiException(400, "Room, title and booked-by are required (title and booked-by max 120 characters).");

        var now = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), officeTimeZone).DateTime;
        BookingRules.Validate(request.StartTime, request.EndTime, now);

        try
        {
            // Microsoft.Data.Sqlite starts a non-deferred Serializable transaction.
            // The write lock spans both the overlap check and insert, preventing two
            // simultaneous requests from independently claiming the same slot.
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

            if (!await db.Rooms.AnyAsync(r => r.Id == request.RoomId, ct))
                throw new ApiException(404, "The meeting room was not found.");

            if (await db.Bookings.AnyAsync(BookingRules.Overlaps(
                request.RoomId, request.StartTime, request.EndTime), ct))
                throw new ApiException(409, "This time slot overlaps an existing booking in the selected room.");

            // Revalidate the start time in case the request waited for a database lock.
            BookingRules.Validate(request.StartTime, request.EndTime,
                TimeZoneInfo.ConvertTime(clock.GetUtcNow(), officeTimeZone).DateTime);

            var booking = new Booking
            {
                RoomId = request.RoomId,
                Title = request.Title.Trim(),
                BookedBy = request.BookedBy.Trim(),
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                CreatedAt = clock.GetUtcNow()
            };
            db.Bookings.Add(booking);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return new BookingResponse(booking.Id, booking.RoomId, booking.Title, booking.BookedBy,
                booking.StartTime, booking.EndTime, booking.CreatedAt);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode is 5 or 6)
        {
            throw new ApiException(503, "The booking database is busy. Please try again shortly.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: 5 or 6 })
        {
            throw new ApiException(503, "The booking database is busy. Please try again shortly.");
        }
    }
    public async Task CancelAsync(int id, CancellationToken ct)
    {
        var deleted = await db.Bookings.Where(b => b.Id == id).ExecuteDeleteAsync(ct);
        if (deleted == 0)
            throw new ApiException(404, "The booking was not found.");
    }
}
