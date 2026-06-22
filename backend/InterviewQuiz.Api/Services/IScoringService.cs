using InterviewQuiz.Api.Models;

namespace InterviewQuiz.Api.Services;

public record ScoringResult(
    decimal ScorePercentage,
    string Result,
    int CorrectCount,
    int TotalQuestions
);

public interface IScoringService
{
    ScoringResult CalculateScore(List<SessionAnswer> answers, List<Question> questions);
}
