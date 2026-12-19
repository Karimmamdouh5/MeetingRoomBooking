import { Component, EventEmitter, Input, Output, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Booking, Room } from '../core/models';
import { MeetingApiService, apiErrorMessage } from '../core/meeting-api.service';
import { officeNow } from '../core/office-time';

@Component({
  selector: 'app-booking-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './booking-form.component.html'
})
export class BookingFormComponent {
  private readonly api = inject(MeetingApiService);
  private readonly fb = inject(NonNullableFormBuilder);
  @Input({ required: true }) room!: Room;
  @Input({ required: true }) date = '';
  @Output() bookingCreated = new EventEmitter<Booking>();

  readonly form = this.fb.group({
    title: ['', [Validators.required, Validators.maxLength(120), Validators.pattern(/\S/)]],
    bookedBy: ['', [Validators.required, Validators.maxLength(120), Validators.pattern(/\S/)]],
    start: ['09:00', Validators.required],
    end: ['10:00', Validators.required]
  });
  saving = false;
  error = '';
  success = '';

  submit(): void {
    if (this.saving) return;
    this.error = '';
    this.success = '';
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      this.error = 'Please fill in every field correctly.';
      return;
    }

    const value = this.form.getRawValue();
    const start = this.date + 'T' + value.start + ':00';
    const end = this.date + 'T' + value.end + ':00';
    if (value.end <= value.start) {
      this.error = 'End time must be after start time.';
      return;
    }
    if (start < officeNow()) {
      this.error = 'A booking cannot start in the past.';
      return;
    }
    if (value.start < '08:00' || value.end > '20:00') {
      this.error = 'Bookings must be within working hours (08:00–20:00).';
      return;
    }
    const minutes = (time: string) => {
      const [hours, mins] = time.split(':').map(Number);
      return hours * 60 + mins;
    };
    if (minutes(value.end) - minutes(value.start) > 240) {
      this.error = 'A booking cannot be longer than four hours.';
      return;
    }

    const roomId = this.room.id;
    const roomName = this.room.name;
    this.saving = true;
    this.api.createBooking({
      roomId,
      title: value.title.trim(),
      bookedBy: value.bookedBy.trim(),
      startTime: start,
      endTime: end
    }).subscribe({
      next: booking => {
        this.saving = false;
        this.success = 'Booking created in ' + roomName + '.';
        this.form.patchValue({ title: '' });
        this.form.controls.title.markAsUntouched();
        this.form.controls.title.markAsPristine();
        this.bookingCreated.emit(booking);
      },
      error: error => {
        this.saving = false;
        this.error = apiErrorMessage(error);
      }
    });
  }
}
