import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ConversationRequest, ConversationResponse } from './gram-sahayak.models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5000/api';

  sendMessage(request: ConversationRequest): Observable<ConversationResponse> {
    return this.http.post<ConversationResponse>(`${this.baseUrl}/conversation/message`, request);
  }
}
