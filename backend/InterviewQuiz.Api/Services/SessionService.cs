using Microsoft.EntityFrameworkCore;
using InterviewQuiz.Api.Data;
using InterviewQuiz.Api.DTOs;
using InterviewQuiz.Api.Exceptions;
using InterviewQuiz.Api.Models;

namespace InterviewQuiz.Api.Services;

public class SessionService : ISessionService
{
    private readonly InterviewQuizDbContext _context;

    public SessionService(InterviewQuizDbContext context)
    {
        _context = context;
    }

    public async Task<SessionDto> CreateAsync(CreateSessionDto dto)
    {
        ValidateCreateInput(dto);

        var quizExists = await _context.Quizzes.AnyAsync(q => q.Id == dto.QuizId);
        if (!quizExists)
            throw new NotFoundException("Quiz", dto.QuizId);

        var timeLimitMinutes = dto.TimeLimitMinutes ?? 30;

        var session = new Session
        {
            Id = Guid.NewGuid(),
            QuizId = dto.QuizId,
            CandidateName = dto.CandidateName,
            CandidateEmail = dto.CandidateEmail,
            Status = "pending",
            TimeLimitMinutes = timeLimitMinutes
        };

        _context.Sessions.Add(session);
        await _context.SaveChangesAsync();

        return MapToSessionDto(session);
    }

    public async Task<SessionDto> StartAsync(Guid sessionId)
    {
        var session = await GetSessionOrThrowAsync(sessionId);

        if (session.Status != "pending")
        {
            throw new BusinessRuleException(
                "SESSION_NOT_PENDING",
                "A sessão só pode ser iniciada quando está no estado 'pendente'.");
        }

        session.Status = "in_progress";
        session.StartedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToSessionDto(session);
    }

    public async Task<SessionPlayDto> GetPlayStateAsync(Guid sessionId)
    {
        var session = await _context.Sessions
            .Include(s => s.Answers)
            .Include(s => s.Quiz)
                .ThenInclude(q => q.Questions)
                    .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session is null)
            throw new NotFoundException("Session", sessionId);

        var questions = session.Quiz.Questions.ToList();
        var answeredCount = session.Answers.Count;

        var playQuestions = questions.Select(q =>
        {
            var answer = session.Answers
                .FirstOrDefault(a => a.QuestionId == q.Id);

            return new PlayQuestionDto(
                q.Id,
                q.Statement,
                q.Options.Select(o => new PlayOptionDto(o.Id, o.Text)).ToList(),
                answer?.SelectedOptionId
            );
        }).ToList();

        return new SessionPlayDto(
            session.Id,
            session.Status,
            session.TimeLimitMinutes,
            session.StartedAt,
            questions.Count,
            Math.Min(answeredCount + 1, questions.Count),
            playQuestions
        );
    }

    public async Task<AnswerResultDto> SubmitAnswerAsync(
        Guid sessionId, SubmitAnswerDto dto)
    {
        var session = await _context.Sessions
            .Include(s => s.Answers)
            .Include(s => s.Quiz)
                .ThenInclude(q => q.Questions)
                    .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session is null)
            throw new NotFoundException("Session", sessionId);

        if (session.Status != "in_progress")
        {
            throw new BusinessRuleException(
                "SESSION_NOT_IN_PROGRESS",
                "Respostas só podem ser submetidas em sessões em andamento.");
        }

        var question = session.Quiz.Questions
            .FirstOrDefault(q => q.Id == dto.QuestionId);

        if (question is null)
        {
            throw new BusinessRuleException(
                "QUESTION_NOT_IN_QUIZ",
                "A pergunta não pertence ao quiz desta sessão.");
        }

        var optionBelongsToQuestion = question.Options
            .Any(o => o.Id == dto.SelectedOptionId);

        if (!optionBelongsToQuestion)
        {
            throw new BusinessRuleException(
                "OPTION_NOT_IN_QUESTION",
                "A opção selecionada não pertence à pergunta informada.");
        }

        // Check if already answered — update if so
        var existingAnswer = session.Answers
            .FirstOrDefault(a => a.QuestionId == dto.QuestionId);

        if (existingAnswer is not null)
        {
            existingAnswer.SelectedOptionId = dto.SelectedOptionId;
            existingAnswer.AnsweredAt = DateTime.UtcNow;
        }
        else
        {
            var answer = new SessionAnswer
            {
                Id = Guid.NewGuid(),
                SessionId = sessionId,
                QuestionId = dto.QuestionId,
                SelectedOptionId = dto.SelectedOptionId,
                AnsweredAt = DateTime.UtcNow
            };
            _context.SessionAnswers.Add(answer);
        }

        await _context.SaveChangesAsync();

        var isCorrect = question.Options
            .First(o => o.Id == dto.SelectedOptionId).IsCorrect;

        return new AnswerResultDto(dto.QuestionId, dto.SelectedOptionId, isCorrect);
    }

    public async Task<SessionResultDto> CompleteAsync(Guid sessionId)
    {
        var session = await _context.Sessions
            .Include(s => s.Answers)
            .Include(s => s.Quiz)
                .ThenInclude(q => q.Questions)
                    .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session is null)
            throw new NotFoundException("Session", sessionId);

        if (session.Status != "in_progress")
        {
            throw new BusinessRuleException(
                "SESSION_NOT_IN_PROGRESS",
                "A sessão só pode ser completada quando está em andamento.");
        }

        session.Status = "completed";
        session.CompletedAt = DateTime.UtcNow;

        // Calculate score inline
        var questions = session.Quiz.Questions.ToList();
        var answers = session.Answers.ToList();
        var scoringResult = CalculateScoreInline(answers, questions);

        session.ScorePercentage = scoringResult.ScorePercentage;
        session.Result = scoringResult.Result;

        await _context.SaveChangesAsync();

        return BuildSessionResultDto(session, questions, answers);
    }

    public async Task<SessionResultDto> GetResultsAsync(Guid sessionId)
    {
        var session = await _context.Sessions
            .Include(s => s.Answers)
            .Include(s => s.Quiz)
                .ThenInclude(q => q.Questions)
                    .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session is null)
            throw new NotFoundException("Session", sessionId);

        if (session.Status != "completed")
        {
            throw new BusinessRuleException(
                "SESSION_NOT_COMPLETED",
                "Os resultados só estão disponíveis para sessões completadas.");
        }

        var questions = session.Quiz.Questions.ToList();
        var answers = session.Answers.ToList();

        return BuildSessionResultDto(session, questions, answers);
    }

    // --- Private helpers ---

    private static void ValidateCreateInput(CreateSessionDto dto)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(dto.CandidateName))
            errors["CandidateName"] = new[] { "O nome do candidato é obrigatório." };

        if (string.IsNullOrWhiteSpace(dto.CandidateEmail))
            errors["CandidateEmail"] = new[] { "O email do candidato é obrigatório." };
        else if (!IsValidEmail(dto.CandidateEmail))
            errors["CandidateEmail"] = new[] { "O email informado não é válido." };

        if (dto.TimeLimitMinutes.HasValue)
        {
            if (dto.TimeLimitMinutes.Value < 5 || dto.TimeLimitMinutes.Value > 180)
            {
                errors["TimeLimitMinutes"] = new[]
                {
                    "O tempo limite deve estar entre 5 e 180 minutos."
                };
            }
        }

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private async Task<Session> GetSessionOrThrowAsync(Guid sessionId)
    {
        var session = await _context.Sessions
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session is null)
            throw new NotFoundException("Session", sessionId);

        return session;
    }

    private static SessionDto MapToSessionDto(Session session)
    {
        return new SessionDto(
            session.Id,
            session.QuizId,
            session.CandidateName,
            session.CandidateEmail,
            session.Status,
            session.TimeLimitMinutes,
            session.StartedAt
        );
    }

    private static ScoringResult CalculateScoreInline(
        List<SessionAnswer> answers, List<Question> questions)
    {
        var totalQuestions = questions.Count;
        if (totalQuestions == 0)
            return new ScoringResult(0.0m, "not_approved", 0, 0);

        var correctCount = 0;
        foreach (var question in questions)
        {
            var answer = answers.FirstOrDefault(a => a.QuestionId == question.Id);
            if (answer is null) continue;

            var correctOption = question.Options.FirstOrDefault(o => o.IsCorrect);
            if (correctOption is not null &&
                answer.SelectedOptionId == correctOption.Id)
            {
                correctCount++;
            }
        }

        var percentage = Math.Round(
            (decimal)correctCount / totalQuestions * 100, 1);
        var result = percentage >= 70.0m ? "approved" : "not_approved";

        return new ScoringResult(percentage, result, correctCount, totalQuestions);
    }

    private static SessionResultDto BuildSessionResultDto(
        Session session, List<Question> questions, List<SessionAnswer> answers)
    {
        var timeUsed = session.CompletedAt.HasValue && session.StartedAt.HasValue
            ? session.CompletedAt.Value - session.StartedAt.Value
            : TimeSpan.Zero;

        var questionResults = questions.Select(q =>
        {
            var answer = answers.FirstOrDefault(a => a.QuestionId == q.Id);
            var correctOption = q.Options.First(o => o.IsCorrect);
            var isCorrect = answer is not null &&
                answer.SelectedOptionId == correctOption.Id;

            return new QuestionResultDto(
                q.Id,
                q.Statement,
                session.Quiz.Category,
                answer?.SelectedOptionId,
                correctOption.Id,
                isCorrect,
                q.Options.Select(o => new AnswerOptionDto(
                    o.Id, o.Text, o.IsCorrect)).ToList()
            );
        }).ToList();

        var categoryScores = questionResults
            .GroupBy(q => q.Category)
            .Select(g => new CategoryScoreDto(
                g.Key,
                g.Count(q => q.IsCorrect),
                g.Count(),
                (int)Math.Round((double)g.Count(q => q.IsCorrect) / g.Count() * 100)
            ))
            .ToList();

        return new SessionResultDto(
            session.Id,
            session.CandidateName,
            session.CandidateEmail,
            session.Status,
            session.ScorePercentage ?? 0m,
            session.Result ?? "not_approved",
            questionResults.Count(q => q.IsCorrect),
            questions.Count,
            timeUsed,
            questionResults,
            categoryScores
        );
    }
}
