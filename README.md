# Meeting Room Booking

An internal meeting-room booking application for DigitalHub's full-stack technical assessment. Employees can browse seeded rooms, select a room and date, make a reservation and cancel it. The backend prevents overlapping bookings, including simultaneous booking requests.

## Tech stack

- ASP.NET Core Web API / .NET 8, controllers and dependency injection
- EF Core 8 with a local SQLite database
- Angular 19, standalone components, reactive forms and RxJS
- xUnit plus ASP.NET Core TestServer integration tests
- Swagger / OpenAPI

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Node.js 22 LTS (22.x) with npm
- Git

No external database, database account or API key is required.

## Run locally

Open two terminals in the repository.

**Terminal 1 — Backend**

```bash
cd backend/MeetingRoomBooking.Api
dotnet restore
dotnet run
```

- API: http://localhost:5180/api/rooms
- Swagger: http://localhost:5180/swagger

On first start, EF Core creates `meeting-rooms.db` in the API working directory and seeds five rooms. The SQLite file is ignored by Git. Subsequent runs preserve bookings.

**Terminal 2 — Frontend**

```bash
cd frontend
npm ci
npm start
```

Open http://localhost:4200 in your browser. The API allows CORS for that origin. If you change the API URL, update the base URL in `frontend/src/app/core/meeting-api.service.ts`. If you change the frontend origin, update `FrontendOrigin` in the API's configuration.

## Project structure

```
MeetingRoomBooking/
├── backend/
│   ├── MeetingRoomBooking.sln
│   ├── MeetingRoomBooking.Api/
│   │   ├── Controllers/
│   │   ├── Data/
│   │   ├── DTOs/
│   │   ├── Entities/
│   │   ├── Errors/
│   │   ├── Interfaces/
│   │   └── Services/
│   └── MeetingRoomBooking.Tests/
├── frontend/
│   └── src/app/
│       ├── core/
│       ├── rooms/
│       ├── schedule/
│       └── booking-form/
└── README.md
```

A small layered application was chosen instead of splitting the API into many assembly projects. Controllers call service interfaces, services handle EF Core and business rules, DTOs define the public contract, and a central exception handler returns clear error messages. Tests are in a separate assembly.

## API endpoints

| Method | Path | Success response |
| --- | --- | --- |
| GET | `/api/rooms` | 200, all rooms |
| GET | `/api/rooms/{id}/bookings?date=2030-05-21` | 200, ordered schedule |
| POST | `/api/bookings` | 201, created booking |
| DELETE | `/api/bookings/{id}` | 204, booking removed |

Example body for POST (choose a future date):

```json
{
  "roomId": 1,
  "title": "Engineering sync",
  "bookedBy": "ali@example.com",
  "startTime": "2030-05-21T09:00:00",
  "endTime": "2030-05-21T10:00:00"
}
```

Validation errors return `400 Bad Request`; an overlapping booking returns `409 Conflict`. Unknown resources return `404 Not Found`. When SQLite cannot acquire a write lock within its timeout, the API returns `503 Service Unavailable` with a retry message. Errors use ASP.NET Core problem-details-shaped responses.

## Booking rules

1. Existing bookings must not overlap a requested booking for the same room. Adjacent intervals are allowed.
2. The end must be strictly after the start. The start cannot be in the past.
3. The start and end must fall on the same date within 08:00–20:00, inclusive.
4. The maximum duration is four hours, inclusive.

The overlap check uses half-open intervals: `existing.StartTime < requested.EndTime && requested.StartTime < existing.EndTime`. Room ID also has to match.

The SQLite serializable write transaction covers the overlap query and insertion together. A competing writer waits before checking the overlap so a slot cannot be claimed twice through this API. The integration test verifies simultaneous requests return one 201 and one 409.

The frontend validates required fields, order, office hours, past starts and maximum duration. The server remains authoritative, particularly when another employee reserves a slot after the schedule was loaded.

## Assumptions

- Booking timestamps are Cairo office wall-clock values (Africa/Cairo). Send ISO date/time values **without** UTC offsets. The API compares past times with the clock converted to the office zone; the frontend uses the same zone. Creation timestamps are UTC.
- All calendar days are bookable; the requirements do not restrict weekends or holidays.
- A cancelled booking is deleted and immediately frees its slot. Authentication, ownership checks and audit history are outside the assessment's scope.
- A non-existent room or booking returns 404. Room ID must be a positive integer.
- Meeting title and booked-by are required, trimmed, and restricted to 120 characters.
- The database is initialized automatically via `EnsureCreatedAsync`, which is appropriate for this disposable local assessment. It is not a substitute for production schema migrations.

## Run tests

From the repository root:

```bash
dotnet test backend/MeetingRoomBooking.sln
```

The suite includes 23 unit test cases covering all four booking rules and edge cases, plus two API integration tests backed by isolated SQLite databases. The integration tests cover seed data, scheduling order, booking, overlap, back-to-back bookings, invalid requests, cancellation and concurrent requests.

For the Angular production build:

```bash
cd frontend
npm ci
npm run build
```

## Further improvements

All mandatory requirements are implemented. The optional free-room search and Docker Compose were deliberately left out; the optional booking-rule tests are included. With more time, I would add authentication and ownership permissions, reversible cancellation and audit history, migrations, a configurable calendar including holidays, automated UI tests, a room-availability search, and Docker Compose. For a larger deployment I would evaluate a database with native range constraints or stronger multi-instance concurrency controls.

## Git history

Commits are separated by feature. Inspect them using:

```bash
git log --oneline --reverse
```

If you received this repository as a ZIP, extract the full folder including its hidden `.git` directory. To publish, create an empty GitHub repository (do not initialize it with another README), then run these commands inside the extracted project folder:

```bash
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO.git
git push -u origin main
```

The archive is not published automatically. Review the project, run it locally, and make any own changes in further commits before submission.
