import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../environments/environments';

// student.service.ts
export interface Student {
  studentId: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  dateOfBirth: string;
  address: string;
  countryId: number;
  stateId: number;
  cityId: number;
  photoPath: string;
  certificatePath: string;
  countryName: string;
  stateName: string;
  cityName: string;
  createdDate?: string;
  updatedDate?: string;
  fullName?: string;
  age?: number;
}

export interface CreateStudent {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber: string;
  dateOfBirth: string;
  address: string;
  countryId: number;
  stateId: number;
  cityId: number;
  photo: File | null;
  certificate: File | null;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

@Injectable({
  providedIn: 'root'
})
export class StudentService {
  private apiUrl = `${environment.apiUrl}/students`;

  constructor(private http: HttpClient) { }

  // In student.service.ts - add this method
getDashboardStats(): Observable<{ totalStudents: number, recentStudents: Student[] }> {
  return this.http.get<ApiResponse<PagedResult<Student>>>(this.apiUrl, {
    params: new HttpParams()
      .set('page', '1')
      .set('pageSize', '1000')
      .set('sortBy', 'createdDate')
      .set('ascending', 'false')
  }).pipe(
    map(response => {
      if (!response.success) {
        throw new Error(response.message || 'Failed to fetch dashboard data');
      }
      return {
        totalStudents: response.data.totalCount,
        recentStudents: response.data.items.slice(0, 5)
      };
    })
  );
}

  // Option 1: Return only the items array (for backward compatibility)
  getStudents(page: number = 1, pageSize: number = 10, search: string = '', sortBy: string = 'firstName', ascending: boolean = true): Observable<Student[]> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString())
      .set('sortBy', sortBy)
      .set('ascending', ascending.toString());

    if (search) {
      params = params.set('search', search);
    }

    return this.http.get<ApiResponse<PagedResult<Student>>>(this.apiUrl, { params })
      .pipe(
        map(response => {
          if (!response.success) {
            throw new Error(response.message || 'Failed to fetch students');
          }
          return response.data.items; // Return only the items array
        })
      );
  }

  // Option 2: Return full paged result (if you need pagination info)
  getStudentsPaged(page: number = 1, pageSize: number = 10, search: string = '', sortBy: string = 'firstName', ascending: boolean = true): Observable<PagedResult<Student>> {
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString())
      .set('sortBy', sortBy)
      .set('ascending', ascending.toString());

    if (search) {
      params = params.set('search', search);
    }

    return this.http.get<ApiResponse<PagedResult<Student>>>(this.apiUrl, { params })
      .pipe(
        map(response => {
          if (!response.success) {
            throw new Error(response.message || 'Failed to fetch students');
          }
          return response.data; // Return the full paged result
        })
      );
  }

  // Keep the other methods the same...
  getStudent(id: number): Observable<Student> {
    return this.http.get<ApiResponse<Student>>(`${this.apiUrl}/${id}`)
      .pipe(
        map(response => {
          if (!response.success) {
            throw new Error(response.message || 'Student not found');
          }
          return response.data;
        })
      );
  }

  getStudentByEmail(email: string): Observable<Student> {
    return this.http.get<ApiResponse<Student>>(`${this.apiUrl}/by-email/${email}`)
      .pipe(
        map(response => {
          if (!response.success) {
            throw new Error(response.message || 'Student not found');
          }
          return response.data;
        })
      );
  }

  createStudent(studentData: CreateStudent): Observable<Student> {
    const formData = new FormData();
    
    formData.append('firstName', studentData.firstName);
    formData.append('lastName', studentData.lastName);
    formData.append('email', studentData.email);
    formData.append('password', studentData.password);
    formData.append('phoneNumber', studentData.phoneNumber || '');
    formData.append('dateOfBirth', studentData.dateOfBirth);
    formData.append('address', studentData.address || '');
    formData.append('countryId', studentData.countryId.toString());
    formData.append('stateId', studentData.stateId.toString());
    formData.append('cityId', studentData.cityId.toString());
    
    if (studentData.photo) {
      formData.append('photo', studentData.photo);
    }
    
    if (studentData.certificate) {
      formData.append('certificate', studentData.certificate);
    }

    return this.http.post<ApiResponse<Student>>(this.apiUrl, formData)
      .pipe(
        map(response => {
          if (!response.success) {
            throw new Error(response.message || 'Failed to create student');
          }
          return response.data;
        })
      );
  }

  updateStudent(id: number, studentData: CreateStudent): Observable<any> {
    const formData = new FormData();
    
    if (studentData.firstName) formData.append('firstName', studentData.firstName);
    if (studentData.lastName) formData.append('lastName', studentData.lastName);
    if (studentData.phoneNumber) formData.append('phoneNumber', studentData.phoneNumber);
    if (studentData.dateOfBirth) formData.append('dateOfBirth', studentData.dateOfBirth);
    if (studentData.address) formData.append('address', studentData.address);
    if (studentData.countryId) formData.append('countryId', studentData.countryId.toString());
    if (studentData.stateId) formData.append('stateId', studentData.stateId.toString());
    if (studentData.cityId) formData.append('cityId', studentData.cityId.toString());
    if (studentData.password) formData.append('password', studentData.password);
    
    if (studentData.photo) {
      formData.append('photo', studentData.photo);
    }
    if (studentData.certificate) {
      formData.append('certificate', studentData.certificate);
    }

    return this.http.put<ApiResponse<any>>(`${this.apiUrl}/${id}`, formData)
      .pipe(
        map(response => {
          if (!response.success) {
            throw new Error(response.message || 'Failed to update student');
          }
          return response.data;
        })
      );
  }

  deleteStudent(id: number): Observable<any> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/${id}`)
      .pipe(
        map(response => {
          if (!response.success) {
            throw new Error(response.message || 'Failed to delete student');
          }
          return response.data;
        })
      );
  }
}