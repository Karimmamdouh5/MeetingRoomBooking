namespace MeetingRoomBooking.Api.DTOs;

public sealed record BookingResponse(
    int Id, int RoomId, string Title, string BookedBy,
    DateTime StartTime, DateTime EndTime, DateTimeOffset CreatedAt);
