import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

interface LoginRequest {
  username: string;
  password: string;
}

interface LoginResponse {
  token: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

 private apiUrl = `${environment.apiUrl}/api/Auth/login`;

  constructor(private http: HttpClient) {}

  login(username: string, password: string): Observable<LoginResponse> {

    const request: LoginRequest = {
      username,
      password
    };

    return this.http.post<LoginResponse>(this.apiUrl, request);
  }
}