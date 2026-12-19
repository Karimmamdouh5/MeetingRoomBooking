using MeetingRoomBooking.Api.DTOs;

namespace MeetingRoomBooking.Api.Interfaces;

public interface IRoomService
{
    Task<IReadOnlyList<RoomResponse>> GetRoomsAsync(CancellationToken ct);
    Task<IReadOnlyList<BookingResponse>> GetBookingsAsync(int roomId, DateOnly date, CancellationToken ct);
}
