using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.DTOs;
using MeetingRoomBooking.Api.Errors;
using MeetingRoomBooking.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Api.Services;

public sealed class RoomService(AppDbContext db) : IRoomService
{
    public async Task<IReadOnlyList<RoomResponse>> GetRoomsAsync(CancellationToken ct) =>
        await db.Rooms.AsNoTracking().OrderBy(r => r.Id)
            .Select(r => new RoomResponse(r.Id, r.Name, r.Capacity, r.Floor)).ToListAsync(ct);

    public async Task<IReadOnlyList<BookingResponse>> GetBookingsAsync(int roomId, DateOnly date, CancellationToken ct)
    {
        if (!await db.Rooms.AnyAsync(r => r.Id == roomId, ct))
            throw new ApiException(404, "The meeting room was not found.");

        var startOfDay = date.ToDateTime(TimeOnly.MinValue);
        var endOfDay = date.ToDateTime(TimeOnly.MaxValue);
        return await db.Bookings.AsNoTracking()
            .Where(b => b.RoomId == roomId && b.StartTime >= startOfDay && b.StartTime <= endOfDay)
            .OrderBy(b => b.StartTime).ThenBy(b => b.Id)
            .Select(b => new BookingResponse(b.Id, b.RoomId, b.Title, b.BookedBy,
                b.StartTime, b.EndTime, b.CreatedAt)).ToListAsync(ct);
    }
}
