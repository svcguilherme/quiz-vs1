import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';

import { QuizService } from '../../services/quiz.service';
import { SessionService } from '../../services/session.service';
import { QuizListItem, CreateSession } from '../../models';

@Component({
  selector: 'app-session-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="session-create-container">
      <h1>Criar Sessão de Quiz</h1>
      <p class="description">
        Atribua um quiz a um candidato para iniciar uma avaliação.
      </p>

      <form
        [formGroup]="form"
        (ngSubmit)="onSubmit()"
        aria-label="Formulário de criação de sessão"
      >
        <!-- Quiz selection -->
        <div class="form-field">
          <label for="quizId">Quiz *</label>
          <select
            id="quizId"
            formControlName="quizId"
            aria-required="true"
            [attr.aria-invalid]="isFieldInvalid('quizId')"
            [attr.aria-describedby]="
              isFieldInvalid('quizId') ? 'quizId-error' : null
            "
          >
            <option value="" disabled>Selecione um quiz</option>
            @for (quiz of quizzes(); track quiz.id) {
              <option [value]="quiz.id">
                {{ quiz.title }} ({{ quiz.category }})
              </option>
            }
          </select>
          @if (isFieldInvalid('quizId')) {
            <span
              id="quizId-error"
              class="error-message"
              role="alert"
            >
              Selecione um quiz.
            </span>
          }
        </div>

        <!-- Candidate name -->
        <div class="form-field">
          <label for="candidateName">Nome do candidato *</label>
          <input
            id="candidateName"
            type="text"
            formControlName="candidateName"
            aria-required="true"
            [attr.aria-invalid]="isFieldInvalid('candidateName')"
            [attr.aria-describedby]="
              isFieldInvalid('candidateName')
                ? 'candidateName-error'
                : null
            "
            placeholder="Nome completo do candidato"
          />
          @if (isFieldInvalid('candidateName')) {
            <span
              id="candidateName-error"
              class="error-message"
              role="alert"
            >
              Nome do candidato é obrigatório.
            </span>
          }
        </div>

        <!-- Candidate email -->
        <div class="form-field">
          <label for="candidateEmail">E-mail do candidato *</label>
          <input
            id="candidateEmail"
            type="email"
            formControlName="candidateEmail"
            aria-required="true"
            [attr.aria-invalid]="isFieldInvalid('candidateEmail')"
            [attr.aria-describedby]="
              isFieldInvalid('candidateEmail')
                ? 'candidateEmail-error'
                : null
            "
            placeholder="email@exemplo.com"
          />
          @if (isFieldInvalid('candidateEmail')) {
            <span
              id="candidateEmail-error"
              class="error-message"
              role="alert"
            >
              @if (form.get('candidateEmail')?.errors?.['required']) {
                E-mail do candidato é obrigatório.
              } @else if (form.get('candidateEmail')?.errors?.['email']) {
                Formato de e-mail inválido.
              }
            </span>
          }
        </div>

        <!-- Time limit -->
        <div class="form-field">
          <label for="timeLimitMinutes">
            Tempo limite (minutos)
          </label>
          <input
            id="timeLimitMinutes"
            type="number"
            formControlName="timeLimitMinutes"
            [attr.aria-invalid]="isFieldInvalid('timeLimitMinutes')"
            [attr.aria-describedby]="'timeLimitMinutes-hint' +
              (isFieldInvalid('timeLimitMinutes')
                ? ' timeLimitMinutes-error'
                : '')"
            min="5"
            max="180"
          />
          <span id="timeLimitMinutes-hint" class="hint-text">
            Valor entre 5 e 180 minutos. Padrão: 30 minutos.
          </span>
          @if (isFieldInvalid('timeLimitMinutes')) {
            <span
              id="timeLimitMinutes-error"
              class="error-message"
              role="alert"
            >
              @if (form.get('timeLimitMinutes')?.errors?.['min']) {
                O tempo mínimo é 5 minutos.
              } @else if (form.get('timeLimitMinutes')?.errors?.['max']) {
                O tempo máximo é 180 minutos.
              }
            </span>
          }
        </div>

        <!-- Actions -->
        <div class="form-actions">
          <button
            type="button"
            class="btn-secondary"
            (click)="onCancel()"
          >
            Cancelar
          </button>
          <button
            type="submit"
            class="btn-primary"
            [disabled]="submitting()"
          >
            @if (submitting()) {
              Criando...
            } @else {
              Criar Sessão
            }
          </button>
        </div>

        @if (errorMessage()) {
          <div class="form-error" role="alert" aria-live="polite">
            {{ errorMessage() }}
          </div>
        }

        @if (successMessage()) {
          <div class="form-success" role="status" aria-live="polite">
            {{ successMessage() }}
          </div>
        }
      </form>
    </div>
  `,
  styles: `
    .session-create-container {
      max-width: 600px;
      margin: 2rem auto;
      padding: 1.5rem;
    }

    h1 {
      margin-bottom: 0.5rem;
      color: #1a1a2e;
    }

    .description {
      color: #555;
      margin-bottom: 1.5rem;
    }

    .form-field {
      margin-bottom: 1.25rem;
    }

    label {
      display: block;
      margin-bottom: 0.375rem;
      font-weight: 600;
      color: #333;
    }

    input,
    select {
      width: 100%;
      padding: 0.625rem 0.75rem;
      border: 1px solid #ccc;
      border-radius: 4px;
      font-size: 1rem;
      line-height: 1.5;
      transition: border-color 0.2s;
    }

    input:focus,
    select:focus {
      outline: 2px solid #2563eb;
      outline-offset: 2px;
      border-color: #2563eb;
    }

    input[aria-invalid='true'],
    select[aria-invalid='true'] {
      border-color: #dc2626;
    }

    .error-message {
      display: block;
      margin-top: 0.25rem;
      color: #dc2626;
      font-size: 0.875rem;
    }

    .hint-text {
      display: block;
      margin-top: 0.25rem;
      color: #666;
      font-size: 0.875rem;
    }

    .form-actions {
      display: flex;
      gap: 0.75rem;
      margin-top: 1.5rem;
    }

    .btn-primary,
    .btn-secondary {
      padding: 0.625rem 1.25rem;
      border: none;
      border-radius: 4px;
      font-size: 1rem;
      cursor: pointer;
      transition: background-color 0.2s;
    }

    .btn-primary {
      background-color: #2563eb;
      color: #fff;
    }

    .btn-primary:hover:not(:disabled) {
      background-color: #1d4ed8;
    }

    .btn-primary:disabled {
      background-color: #93c5fd;
      cursor: not-allowed;
    }

    .btn-secondary {
      background-color: #e5e7eb;
      color: #333;
    }

    .btn-secondary:hover {
      background-color: #d1d5db;
    }

    .form-error {
      margin-top: 1rem;
      padding: 0.75rem;
      background-color: #fef2f2;
      border: 1px solid #fecaca;
      border-radius: 4px;
      color: #dc2626;
    }

    .form-success {
      margin-top: 1rem;
      padding: 0.75rem;
      background-color: #f0fdf4;
      border: 1px solid #bbf7d0;
      border-radius: 4px;
      color: #16a34a;
    }
  `,
})
export default class SessionCreateComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly quizService = inject(QuizService);
  private readonly sessionService = inject(SessionService);
  private readonly router = inject(Router);

  quizzes = signal<QuizListItem[]>([]);
  submitting = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  form: FormGroup = this.fb.group({
    quizId: ['', [Validators.required]],
    candidateName: ['', [Validators.required]],
    candidateEmail: ['', [Validators.required, Validators.email]],
    timeLimitMinutes: [30, [Validators.min(5), Validators.max(180)]],
  });

  ngOnInit(): void {
    this.loadQuizzes();
  }

  isFieldInvalid(fieldName: string): boolean {
    const control = this.form.get(fieldName);
    return !!(control?.invalid && (control.dirty || control.touched));
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    const formValue = this.form.getRawValue();
    const payload: CreateSession = {
      quizId: formValue.quizId,
      candidateName: formValue.candidateName.trim(),
      candidateEmail: formValue.candidateEmail.trim(),
      timeLimitMinutes: formValue.timeLimitMinutes ?? 30,
    };

    this.sessionService.create(payload).subscribe({
      next: (session) => {
        this.submitting.set(false);
        this.successMessage.set(
          'Sessão criada com sucesso! Redirecionando...'
        );
        setTimeout(() => {
          this.router.navigate(['/sessions', session.id, 'play']);
        }, 1500);
      },
      error: (err) => {
        this.submitting.set(false);
        this.errorMessage.set(
          err.error?.title ??
            'Ocorreu um erro ao criar a sessão. Tente novamente.'
        );
      },
    });
  }

  onCancel(): void {
    this.router.navigate(['/quizzes']);
  }

  private loadQuizzes(): void {
    this.quizService.getAll().subscribe({
      next: (quizzes) => this.quizzes.set(quizzes),
      error: () =>
        this.errorMessage.set(
          'Erro ao carregar quizzes. Tente novamente.'
        ),
    });
  }
}
