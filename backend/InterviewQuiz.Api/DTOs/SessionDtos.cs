namespace InterviewQuiz.Api.DTOs;

// === Request DTOs ===

public record CreateSessionDto(
    Guid QuizId,
    string CandidateName,
    string CandidateEmail,
    int? TimeLimitMinutes
);

public record SubmitAnswerDto(
    Guid QuestionId,
    Guid SelectedOptionId
);

// === Response DTOs ===

public record SessionDto(
    Guid Id,
    Guid QuizId,
    string CandidateName,
    string CandidateEmail,
    string Status,
    int TimeLimitMinutes,
    DateTime? StartedAt
);

public record SessionPlayDto(
    Guid Id,
    string Status,
    int TimeLimitMinutes,
    DateTime? StartedAt,
    int TotalQuestions,
    int CurrentQuestion,
    List<PlayQuestionDto> Questions
);

public record PlayQuestionDto(
    Guid Id,
    string Statement,
    List<PlayOptionDto> Options,
    Guid? SelectedOptionId
);

public record PlayOptionDto(
    Guid Id,
    string Text
);

public record SessionResultDto(
    Guid Id,
    string CandidateName,
    string CandidateEmail,
    string Status,
    decimal ScorePercentage,
    string Result,
    int CorrectCount,
    int TotalQuestions,
    TimeSpan TimeUsed,
    List<QuestionResultDto> Questions,
    List<CategoryScoreDto> CategoryScores
);

public record QuestionResultDto(
    Guid Id,
    string Statement,
    string Category,
    Guid? SelectedOptionId,
    Guid CorrectOptionId,
    bool IsCorrect,
    List<AnswerOptionDto> Options
);

public record CategoryScoreDto(
    string Category,
    int Correct,
    int Total,
    int Percentage
);

public record AnswerResultDto(
    Guid QuestionId,
    Guid SelectedOptionId,
    bool IsCorrect
);
