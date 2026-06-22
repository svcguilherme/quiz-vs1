import { Component, inject, signal, computed } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { QuestionService } from '../../services/question.service';
import { Question } from '../../models';

@Component({
  selector: 'app-question-search',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="question-search-page">
      <h1>Buscar Perguntas</h1>

      <form
        class="search-filters"
        role="search"
        aria-label="Filtros de busca de perguntas"
        (ngSubmit)="onSearch()"
      >
        <div class="filter-row">
          <div class="filter-field">
            <label for="search-text">Buscar por texto</label>
            <input
              id="search-text"
              type="text"
              [ngModel]="searchText()"
              (ngModelChange)="searchText.set($event)"
              name="searchText"
              placeholder="Digite o texto da pergunta..."
              maxlength="200"
              aria-describedby="search-text-hint"
            />
            <span id="search-text-hint" class="hint">
              Entre 1 e 200 caracteres
            </span>
          </div>

          <div class="filter-field">
            <label for="filter-category">Categoria</label>
            <select
              id="filter-category"
              [ngModel]="selectedCategory()"
              (ngModelChange)="selectedCategory.set($event)"
              name="category"
              aria-label="Filtrar por categoria"
            >
              <option value="">Todas as categorias</option>
              @for (cat of categories(); track cat) {
                <option [value]="cat">{{ cat }}</option>
              }
            </select>
          </div>

          <div class="filter-field">
            <label for="filter-difficulty">Dificuldade</label>
            <select
              id="filter-difficulty"
              [ngModel]="selectedDifficulty()"
              (ngModelChange)="selectedDifficulty.set($event)"
              name="difficulty"
              aria-label="Filtrar por dificuldade"
            >
              <option value="">Todas as dificuldades</option>
              <option value="easy">Fácil</option>
              <option value="medium">Médio</option>
              <option value="hard">Difícil</option>
            </select>
          </div>

          <div class="filter-actions">
            <button type="submit" class="btn-search">
              Buscar
            </button>
            <button
              type="button"
              class="btn-clear"
              (click)="onClearFilters()"
            >
              Limpar
            </button>
          </div>
        </div>
      </form>

      <section aria-live="polite" aria-atomic="true" class="results-section">
        @if (loading()) {
          <p class="loading-message" role="status">Buscando perguntas...</p>
        } @else if (hasSearched() && results().length === 0) {
          <p class="empty-message" role="status">
            Nenhuma pergunta encontrada
          </p>
        } @else if (results().length > 0) {
          <table
            class="results-table"
            aria-label="Resultados da busca de perguntas"
          >
            <thead>
              <tr>
                <th scope="col">Enunciado</th>
                <th scope="col">Categoria</th>
                <th scope="col">Dificuldade</th>
              </tr>
            </thead>
            <tbody>
              @for (question of results(); track question.id) {
                <tr>
                  <td>{{ question.statement }}</td>
                  <td>{{ question.category }}</td>
                  <td>{{ getDifficultyLabel(question.difficulty) }}</td>
                </tr>
              }
            </tbody>
          </table>
          <p class="result-count" role="status">
            {{ results().length }} pergunta(s) encontrada(s)
          </p>
        }
      </section>
    </div>
  `,
  styles: `
    .question-search-page {
      max-width: 960px;
      margin: 0 auto;
      padding: 1.5rem;
    }

    h1 {
      margin-bottom: 1.5rem;
      font-size: 1.75rem;
      color: #1a1a1a;
    }

    .search-filters {
      background: #f8f9fa;
      border: 1px solid #dee2e6;
      border-radius: 8px;
      padding: 1.5rem;
      margin-bottom: 1.5rem;
    }

    .filter-row {
      display: flex;
      flex-wrap: wrap;
      gap: 1rem;
      align-items: flex-end;
    }

    .filter-field {
      display: flex;
      flex-direction: column;
      flex: 1;
      min-width: 180px;
    }

    .filter-field label {
      font-weight: 600;
      margin-bottom: 0.25rem;
      font-size: 0.875rem;
      color: #495057;
    }

    .filter-field input,
    .filter-field select {
      padding: 0.5rem 0.75rem;
      border: 1px solid #ced4da;
      border-radius: 4px;
      font-size: 1rem;
      line-height: 1.5;
      color: #212529;
      background-color: #fff;
    }

    .filter-field input:focus,
    .filter-field select:focus {
      border-color: #0d6efd;
      outline: 2px solid #0d6efd;
      outline-offset: 1px;
    }

    .hint {
      font-size: 0.75rem;
      color: #6c757d;
      margin-top: 0.25rem;
    }

    .filter-actions {
      display: flex;
      gap: 0.5rem;
      align-items: flex-end;
    }

    .btn-search,
    .btn-clear {
      padding: 0.5rem 1.25rem;
      border: none;
      border-radius: 4px;
      font-size: 1rem;
      cursor: pointer;
      line-height: 1.5;
    }

    .btn-search {
      background-color: #0d6efd;
      color: #fff;
    }

    .btn-search:hover {
      background-color: #0b5ed7;
    }

    .btn-search:focus-visible {
      outline: 2px solid #0d6efd;
      outline-offset: 2px;
    }

    .btn-clear {
      background-color: #6c757d;
      color: #fff;
    }

    .btn-clear:hover {
      background-color: #5c636a;
    }

    .btn-clear:focus-visible {
      outline: 2px solid #6c757d;
      outline-offset: 2px;
    }

    .results-section {
      margin-top: 1rem;
    }

    .loading-message {
      text-align: center;
      color: #6c757d;
      padding: 2rem;
    }

    .empty-message {
      text-align: center;
      color: #6c757d;
      padding: 2rem;
      background: #f8f9fa;
      border-radius: 8px;
      border: 1px dashed #dee2e6;
    }

    .results-table {
      width: 100%;
      border-collapse: collapse;
      border: 1px solid #dee2e6;
      border-radius: 8px;
      overflow: hidden;
    }

    .results-table thead {
      background-color: #e9ecef;
    }

    .results-table th {
      text-align: left;
      padding: 0.75rem 1rem;
      font-weight: 600;
      color: #495057;
      border-bottom: 2px solid #dee2e6;
    }

    .results-table td {
      padding: 0.75rem 1rem;
      border-bottom: 1px solid #dee2e6;
      color: #212529;
    }

    .results-table tbody tr:hover {
      background-color: #f8f9fa;
    }

    .result-count {
      margin-top: 0.75rem;
      font-size: 0.875rem;
      color: #6c757d;
    }
  `,
})
export default class QuestionSearchComponent {
  private readonly questionService = inject(QuestionService);

  // Filter state
  readonly searchText = signal('');
  readonly selectedCategory = signal('');
  readonly selectedDifficulty = signal('');

  // Results state
  readonly results = signal<Question[]>([]);
  readonly loading = signal(false);
  readonly hasSearched = signal(false);

  // Categories extracted from results (dynamic)
  readonly categories = signal<string[]>([]);

  private readonly difficultyLabels: Record<string, string> = {
    easy: 'Fácil',
    medium: 'Médio',
    hard: 'Difícil',
  };

  constructor() {
    this.loadCategories();
  }

  onSearch(): void {
    const text = this.searchText().trim();
    const category = this.selectedCategory();
    const difficulty = this.selectedDifficulty();

    // Validate text length (1-200 chars if provided)
    if (text && (text.length < 1 || text.length > 200)) {
      return;
    }

    this.loading.set(true);
    this.hasSearched.set(true);

    this.questionService
      .search(
        text || undefined,
        category || undefined,
        difficulty || undefined
      )
      .subscribe({
        next: (questions) => {
          this.results.set(questions);
          this.loading.set(false);
        },
        error: () => {
          this.results.set([]);
          this.loading.set(false);
        },
      });
  }

  onClearFilters(): void {
    this.searchText.set('');
    this.selectedCategory.set('');
    this.selectedDifficulty.set('');
    this.results.set([]);
    this.hasSearched.set(false);
  }

  getDifficultyLabel(difficulty: string): string {
    return this.difficultyLabels[difficulty] ?? difficulty;
  }

  private loadCategories(): void {
    // Load all questions to extract available categories
    this.questionService.search().subscribe({
      next: (questions) => {
        const uniqueCategories = [
          ...new Set(
            questions
              .map((q) => q.category)
              .filter((c): c is string => !!c)
          ),
        ].sort();
        this.categories.set(uniqueCategories);
      },
      error: () => {
        this.categories.set([]);
      },
    });
  }
}
