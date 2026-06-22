import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Session,
  CreateSession,
  SessionPlay,
  SubmitAnswer,
  AnswerResult,
} from '../models';
import { SessionResult } from '../models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly baseUrl = `${environment.apiUrl}/session`;

  constructor(private readonly http: HttpClient) {}

  create(session: CreateSession): Observable<Session> {
    return this.http.post<Session>(this.baseUrl, session);
  }

  start(id: string): Observable<Session> {
    return this.http.post<Session>(
      `${this.baseUrl}/${id}/start`,
      null
    );
  }

  getPlayState(id: string): Observable<SessionPlay> {
    return this.http.get<SessionPlay>(`${this.baseUrl}/${id}`);
  }

  submitAnswer(id: string, answer: SubmitAnswer): Observable<AnswerResult> {
    return this.http.post<AnswerResult>(
      `${this.baseUrl}/${id}/answer`,
      answer
    );
  }

  complete(id: string): Observable<SessionResult> {
    return this.http.post<SessionResult>(
      `${this.baseUrl}/${id}/complete`,
      null
    );
  }

  getResults(id: string): Observable<SessionResult> {
    return this.http.get<SessionResult>(
      `${this.baseUrl}/${id}/results`
    );
  }
}
