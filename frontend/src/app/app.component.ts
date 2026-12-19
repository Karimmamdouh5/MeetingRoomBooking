import { Component, OnInit, inject } from '@angular/core';
import { Room } from './core/models';
import { MeetingApiService, apiErrorMessage } from './core/meeting-api.service';
import { RoomListComponent } from './rooms/room-list.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RoomListComponent],
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {
  private readonly api = inject(MeetingApiService);
  rooms: Room[] = [];
  selectedRoom: Room | null = null;
  roomsLoading = true;
  roomsError = '';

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
    this.selectedRoom = room;
  }
}
