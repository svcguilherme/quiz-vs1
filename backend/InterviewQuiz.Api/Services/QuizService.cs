using Microsoft.EntityFrameworkCore;
using InterviewQuiz.Api.Data;
using InterviewQuiz.Api.DTOs;
using InterviewQuiz.Api.Exceptions;
using InterviewQuiz.Api.Models;

namespace InterviewQuiz.Api.Services;

public class QuizService : IQuizService
{
    private readonly InterviewQuizDbContext _context;

    public QuizService(InterviewQuizDbContext context)
    {
        _context = context;
    }

    public async Task<List<QuizListItemDto>> GetAllAsync()
    {
        return await _context.Quizzes
            .OrderByDescending(q => q.UpdatedAt)
            .Select(q => new QuizListItemDto(
                q.Id,
                q.Title,
                q.Category,
                q.Questions.Count,
                q.UpdatedAt
            ))
            .ToListAsync();
    }

    public async Task<QuizDetailDto?> GetByIdAsync(Guid id)
    {
        var quiz = await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quiz is null)
            return null;

        return MapToDetailDto(quiz);
    }

    public async Task<QuizDetailDto> CreateAsync(CreateQuizDto dto)
    {
        ValidateQuizInput(dto.Title, dto.Category, dto.Questions);

        var now = DateTime.UtcNow;
        var quiz = new Quiz
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Category = dto.Category,
            CreatedAt = now,
            UpdatedAt = now,
            Questions = dto.Questions.Select(q => new Question
            {
                Id = Guid.NewGuid(),
                Statement = q.Statement,
                Difficulty = q.Difficulty,
                Options = q.Options.Select(o => new AnswerOption
                {
                    Id = Guid.NewGuid(),
                    Text = o.Text,
                    IsCorrect = o.IsCorrect
                }).ToList()
            }).ToList()
        };

        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();

        return MapToDetailDto(quiz);
    }

    public async Task<QuizDetailDto> UpdateAsync(Guid id, UpdateQuizDto dto)
    {
        var quiz = await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quiz is null)
            throw new NotFoundException("Quiz", id);

        ValidateQuizInput(dto.Title, dto.Category, dto.Questions);

        quiz.Title = dto.Title;
        quiz.Category = dto.Category;
        quiz.UpdatedAt = DateTime.UtcNow;

        MergeQuestions(quiz, dto.Questions);

        await _context.SaveChangesAsync();

        return MapToDetailDto(quiz);
    }

    public async Task DeleteAsync(Guid id)
    {
        var quiz = await _context.Quizzes
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quiz is null)
            throw new NotFoundException("Quiz", id);

        var hasActiveSessions = await _context.Sessions
            .AnyAsync(s => s.QuizId == id &&
                (s.Status == "pending" || s.Status == "in_progress"));

        if (hasActiveSessions)
        {
            throw new BusinessRuleException(
                "QUIZ_HAS_ACTIVE_SESSIONS",
                "Não é possível excluir o quiz pois existem sessões ativas (pendentes ou em andamento) vinculadas.");
        }

        _context.Quizzes.Remove(quiz);
        await _context.SaveChangesAsync();
    }

    public async Task<QuizDetailDto> DuplicateAsync(Guid id)
    {
        var original = await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (original is null)
            throw new NotFoundException("Quiz", id);

        var now = DateTime.UtcNow;
        var clone = new Quiz
        {
            Id = Guid.NewGuid(),
            Title = original.Title,
            Category = original.Category,
            CreatedAt = now,
            UpdatedAt = now,
            Questions = original.Questions.Select(q => new Question
            {
                Id = Guid.NewGuid(),
                Statement = q.Statement,
                Difficulty = q.Difficulty,
                Options = q.Options.Select(o => new AnswerOption
                {
                    Id = Guid.NewGuid(),
                    Text = o.Text,
                    IsCorrect = o.IsCorrect
                }).ToList()
            }).ToList()
        };

        _context.Quizzes.Add(clone);
        await _context.SaveChangesAsync();

        return MapToDetailDto(clone);
    }

    private void ValidateQuizInput(
        string title,
        string category,
        IList<CreateQuestionDto>? questions)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(title))
            errors["Title"] = new[] { "O título é obrigatório." };
        else if (title.Length > 150)
            errors["Title"] = new[] { "O título deve ter no máximo 150 caracteres." };

        if (string.IsNullOrWhiteSpace(category))
            errors["Category"] = new[] { "A categoria é obrigatória." };

        if (questions is null || questions.Count == 0)
            errors["Questions"] = new[] { "O quiz deve ter pelo menos 1 pergunta." };
        else if (questions.Count > 50)
            errors["Questions"] = new[] { "O quiz deve ter no máximo 50 perguntas." };
        else
            ValidateQuestions(questions, errors);

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private void ValidateQuizInput(
        string title,
        string category,
        IList<UpdateQuestionDto>? questions)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(title))
            errors["Title"] = new[] { "O título é obrigatório." };
        else if (title.Length > 150)
            errors["Title"] = new[] { "O título deve ter no máximo 150 caracteres." };

        if (string.IsNullOrWhiteSpace(category))
            errors["Category"] = new[] { "A categoria é obrigatória." };

        if (questions is null || questions.Count == 0)
            errors["Questions"] = new[] { "O quiz deve ter pelo menos 1 pergunta." };
        else if (questions.Count > 50)
            errors["Questions"] = new[] { "O quiz deve ter no máximo 50 perguntas." };
        else
            ValidateUpdateQuestions(questions, errors);

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static void ValidateQuestions(
        IList<CreateQuestionDto> questions,
        Dictionary<string, string[]> errors)
    {
        var questionErrors = new List<string>();

        for (int i = 0; i < questions.Count; i++)
        {
            var q = questions[i];
            var prefix = $"Pergunta {i + 1}";

            if (string.IsNullOrWhiteSpace(q.Statement))
                questionErrors.Add($"{prefix}: O enunciado é obrigatório.");
            else if (q.Statement.Length > 1000)
                questionErrors.Add($"{prefix}: O enunciado deve ter no máximo 1000 caracteres.");

            if (q.Options is null || q.Options.Count < 2)
                questionErrors.Add($"{prefix}: Deve ter no mínimo 2 opções.");
            else if (q.Options.Count > 5)
                questionErrors.Add($"{prefix}: Deve ter no máximo 5 opções.");
            else
            {
                ValidateOptions(q.Options, prefix, questionErrors);
                var correctCount = q.Options.Count(o => o.IsCorrect);
                if (correctCount != 1)
                    questionErrors.Add($"{prefix}: Deve ter exatamente 1 resposta correta.");
            }
        }

        if (questionErrors.Count > 0)
            errors["Questions"] = questionErrors.ToArray();
    }

    private static void ValidateUpdateQuestions(
        IList<UpdateQuestionDto> questions,
        Dictionary<string, string[]> errors)
    {
        var questionErrors = new List<string>();

        for (int i = 0; i < questions.Count; i++)
        {
            var q = questions[i];
            var prefix = $"Pergunta {i + 1}";

            if (string.IsNullOrWhiteSpace(q.Statement))
                questionErrors.Add($"{prefix}: O enunciado é obrigatório.");
            else if (q.Statement.Length > 1000)
                questionErrors.Add($"{prefix}: O enunciado deve ter no máximo 1000 caracteres.");

            if (q.Options is null || q.Options.Count < 2)
                questionErrors.Add($"{prefix}: Deve ter no mínimo 2 opções.");
            else if (q.Options.Count > 5)
                questionErrors.Add($"{prefix}: Deve ter no máximo 5 opções.");
            else
            {
                ValidateUpdateOptions(q.Options, prefix, questionErrors);
                var correctCount = q.Options.Count(o => o.IsCorrect);
                if (correctCount != 1)
                    questionErrors.Add($"{prefix}: Deve ter exatamente 1 resposta correta.");
            }
        }

        if (questionErrors.Count > 0)
            errors["Questions"] = questionErrors.ToArray();
    }

    private static void ValidateOptions(
        IList<CreateAnswerOptionDto> options,
        string prefix,
        List<string> errors)
    {
        for (int j = 0; j < options.Count; j++)
        {
            var opt = options[j];
            if (string.IsNullOrWhiteSpace(opt.Text))
                errors.Add($"{prefix}, Opção {j + 1}: O texto é obrigatório.");
            else if (opt.Text.Length > 500)
                errors.Add($"{prefix}, Opção {j + 1}: O texto deve ter no máximo 500 caracteres.");
        }
    }

    private static void ValidateUpdateOptions(
        IList<UpdateAnswerOptionDto> options,
        string prefix,
        List<string> errors)
    {
        for (int j = 0; j < options.Count; j++)
        {
            var opt = options[j];
            if (string.IsNullOrWhiteSpace(opt.Text))
                errors.Add($"{prefix}, Opção {j + 1}: O texto é obrigatório.");
            else if (opt.Text.Length > 500)
                errors.Add($"{prefix}, Opção {j + 1}: O texto deve ter no máximo 500 caracteres.");
        }
    }

    private void MergeQuestions(Quiz quiz, List<UpdateQuestionDto> dtoQuestions)
    {
        var existingQuestionIds = quiz.Questions
            .Select(q => q.Id)
            .ToHashSet();

        var incomingQuestionIds = dtoQuestions
            .Where(q => q.Id.HasValue)
            .Select(q => q.Id!.Value)
            .ToHashSet();

        // Remove questions not in the update
        var questionsToRemove = quiz.Questions
            .Where(q => !incomingQuestionIds.Contains(q.Id))
            .ToList();
        foreach (var q in questionsToRemove)
            _context.Questions.Remove(q);

        foreach (var dtoQ in dtoQuestions)
        {
            if (dtoQ.Id.HasValue && existingQuestionIds.Contains(dtoQ.Id.Value))
            {
                // Update existing question
                var existing = quiz.Questions.First(q => q.Id == dtoQ.Id.Value);
                existing.Statement = dtoQ.Statement;
                existing.Difficulty = dtoQ.Difficulty;
                MergeOptions(existing, dtoQ.Options);
            }
            else
            {
                // Add new question
                var newQuestion = new Question
                {
                    Id = Guid.NewGuid(),
                    QuizId = quiz.Id,
                    Statement = dtoQ.Statement,
                    Difficulty = dtoQ.Difficulty,
                    Options = dtoQ.Options.Select(o => new AnswerOption
                    {
                        Id = Guid.NewGuid(),
                        Text = o.Text,
                        IsCorrect = o.IsCorrect
                    }).ToList()
                };
                quiz.Questions.Add(newQuestion);
            }
        }
    }

    private void MergeOptions(Question question, List<UpdateAnswerOptionDto> dtoOptions)
    {
        var existingOptionIds = question.Options
            .Select(o => o.Id)
            .ToHashSet();

        var incomingOptionIds = dtoOptions
            .Where(o => o.Id.HasValue)
            .Select(o => o.Id!.Value)
            .ToHashSet();

        // Remove options not in the update
        var optionsToRemove = question.Options
            .Where(o => !incomingOptionIds.Contains(o.Id))
            .ToList();
        foreach (var o in optionsToRemove)
            _context.AnswerOptions.Remove(o);

        foreach (var dtoO in dtoOptions)
        {
            if (dtoO.Id.HasValue && existingOptionIds.Contains(dtoO.Id.Value))
            {
                // Update existing option
                var existing = question.Options.First(o => o.Id == dtoO.Id.Value);
                existing.Text = dtoO.Text;
                existing.IsCorrect = dtoO.IsCorrect;
            }
            else
            {
                // Add new option
                question.Options.Add(new AnswerOption
                {
                    Id = Guid.NewGuid(),
                    QuestionId = question.Id,
                    Text = dtoO.Text,
                    IsCorrect = dtoO.IsCorrect
                });
            }
        }
    }

    private static QuizDetailDto MapToDetailDto(Quiz quiz)
    {
        return new QuizDetailDto(
            quiz.Id,
            quiz.Title,
            quiz.Category,
            quiz.CreatedAt,
            quiz.UpdatedAt,
            quiz.Questions.Select(q => new QuestionDto(
                q.Id,
                q.Statement,
                q.Difficulty,
                q.Options.Select(o => new AnswerOptionDto(
                    o.Id,
                    o.Text,
                    o.IsCorrect
                )).ToList()
            )).ToList()
        );
    }
}
