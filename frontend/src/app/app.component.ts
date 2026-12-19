import { Component, OnInit, inject } from '@angular/core';
import { Booking, Room } from './core/models';
import { MeetingApiService, apiErrorMessage } from './core/meeting-api.service';
import { Subscription } from 'rxjs';
import { officeNow } from './core/office-time';
import { BookingFormComponent } from './booking-form/booking-form.component';
import { ScheduleComponent } from './schedule/schedule.component';
import { RoomListComponent } from './rooms/room-list.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RoomListComponent, ScheduleComponent, BookingFormComponent],
  templateUrl: './app.component.html'
  selectDate(value: string): void {
    if (!value) return;
    this.cancellationError = '';
    this.date = value;
    this.loadSchedule();
  }

  onBookingCreated(booking: Booking): void {
    if (booking.roomId === this.selectedRoom?.id && booking.startTime.slice(0, 10) === this.date)
      this.loadSchedule();
  }

  cancelBooking(booking: Booking): void {
    if (this.cancellingId !== null || !window.confirm('Cancel "' + booking.title + '"?')) return;
    this.cancellationError = '';
    this.cancellingId = booking.id;
    this.api.cancelBooking(booking.id).subscribe({
      next: () => {
        this.cancellingId = null;
        if (booking.roomId === this.selectedRoom?.id && booking.startTime.slice(0, 10) === this.date)
          this.loadSchedule();
      },
      error: error => {
        this.cancellingId = null;
        this.cancellationError = apiErrorMessage(error);
      }
    });
  }

  loadSchedule(): void {
    this.scheduleRequest?.unsubscribe();
    this.bookings = [];
    this.scheduleError = '';
    this.scheduleLoading = false;
    if (!this.selectedRoom) return;
    this.scheduleLoading = true;
    this.scheduleRequest = this.api.getBookings(this.selectedRoom.id, this.date).subscribe({
      next: bookings => {
        this.bookings = bookings;
        this.scheduleLoading = false;
      },
      error: error => {
        this.scheduleError = apiErrorMessage(error);
        this.scheduleLoading = false;
      }
    });
  }
})
export class AppComponent implements OnInit {
  private readonly api = inject(MeetingApiService);
  rooms: Room[] = [];
  selectedRoom: Room | null = null;
  roomsLoading = true;
  roomsError = '';
  date = officeNow().slice(0, 10);
  bookings: Booking[] = [];
  scheduleLoading = false;
  scheduleError = '';
  cancellationError = '';
  cancellingId: number | null = null;
  private scheduleRequest?: Subscription;

  ngOnInit(): void {
    this.loadRooms();
  }

  loadRooms(): void {
    this.roomsLoading = true;
    this.roomsError = '';
    this.api.getRooms().subscribe({
      next: rooms => {
        this.rooms = rooms;
        this.roomsLoading = false;
        this.selectRoom(rooms.find(room => room.id === this.selectedRoom?.id) ?? rooms[0] ?? null);
      },
      error: error => {
        this.roomsError = apiErrorMessage(error);
        this.roomsLoading = false;
      }
    });
  }

  selectRoom(room: Room | null): void {
    this.cancellationError = '';
    this.selectedRoom = room;
    this.loadSchedule();
  }
  selectDate(value: string): void {
    if (!value) return;
    this.cancellationError = '';
    this.date = value;
    this.loadSchedule();
  }

  onBookingCreated(booking: Booking): void {
    if (booking.roomId === this.selectedRoom?.id && booking.startTime.slice(0, 10) === this.date)
      this.loadSchedule();
  }

  cancelBooking(booking: Booking): void {
    if (this.cancellingId !== null || !window.confirm('Cancel "' + booking.title + '"?')) return;
    this.cancellationError = '';
    this.cancellingId = booking.id;
    this.api.cancelBooking(booking.id).subscribe({
      next: () => {
        this.cancellingId = null;
        if (booking.roomId === this.selectedRoom?.id && booking.startTime.slice(0, 10) === this.date)
          this.loadSchedule();
      },
      error: error => {
        this.cancellingId = null;
        this.cancellationError = apiErrorMessage(error);
      }
    });
  }

  loadSchedule(): void {
    this.scheduleRequest?.unsubscribe();
    this.bookings = [];
    this.scheduleError = '';
    this.scheduleLoading = false;
    if (!this.selectedRoom) return;
    this.scheduleLoading = true;
    this.scheduleRequest = this.api.getBookings(this.selectedRoom.id, this.date).subscribe({
      next: bookings => {
        this.bookings = bookings;
        this.scheduleLoading = false;
      },
      error: error => {
        this.scheduleError = apiErrorMessage(error);
        this.scheduleLoading = false;
      }
    });
  }
}
