import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environments';

export interface Attendance {
  attendanceId: number;
  studentId: number;
  attendanceDate: string;
  isPresent: boolean;
  remarks: string;
  createdDate: string;
  studentName?: string;
  studentEmail?: string;
  student?: any;
}

export interface CreateAttendance {
  studentId: number;
  attendanceDate: string;
  isPresent: boolean;
  remarks: string;
}

// Add this interface for updating attendance
export interface UpdateAttendance {
  studentId: number;
  attendanceDate: string;
  isPresent: boolean;
  remarks: string;
}

@Injectable({
  providedIn: 'root'
})
export class AttendanceService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) { }

  getAttendances(): Observable<Attendance[]> {
    return this.http.get<Attendance[]>(`${this.apiUrl}/attendances`);
  }

  getStudentAttendances(studentId: number): Observable<Attendance[]> {
    return this.http.get<Attendance[]>(`${this.apiUrl}/attendances/student/${studentId}`);
  }
  checkExistingAttendance(studentId: number, date: string): Observable<boolean> {
    return this.http.get<boolean>(`${this.apiUrl}/attendances/check?studentId=${studentId}&date=${date}`);
  }
  // Use this method - send data directly without wrapping
  createAttendance(attendance: CreateAttendance): Observable<Attendance> {
    return this.http.post<Attendance>(`${this.apiUrl}/attendances`, attendance);
  }

  // FIX: Change parameter type to UpdateAttendance (same as CreateAttendance but separate for clarity)
  updateAttendance(id: number, attendance: UpdateAttendance): Observable<any> {
    return this.http.put(`${this.apiUrl}/attendances/${id}`, attendance);
  }

  deleteAttendance(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/attendances/${id}`);
  }
}