using Microsoft.EntityFrameworkCore;
using InterviewQuiz.Api.Data;
using InterviewQuiz.Api.DTOs;

namespace InterviewQuiz.Api.Services;

public class QuestionSearchService : IQuestionSearchService
{
    private readonly InterviewQuizDbContext _context;

    public QuestionSearchService(InterviewQuizDbContext context)
    {
        _context = context;
    }

    public async Task<List<QuestionDto>> SearchAsync(
        string? text, string? category, string? difficulty)
    {
        var query = _context.Questions
            .Include(q => q.Options)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(text))
        {
            var searchText = text.Trim().ToLower();
            query = query.Where(q => q.Statement.ToLower().Contains(searchText));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var trimmedCategory = category.Trim().ToLower();
            query = query.Where(q => q.Category.ToLower() == trimmedCategory);
        }

        if (!string.IsNullOrWhiteSpace(difficulty))
        {
            var trimmedDifficulty = difficulty.Trim().ToLower();
            query = query.Where(q => q.Difficulty.ToLower() == trimmedDifficulty);
        }

        var questions = await query.ToListAsync();

        return questions.Select(q => new QuestionDto(
            q.Id,
            q.Statement,
            q.Difficulty,
            q.Options.Select(o => new AnswerOptionDto(
                o.Id,
                o.Text,
                o.IsCorrect
            )).ToList()
        )).ToList();
    }
}
