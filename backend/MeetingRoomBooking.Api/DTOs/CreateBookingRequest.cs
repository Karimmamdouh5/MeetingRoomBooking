using System.ComponentModel.DataAnnotations;

namespace MeetingRoomBooking.Api.DTOs;

public sealed class CreateBookingRequest
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; init; }

    [Required, StringLength(120)]
    public string Title { get; init; } = string.Empty;

    [Required, StringLength(120)]
    public string BookedBy { get; init; } = string.Empty;

    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
}
