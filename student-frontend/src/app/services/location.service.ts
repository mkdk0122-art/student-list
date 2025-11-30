import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environments';
export interface Country {
  countryId: number;
  countryName: string;
  countryCode: string;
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

@Injectable({
  providedIn: 'root'
})
export class LocationService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) { }

  getCountries(): Observable<Country[]> {
    return this.http.get<Country[]>(`${this.apiUrl}/locations/countries`);
  }

  getStates(countryId: number): Observable<State[]> {
    return this.http.get<State[]>(`${this.apiUrl}/locations/states/${countryId}`);
  }

  getCities(stateId: number): Observable<City[]> {
    return this.http.get<City[]>(`${this.apiUrl}/locations/cities/${stateId}`);
  }
}