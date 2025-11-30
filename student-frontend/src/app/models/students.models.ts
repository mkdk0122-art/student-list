// models/student.model.ts
export interface Student {
  studentId: number;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  countryId: number;
  stateId: number;
  cityId: number;
  photoPath: string;
  certificatePath: string;
  country?: Country;
  state?: State;
  city?: City;
}

export interface StudentCreate {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phone: string;
  countryId: number;
  stateId: number;
  cityId: number;
  photo: File | null;
  certificate: File | null;
}

// models/location.model.ts
export interface Country {
  countryId: number;
  countryName: string;
}

export interface State {
  stateId: number;
  stateName: string;
  countryId: number;
}

export interface City {
  cityId: number;
  cityName: string;
  stateId: number;
}

// models/attendance.model.ts
export interface Attendance {
 studentId: number,
  date: Date,
  isPresent: true
}

// models/auth.model.ts
export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  role: string;
  studentId: number;
}