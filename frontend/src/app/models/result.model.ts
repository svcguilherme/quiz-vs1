// Result-related interfaces mirroring backend DTOs

import { AnswerOption } from './quiz.model';

export interface SessionResult {
  id: string;
  candidateName: string;
  candidateEmail: string;
  status: string;
  scorePercentage: number;
  result: string;
  correctCount: number;
  totalQuestions: number;
  timeUsed: string; // TimeSpan as string "HH:mm:ss"
  questions: QuestionResult[];
  categoryScores: CategoryScore[];
}

export interface QuestionResult {
  id: string;
  statement: string;
  category: string;
  selectedOptionId: string | null;
  correctOptionId: string;
  isCorrect: boolean;
  options: AnswerOption[];
}

export interface CategoryScore {
  category: string;
  correct: number;
  total: number;
  percentage: number;
}
