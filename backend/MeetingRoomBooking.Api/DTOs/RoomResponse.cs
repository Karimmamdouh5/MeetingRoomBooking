namespace MeetingRoomBooking.Api.DTOs;

public sealed record RoomResponse(int Id, string Name, int Capacity, int Floor);
