import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface EmailResponse {
  email: string;
  receivedAtUtc: string;
}

@Injectable({
  providedIn: 'root'
})
export class EmailService {

  private apiUrl = 'https://localhost:7046/api/email'; // תשני לפורט שלך

  constructor(private http: HttpClient) {}

  sendEmail(email: string): Observable<EmailResponse> {
    return this.http.post<EmailResponse>(this.apiUrl, { email });
  }
}