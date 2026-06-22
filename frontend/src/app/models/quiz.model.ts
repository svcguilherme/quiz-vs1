// Quiz-related interfaces mirroring backend DTOs

export interface QuizListItem {
  id: string;
  title: string;
  category: string;
  questionCount: number;
  updatedAt: string; // ISO date
}

export interface QuizDetail {
  id: string;
  title: string;
  category: string;
  createdAt: string;
  updatedAt: string;
  questions: Question[];
}

export interface Question {
  id: string;
  statement: string;
  difficulty: string;
  category?: string;
  options: AnswerOption[];
}

export interface AnswerOption {
  id: string;
  text: string;
  isCorrect: boolean;
}

// Request DTOs

export interface CreateQuiz {
  title: string;
  category: string;
  questions: CreateQuestion[];
}

export interface CreateQuestion {
  statement: string;
  difficulty: string;
  options: CreateAnswerOption[];
}

export interface CreateAnswerOption {
  text: string;
  isCorrect: boolean;
}

export interface UpdateQuiz {
  title: string;
  category: string;
  questions: UpdateQuestion[];
}

export interface UpdateQuestion {
  id?: string;
  statement: string;
  difficulty: string;
  options: UpdateAnswerOption[];
}

export interface UpdateAnswerOption {
  id?: string;
  text: string;
  isCorrect: boolean;
}
