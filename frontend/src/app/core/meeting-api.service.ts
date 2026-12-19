import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiProblem, Booking, CreateBookingRequest, Room } from './models';

@Injectable({ providedIn: 'root' })
export class MeetingApiService {
  private readonly http = inject(HttpClient);
  private readonly base = 'http://localhost:5180/api';

  getRooms(): Observable<Room[]> {
    return this.http.get<Room[]>(this.base + '/rooms');
  }

  getBookings(roomId: number, date: string): Observable<Booking[]> {
    return this.http.get<Booking[]>(this.base + '/rooms/' + roomId + '/bookings', {
      params: { date }
    });
  }

  createBooking(request: CreateBookingRequest): Observable<Booking> {
    return this.http.post<Booking>(this.base + '/bookings', request);
  }

  cancelBooking(id: number): Observable<void> {
    return this.http.delete<void>(this.base + '/bookings/' + id);
  }
}

export function apiErrorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0) return 'Cannot connect to the API. Check that the backend is running.';
    const problem = error.error as ApiProblem | null;
    if (problem?.errors) return Object.values(problem.errors).flat().join(' ');
    if (problem?.detail) return problem.detail;
    if (problem?.title) return problem.title;
    return 'Request failed (' + error.status + '). Please try again.';
  }
  return 'Something went wrong. Please try again.';
}
