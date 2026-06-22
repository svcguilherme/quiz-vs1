namespace InterviewQuiz.Api.DTOs;

public record ImportResultDto(
    int TotalProcessed,
    int SuccessCount,
    int ErrorCount,
    List<string> Errors
);
