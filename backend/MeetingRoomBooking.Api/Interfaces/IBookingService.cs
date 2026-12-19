using MeetingRoomBooking.Api.DTOs;

namespace MeetingRoomBooking.Api.Interfaces;

public interface IBookingService
{
    Task CancelAsync(int id, CancellationToken ct);
    Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct);
}
