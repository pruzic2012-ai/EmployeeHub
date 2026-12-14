
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DepartmentReportService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/api/department-report`;

  generateReport(department: string): Observable<string> {
    return this.http.post(
      this.apiUrl,
      { department },
      { responseType: 'text' }
    );
  }
}
