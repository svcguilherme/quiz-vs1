using InterviewQuiz.Api.DTOs;

namespace InterviewQuiz.Api.Services;

public interface IQuizService
{
    Task<List<QuizListItemDto>> GetAllAsync();
    Task<QuizDetailDto?> GetByIdAsync(Guid id);
    Task<QuizDetailDto> CreateAsync(CreateQuizDto dto);
    Task<QuizDetailDto> UpdateAsync(Guid id, UpdateQuizDto dto);
    Task DeleteAsync(Guid id);
    Task<QuizDetailDto> DuplicateAsync(Guid id);
}
