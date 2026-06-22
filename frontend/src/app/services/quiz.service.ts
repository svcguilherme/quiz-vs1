import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  QuizListItem,
  QuizDetail,
  CreateQuiz,
  UpdateQuiz,
} from '../models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class QuizService {
  private readonly baseUrl = `${environment.apiUrl}/quiz`;

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<QuizListItem[]> {
    return this.http.get<QuizListItem[]>(this.baseUrl);
  }

  getById(id: string): Observable<QuizDetail> {
    return this.http.get<QuizDetail>(`${this.baseUrl}/${id}`);
  }

  create(quiz: CreateQuiz): Observable<QuizDetail> {
    return this.http.post<QuizDetail>(this.baseUrl, quiz);
  }

  update(id: string, quiz: UpdateQuiz): Observable<QuizDetail> {
    return this.http.put<QuizDetail>(`${this.baseUrl}/${id}`, quiz);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  duplicate(id: string): Observable<QuizDetail> {
    return this.http.post<QuizDetail>(
      `${this.baseUrl}/${id}/duplicate`,
      null
    );
  }
}
