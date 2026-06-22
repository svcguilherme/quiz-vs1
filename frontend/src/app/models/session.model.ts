// Session-related interfaces mirroring backend DTOs

export interface Session {
  id: string;
  quizId: string;
  candidateName: string;
  candidateEmail: string;
  status: string;
  timeLimitMinutes: number;
  startedAt: string | null;
}

export interface CreateSession {
  quizId: string;
  candidateName: string;
  candidateEmail: string;
  timeLimitMinutes?: number;
}

export interface SubmitAnswer {
  questionId: string;
  selectedOptionId: string;
}

export interface SessionPlay {
  id: string;
  status: string;
  timeLimitMinutes: number;
  startedAt: string | null;
  totalQuestions: number;
  currentQuestion: number;
  questions: PlayQuestion[];
}

export interface PlayQuestion {
  id: string;
  statement: string;
  options: PlayOption[];
  selectedOptionId: string | null;
}

export interface PlayOption {
  id: string;
  text: string;
}

export interface AnswerResult {
  questionId: string;
  selectedOptionId: string;
  isCorrect: boolean;
}
