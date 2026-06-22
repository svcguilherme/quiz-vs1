import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Question } from '../models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class QuestionService {
  private readonly baseUrl = `${environment.apiUrl}/question/search`;

  constructor(private readonly http: HttpClient) {}

  search(
    text?: string,
    category?: string,
    difficulty?: string
  ): Observable<Question[]> {
    let params = new HttpParams();

    if (text) {
      params = params.set('text', text);
    }
    if (category) {
      params = params.set('category', category);
    }
    if (difficulty) {
      params = params.set('difficulty', difficulty);
    }

    return this.http.get<Question[]>(this.baseUrl, { params });
  }
}
