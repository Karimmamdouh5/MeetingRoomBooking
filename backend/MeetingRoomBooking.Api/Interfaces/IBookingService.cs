using MeetingRoomBooking.Api.DTOs;

namespace MeetingRoomBooking.Api.Interfaces;

public interface IBookingService
{
    Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct);
}
