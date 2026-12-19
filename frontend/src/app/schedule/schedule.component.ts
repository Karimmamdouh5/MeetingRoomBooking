import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Booking } from '../core/models';

@Component({
  selector: 'app-schedule',
  standalone: true,
  templateUrl: './schedule.component.html'
})
export class ScheduleComponent {
  @Input({ required: true }) bookings: Booking[] = [];
  @Input() loading = false;
  @Input() error = '';
  @Input() cancellingId: number | null = null;
  @Output() bookingCancelled = new EventEmitter<Booking>();
}
