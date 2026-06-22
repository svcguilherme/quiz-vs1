import { Component, input, output } from '@angular/core';
import {
  ReactiveFormsModule,
  FormGroup,
  FormArray,
  FormControl,
  Validators,
} from '@angular/forms';

export interface QuestionFormGroup {
  statement: FormControl<string>;
  difficulty: FormControl<string>;
  options: FormArray<FormGroup<OptionFormGroup>>;
}

export interface OptionFormGroup {
  text: FormControl<string>;
  isCorrect: FormControl<boolean>;
}

@Component({
  selector: 'app-question-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <fieldset class="question-fieldset">
      <legend>Pergunta {{ index() + 1 }}</legend>

      <div class="form-group">
        <label [attr.for]="'statement-' + index()">Enunciado *</label>
        <textarea
          [id]="'statement-' + index()"
          [formControl]="form().controls.statement"
          rows="3"
          [attr.aria-invalid]="form().controls.statement.invalid && form().controls.statement.touched"
          [attr.aria-describedby]="'statement-error-' + index()"
        ></textarea>
        @if (form().controls.statement.invalid && form().controls.statement.touched) {
          <span
            [id]="'statement-error-' + index()"
            class="error-message"
            role="alert"
          >
            @if (form().controls.statement.errors?.['required']) {
              Enunciado é obrigatório.
            } @else if (form().controls.statement.errors?.['maxlength']) {
              Enunciado deve ter no máximo 1000 caracteres.
            }
          </span>
        }
      </div>

      <div class="form-group">
        <label [attr.for]="'difficulty-' + index()">Dificuldade *</label>
        <select
          [id]="'difficulty-' + index()"
          [formControl]="form().controls.difficulty"
          [attr.aria-invalid]="form().controls.difficulty.invalid && form().controls.difficulty.touched"
          [attr.aria-describedby]="'difficulty-error-' + index()"
        >
          <option value="">Selecione...</option>
          <option value="easy">Fácil</option>
          <option value="medium">Médio</option>
          <option value="hard">Difícil</option>
        </select>
        @if (form().controls.difficulty.invalid && form().controls.difficulty.touched) {
          <span
            [id]="'difficulty-error-' + index()"
            class="error-message"
            role="alert"
          >
            Dificuldade é obrigatória.
          </span>
        }
      </div>

      <fieldset class="options-fieldset">
        <legend>Opções de Resposta (mín. 2, máx. 5)</legend>

        @for (option of optionsArray.controls; track option; let i = $index) {
          <div class="option-row">
            <div class="option-input-group">
              <label [attr.for]="'option-text-' + index() + '-' + i">
                Opção {{ i + 1 }} *
              </label>
              <input
                type="text"
                [id]="'option-text-' + index() + '-' + i"
                [formControl]="option.controls.text"
                [attr.aria-invalid]="option.controls.text.invalid && option.controls.text.touched"
                [attr.aria-describedby]="'option-text-error-' + index() + '-' + i"
              />
              @if (option.controls.text.invalid && option.controls.text.touched) {
                <span
                  [id]="'option-text-error-' + index() + '-' + i"
                  class="error-message"
                  role="alert"
                >
                  @if (option.controls.text.errors?.['required']) {
                    Texto da opção é obrigatório.
                  } @else if (option.controls.text.errors?.['maxlength']) {
                    Texto deve ter no máximo 500 caracteres.
                  }
                </span>
              }
            </div>

            <div class="option-correct-group">
              <label [attr.for]="'option-correct-' + index() + '-' + i">
                <input
                  type="radio"
                  [id]="'option-correct-' + index() + '-' + i"
                  [name]="'correct-answer-' + index()"
                  [checked]="option.controls.isCorrect.value"
                  (change)="setCorrectOption(i)"
                  [attr.aria-label]="'Marcar opção ' + (i + 1) + ' como correta'"
                />
                Correta
              </label>
            </div>

            <button
              type="button"
              class="btn-remove-option"
              (click)="removeOption(i)"
              [disabled]="optionsArray.length <= 2"
              [attr.aria-label]="'Remover opção ' + (i + 1)"
            >
              ✕
            </button>
          </div>
        }

        @if (hasCorrectAnswerError()) {
          <span class="error-message" role="alert">
            Selecione exatamente uma resposta correta.
          </span>
        }

        <button
          type="button"
          class="btn-add-option"
          (click)="addOption()"
          [disabled]="optionsArray.length >= 5"
          aria-label="Adicionar opção de resposta"
        >
          + Adicionar Opção
        </button>
      </fieldset>

      <button
        type="button"
        class="btn-remove-question"
        (click)="remove.emit()"
        [attr.aria-label]="'Remover pergunta ' + (index() + 1)"
      >
        Remover Pergunta
      </button>
    </fieldset>
  `,
  styles: [`
    .question-fieldset {
      border: 1px solid #ccc;
      border-radius: 8px;
      padding: 1rem;
      margin-bottom: 1rem;
    }

    .form-group {
      margin-bottom: 0.75rem;
    }

    .form-group label {
      display: block;
      font-weight: 600;
      margin-bottom: 0.25rem;
    }

    .form-group textarea,
    .form-group select {
      width: 100%;
      padding: 0.5rem;
      border: 1px solid #ccc;
      border-radius: 4px;
      font-size: 1rem;
    }

    .form-group textarea[aria-invalid="true"],
    .form-group select[aria-invalid="true"] {
      border-color: #d32f2f;
    }

    .options-fieldset {
      border: 1px solid #e0e0e0;
      border-radius: 6px;
      padding: 0.75rem;
      margin-bottom: 0.75rem;
    }

    .option-row {
      display: flex;
      align-items: flex-start;
      gap: 0.5rem;
      margin-bottom: 0.5rem;
    }

    .option-input-group {
      flex: 1;
    }

    .option-input-group input[type="text"] {
      width: 100%;
      padding: 0.5rem;
      border: 1px solid #ccc;
      border-radius: 4px;
      font-size: 1rem;
    }

    .option-input-group input[aria-invalid="true"] {
      border-color: #d32f2f;
    }

    .option-correct-group {
      display: flex;
      align-items: center;
      padding-top: 1.5rem;
    }

    .option-correct-group label {
      display: flex;
      align-items: center;
      gap: 0.25rem;
      cursor: pointer;
      white-space: nowrap;
    }

    .btn-remove-option {
      margin-top: 1.5rem;
      background: #f44336;
      color: white;
      border: none;
      border-radius: 4px;
      width: 2rem;
      height: 2rem;
      cursor: pointer;
      font-size: 0.9rem;
    }

    .btn-remove-option:disabled {
      background: #ccc;
      cursor: not-allowed;
    }

    .btn-add-option {
      margin-top: 0.5rem;
      background: #1976d2;
      color: white;
      border: none;
      border-radius: 4px;
      padding: 0.5rem 1rem;
      cursor: pointer;
      font-size: 0.9rem;
    }

    .btn-add-option:disabled {
      background: #ccc;
      cursor: not-allowed;
    }

    .btn-remove-question {
      background: #d32f2f;
      color: white;
      border: none;
      border-radius: 4px;
      padding: 0.5rem 1rem;
      cursor: pointer;
      font-size: 0.9rem;
      margin-top: 0.5rem;
    }

    .error-message {
      color: #d32f2f;
      font-size: 0.85rem;
      margin-top: 0.25rem;
      display: block;
    }
  `],
})
export class QuestionFormComponent {
  readonly form = input.required<FormGroup<QuestionFormGroup>>();
  readonly index = input.required<number>();
  readonly remove = output<void>();

  get optionsArray(): FormArray<FormGroup<OptionFormGroup>> {
    return this.form().controls.options;
  }

  addOption(): void {
    if (this.optionsArray.length >= 5) return;
    this.optionsArray.push(QuestionFormComponent.createOptionGroup());
  }

  removeOption(index: number): void {
    if (this.optionsArray.length <= 2) return;
    this.optionsArray.removeAt(index);
  }

  setCorrectOption(selectedIndex: number): void {
    this.optionsArray.controls.forEach((option, i) => {
      option.controls.isCorrect.setValue(i === selectedIndex);
    });
  }

  hasCorrectAnswerError(): boolean {
    const options = this.optionsArray.controls;
    if (options.length === 0) return false;
    const anyTouched = options.some(
      (o) => o.controls.isCorrect.touched
    );
    if (!anyTouched) return false;
    const correctCount = options.filter(
      (o) => o.controls.isCorrect.value
    ).length;
    return correctCount !== 1;
  }

  static createOptionGroup(
    text = '',
    isCorrect = false
  ): FormGroup<OptionFormGroup> {
    return new FormGroup<OptionFormGroup>({
      text: new FormControl(text, {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(500)],
      }),
      isCorrect: new FormControl(isCorrect, { nonNullable: true }),
    });
  }

  static createQuestionGroup(
    statement = '',
    difficulty = '',
    options?: { text: string; isCorrect: boolean }[]
  ): FormGroup<QuestionFormGroup> {
    const optionGroups = options?.length
      ? options.map((o) =>
          QuestionFormComponent.createOptionGroup(o.text, o.isCorrect)
        )
      : [
          QuestionFormComponent.createOptionGroup(),
          QuestionFormComponent.createOptionGroup(),
        ];

    return new FormGroup<QuestionFormGroup>({
      statement: new FormControl(statement, {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(1000)],
      }),
      difficulty: new FormControl(difficulty, {
        nonNullable: true,
        validators: [Validators.required],
      }),
      options: new FormArray(optionGroups),
    });
  }
}
