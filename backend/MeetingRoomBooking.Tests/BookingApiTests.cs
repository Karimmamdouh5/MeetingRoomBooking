using System.Net;
using System.Net.Http.Json;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.DTOs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace MeetingRoomBooking.Tests;

public sealed class BookingApiTests
{
    private const string Day = "2030-05-21";

    [Fact]
    public async Task Full_booking_flow_returns_expected_HTTP_statuses()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var rooms = await client.GetFromJsonAsync<List<RoomResponse>>("/api/rooms");
        Assert.Equal(5, rooms!.Count);

        Assert.Equal(HttpStatusCode.BadRequest,
            (await client.GetAsync("/api/rooms/1/bookings")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await client.GetAsync("/api/rooms/999/bookings?date=" + Day)).StatusCode);

        // Deliberately create later booking before earlier to verify schedule order.
        var later = await Post(client, 1, "12:00", "13:00");
        Assert.Equal(HttpStatusCode.Created, later.StatusCode);
        var first = await Post(client, 1, "10:00", "12:00");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var booking = (await first.Content.ReadFromJsonAsync<BookingResponse>())!;

        var conflict = await Post(client, 1, "11:00", "12:30");
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
        Assert.Contains("overlaps", (await conflict.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail!);

        Assert.Equal(HttpStatusCode.Created, (await Post(client, 2, "10:00", "12:00")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await Post(client, 1, "08:00", "13:00")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await Post(client, 1, "07:00", "08:00")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Post(client, 999, "09:00", "10:00")).StatusCode);

        var schedule = await client.GetFromJsonAsync<List<BookingResponse>>("/api/rooms/1/bookings?date=" + Day);
        Assert.Equal(2, schedule!.Count);
        Assert.Equal(booking.Id, schedule[0].Id);

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync("/api/bookings/" + booking.Id)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync("/api/bookings/" + booking.Id)).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await Post(client, 1, "10:00", "12:00")).StatusCode);
    }

    [Fact]
    public async Task Simultaneous_requests_for_same_slot_allow_only_one_booking()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var responses = await Task.WhenAll(
            Task.Run(() => Post(client, 1, "10:00", "12:00")),
            Task.Run(() => Post(client, 1, "10:00", "12:00")));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Conflict);
        var schedule = await client.GetFromJsonAsync<List<BookingResponse>>("/api/rooms/1/bookings?date=" + Day);
        Assert.Single(schedule!);
    }

    private static Task<HttpResponseMessage> Post(HttpClient client, int roomId, string start, string end) =>
        client.PostAsJsonAsync("/api/bookings", new
        {
            roomId,
            title = "Engineering sync",
            bookedBy = "Employee",
            startTime = Day + "T" + start + ":00",
            endTime = Day + "T" + end + ":00"
        });

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2030, 5, 20, 6, 0, 0, TimeSpan.Zero);
    }

    private sealed class TestApiFactory : WebApplicationFactory<Program>
    {
        private readonly string dbPath = Path.Combine(Path.GetTempPath(), $"meeting-{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.RemoveAll<AppDbContext>();
                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlite($"Data Source={dbPath};Default Timeout=10;Pooling=False"));
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider, FixedClock>();
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing && File.Exists(dbPath)) File.Delete(dbPath);
        }
    }
}
