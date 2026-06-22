import { Component, inject, OnInit, signal } from '@angular/core';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import {
  ReactiveFormsModule,
  FormGroup,
  FormArray,
  FormControl,
  Validators,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';

import { QuizService } from '../../services/quiz.service';
import {
  QuestionFormComponent,
  QuestionFormGroup,
} from '../../shared/components/question-form/question-form.component';

interface QuizFormGroup {
  title: FormControl<string>;
  category: FormControl<string>;
  questions: FormArray<FormGroup<QuestionFormGroup>>;
}

@Component({
  selector: 'app-quiz-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, QuestionFormComponent],
  template: `
    <div class="quiz-form-container">
      <h1>{{ isEditMode() ? 'Editar Quiz' : 'Criar Quiz' }}</h1>

      @if (loading()) {
        <p role="status" aria-live="polite">Carregando...</p>
      } @else {
        <form
          [formGroup]="form"
          (ngSubmit)="onSubmit()"
          novalidate
          aria-label="Formulário de quiz"
        >
          <div class="form-group">
            <label for="title">Título *</label>
            <input
              type="text"
              id="title"
              formControlName="title"
              [attr.aria-invalid]="form.controls.title.invalid && form.controls.title.touched"
              aria-describedby="title-error"
              maxlength="150"
            />
            @if (form.controls.title.invalid && form.controls.title.touched) {
              <span id="title-error" class="error-message" role="alert">
                @if (form.controls.title.errors?.['required']) {
                  Título é obrigatório.
                } @else if (form.controls.title.errors?.['maxlength']) {
                  Título deve ter no máximo 150 caracteres.
                }
              </span>
            }
          </div>

          <div class="form-group">
            <label for="category">Categoria *</label>
            <input
              type="text"
              id="category"
              formControlName="category"
              [attr.aria-invalid]="form.controls.category.invalid && form.controls.category.touched"
              aria-describedby="category-error"
            />
            @if (form.controls.category.invalid && form.controls.category.touched) {
              <span id="category-error" class="error-message" role="alert">
                Categoria é obrigatória.
              </span>
            }
          </div>

          <section aria-labelledby="questions-heading">
            <h2 id="questions-heading">
              Perguntas ({{ questionsArray.length }}/50)
            </h2>

            @if (questionsArray.length === 0) {
              <p class="error-message" role="alert">
                Adicione pelo menos uma pergunta.
              </p>
            }

            @for (question of questionsArray.controls; track question; let i = $index) {
              <app-question-form
                [form]="question"
                [index]="i"
                (remove)="removeQuestion(i)"
              />
            }

            <button
              type="button"
              class="btn-add-question"
              (click)="addQuestion()"
              [disabled]="questionsArray.length >= 50"
              aria-label="Adicionar pergunta"
            >
              + Adicionar Pergunta
            </button>
          </section>

          @if (submitError()) {
            <div class="submit-error" role="alert">
              {{ submitError() }}
            </div>
          }

          <div class="form-actions">
            <button
              type="submit"
              class="btn-submit"
              [disabled]="submitting()"
              aria-label="Salvar quiz"
            >
              @if (submitting()) {
                Salvando...
              } @else {
                {{ isEditMode() ? 'Atualizar Quiz' : 'Criar Quiz' }}
              }
            </button>

            <a
              routerLink="/quizzes"
              class="btn-cancel"
              aria-label="Cancelar e voltar para lista de quizzes"
            >
              Cancelar
            </a>
          </div>
        </form>
      }
    </div>
  `,
  styles: [`
    .quiz-form-container {
      max-width: 800px;
      margin: 0 auto;
      padding: 1.5rem;
    }

    h1 {
      margin-bottom: 1.5rem;
      color: #333;
    }

    h2 {
      margin-bottom: 1rem;
      color: #555;
    }

    .form-group {
      margin-bottom: 1rem;
    }

    .form-group label {
      display: block;
      font-weight: 600;
      margin-bottom: 0.25rem;
    }

    .form-group input[type="text"] {
      width: 100%;
      padding: 0.5rem;
      border: 1px solid #ccc;
      border-radius: 4px;
      font-size: 1rem;
    }

    .form-group input[aria-invalid="true"] {
      border-color: #d32f2f;
    }

    .error-message {
      color: #d32f2f;
      font-size: 0.85rem;
      margin-top: 0.25rem;
      display: block;
    }

    .btn-add-question {
      background: #388e3c;
      color: white;
      border: none;
      border-radius: 4px;
      padding: 0.75rem 1.5rem;
      cursor: pointer;
      font-size: 1rem;
      margin-top: 1rem;
    }

    .btn-add-question:disabled {
      background: #ccc;
      cursor: not-allowed;
    }

    .form-actions {
      display: flex;
      gap: 1rem;
      margin-top: 2rem;
      padding-top: 1rem;
      border-top: 1px solid #e0e0e0;
    }

    .btn-submit {
      background: #1976d2;
      color: white;
      border: none;
      border-radius: 4px;
      padding: 0.75rem 1.5rem;
      cursor: pointer;
      font-size: 1rem;
    }

    .btn-submit:disabled {
      background: #ccc;
      cursor: not-allowed;
    }

    .btn-cancel {
      background: #757575;
      color: white;
      border: none;
      border-radius: 4px;
      padding: 0.75rem 1.5rem;
      cursor: pointer;
      font-size: 1rem;
      text-decoration: none;
      display: inline-flex;
      align-items: center;
    }

    .submit-error {
      background: #ffebee;
      border: 1px solid #d32f2f;
      border-radius: 4px;
      padding: 0.75rem;
      color: #d32f2f;
      margin-top: 1rem;
    }
  `],
})
export default class QuizFormComponent implements OnInit {
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly quizService = inject(QuizService);

  readonly isEditMode = signal(false);
  readonly loading = signal(false);
  readonly submitting = signal(false);
  readonly submitError = signal<string | null>(null);

  private quizId: string | null = null;

  readonly form = new FormGroup<QuizFormGroup>({
    title: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(150)],
    }),
    category: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    questions: new FormArray<FormGroup<QuestionFormGroup>>(
      [QuestionFormComponent.createQuestionGroup()],
      { validators: [this.questionsValidator] }
    ),
  });

  get questionsArray(): FormArray<FormGroup<QuestionFormGroup>> {
    return this.form.controls.questions;
  }

  ngOnInit(): void {
    this.quizId = this.route.snapshot.paramMap.get('id');
    if (this.quizId) {
      this.isEditMode.set(true);
      this.loadQuiz(this.quizId);
    }
  }

  addQuestion(): void {
    if (this.questionsArray.length >= 50) return;
    this.questionsArray.push(
      QuestionFormComponent.createQuestionGroup()
    );
  }

  removeQuestion(index: number): void {
    this.questionsArray.removeAt(index);
  }

  onSubmit(): void {
    this.markAllAsTouched();
    if (!this.isFormValid()) return;

    this.submitting.set(true);
    this.submitError.set(null);

    const payload = this.buildPayload();

    const request$ = this.isEditMode()
      ? this.quizService.update(this.quizId!, payload)
      : this.quizService.create(payload);

    request$.subscribe({
      next: () => {
        this.submitting.set(false);
        this.router.navigate(['/quizzes']);
      },
      error: (err) => {
        this.submitting.set(false);
        const message =
          err.error?.title ??
          'Ocorreu um erro ao salvar o quiz. Tente novamente.';
        this.submitError.set(message);
      },
    });
  }

  private loadQuiz(id: string): void {
    this.loading.set(true);
    this.quizService.getById(id).subscribe({
      next: (quiz) => {
        this.form.controls.title.setValue(quiz.title);
        this.form.controls.category.setValue(quiz.category);

        this.questionsArray.clear();
        quiz.questions.forEach((q) => {
          const questionGroup =
            QuestionFormComponent.createQuestionGroup(
              q.statement,
              q.difficulty,
              q.options.map((o) => ({
                text: o.text,
                isCorrect: o.isCorrect,
              }))
            );
          this.questionsArray.push(questionGroup);
        });

        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.submitError.set(
          'Não foi possível carregar o quiz. Verifique se o quiz existe.'
        );
      },
    });
  }

  private buildPayload(): {
    title: string;
    category: string;
    questions: {
      statement: string;
      difficulty: string;
      options: { text: string; isCorrect: boolean }[];
    }[];
  } {
    const formValue = this.form.getRawValue();
    return {
      title: formValue.title.trim(),
      category: formValue.category.trim(),
      questions: formValue.questions.map((q) => ({
        statement: q.statement.trim(),
        difficulty: q.difficulty,
        options: q.options.map((o) => ({
          text: o.text.trim(),
          isCorrect: o.isCorrect,
        })),
      })),
    };
  }

  private isFormValid(): boolean {
    if (this.form.invalid) return false;
    if (this.questionsArray.length === 0) return false;

    // Validate each question has exactly one correct answer
    for (const question of this.questionsArray.controls) {
      const options = question.controls.options.controls;
      const correctCount = options.filter(
        (o) => o.controls.isCorrect.value
      ).length;
      if (correctCount !== 1) return false;
    }

    return true;
  }

  private markAllAsTouched(): void {
    this.form.markAllAsTouched();
    this.questionsArray.controls.forEach((question) => {
      question.controls.options.controls.forEach((option) => {
        option.controls.isCorrect.markAsTouched();
      });
    });
  }

  private questionsValidator(
    control: AbstractControl
  ): ValidationErrors | null {
    const array = control as FormArray;
    if (array.length < 1) return { minQuestions: true };
    if (array.length > 50) return { maxQuestions: true };
    return null;
  }
}
