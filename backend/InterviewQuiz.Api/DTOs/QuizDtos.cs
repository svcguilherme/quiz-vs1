namespace InterviewQuiz.Api.DTOs;

// === Request DTOs ===


public record CreateQuizDto(
    string Title,
    string Category,
    List<CreateQuestionDto> Questions
);

public record CreateQuestionDto(
    string Statement,
    string Difficulty,
    string Author,    
    List<CreateAnswerOptionDto> Options
);

public record CreateAnswerOptionDto(
    string Text,
    bool IsCorrect
);

public record UpdateQuizDto(
    string Title,
    string Category,
    List<UpdateQuestionDto> Questions
);

public record UpdateQuestionDto(
    Guid? Id,
    string Statement,
    string Difficulty,
    List<UpdateAnswerOptionDto> Options
);

public record UpdateAnswerOptionDto(
    Guid? Id,
    string Text,
    bool IsCorrect
);

// === Response DTOs ===

public record QuizListItemDto(
    Guid Id,
    string Title,
    string Category,
    int QuestionCount,
    DateTime UpdatedAt
);

public record QuizDetailDto(
    Guid Id,
    string Title,
    string Category,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<QuestionDto> Questions
);

public record QuestionDto(
    Guid Id,
    string Statement,
    string Difficulty,
    List<AnswerOptionDto> Options
);

public record AnswerOptionDto(
    Guid Id,
    string Text,
    bool IsCorrect
);
