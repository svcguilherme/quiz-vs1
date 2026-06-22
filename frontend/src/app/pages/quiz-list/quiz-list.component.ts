import {
  Component,
  OnInit,
  signal,
  computed,
  inject,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';

import { QuizService } from '../../services/quiz.service';
import { QuizListItem } from '../../models';

@Component({
  selector: 'app-quiz-list',
  standalone: true,
  imports: [RouterLink, DatePipe],
  templateUrl: './quiz-list.component.html',
  styleUrl: './quiz-list.component.scss',
})
export default class QuizListComponent implements OnInit {
  private readonly quizService = inject(QuizService);
  private readonly router = inject(Router);

  protected readonly quizzes = signal<QuizListItem[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly deleteTargetId = signal<string | null>(null);

  protected readonly isEmpty = computed(
    () => !this.loading() && this.quizzes().length === 0
  );

  protected readonly deleteTargetTitle = computed(() => {
    const id = this.deleteTargetId();
    if (!id) return '';
    return this.quizzes().find((q) => q.id === id)?.title ?? '';
  });

  ngOnInit(): void {
    this.loadQuizzes();
  }

  protected loadQuizzes(): void {
    this.loading.set(true);
    this.error.set(null);

    this.quizService.getAll().subscribe({
      next: (quizzes) => {
        this.quizzes.set(quizzes);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Erro ao carregar quizzes. Tente novamente.');
        this.loading.set(false);
      },
    });
  }

  protected navigateToCreate(): void {
    this.router.navigate(['/quizzes/new']);
  }

  protected navigateToEdit(id: string): void {
    this.router.navigate(['/quizzes', id, 'edit']);
  }

  protected duplicateQuiz(id: string): void {
    this.quizService.duplicate(id).subscribe({
      next: () => this.loadQuizzes(),
      error: () =>
        this.error.set('Erro ao duplicar quiz. Tente novamente.'),
    });
  }

  protected requestDelete(id: string): void {
    this.deleteTargetId.set(id);
  }

  protected cancelDelete(): void {
    this.deleteTargetId.set(null);
  }

  protected confirmDelete(): void {
    const id = this.deleteTargetId();
    if (!id) return;

    this.deleteTargetId.set(null);
    this.quizService.delete(id).subscribe({
      next: () => this.loadQuizzes(),
      error: () =>
        this.error.set('Erro ao excluir quiz. Tente novamente.'),
    });
  }
}
