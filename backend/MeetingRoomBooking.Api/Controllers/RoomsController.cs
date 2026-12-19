using MeetingRoomBooking.Api.DTOs;
using MeetingRoomBooking.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MeetingRoomBooking.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController(IRoomService rooms) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoomResponse>>> GetRooms(CancellationToken ct) =>
        Ok(await rooms.GetRoomsAsync(ct));

    [HttpGet("{id:int}/bookings")]
    public async Task<ActionResult<IReadOnlyList<BookingResponse>>> GetBookings(
        int id, [FromQuery, BindRequired] DateOnly date, CancellationToken ct) =>
        Ok(await rooms.GetBookingsAsync(id, date, ct));
}
