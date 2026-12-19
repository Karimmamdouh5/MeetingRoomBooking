import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Room } from '../core/models';

@Component({
  selector: 'app-room-list',
  standalone: true,
  templateUrl: './room-list.component.html'
})
export class RoomListComponent {
  @Input({ required: true }) rooms: Room[] = [];
  @Input() selectedId: number | null = null;
  @Output() roomSelected = new EventEmitter<Room>();
}
