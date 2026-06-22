using InterviewQuiz.Api.DTOs;

namespace InterviewQuiz.Api.Services;

public interface IQuestionSearchService
{
    Task<List<QuestionDto>> SearchAsync(string? text, string? category, string? difficulty);
}
