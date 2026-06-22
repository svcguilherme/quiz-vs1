using InterviewQuiz.Api.DTOs;
using InterviewQuiz.Api.Models;

namespace InterviewQuiz.Api.Services;

public class ScoringService : IScoringService
{
    public ScoringResult CalculateScore(List<SessionAnswer> answers, List<Question> questions)
    {
        var totalQuestions = questions.Count;

        if (totalQuestions == 0)
        {
            return new ScoringResult(0.0m, "not_approved", 0, 0);
        }

        var correctCount = CountCorrectAnswers(answers, questions);
        var scorePercentage = Math.Round(
            (decimal)correctCount / totalQuestions * 100,
            1,
            MidpointRounding.AwayFromZero);

        var result = scorePercentage >= 70.0m ? "approved" : "not_approved";

        return new ScoringResult(scorePercentage, result, correctCount, totalQuestions);
    }

    public List<CategoryScoreDto> CalculateCategoryScores(
        List<SessionAnswer> answers,
        List<Question> questions)
    {
        var questionsByCategory = questions.GroupBy(q => q.Category);
        var categoryScores = new List<CategoryScoreDto>();

        foreach (var group in questionsByCategory)
        {
            var categoryQuestions = group.ToList();
            var total = categoryQuestions.Count;
            var correct = CountCorrectAnswers(answers, categoryQuestions);
            var percentage = (int)Math.Round((double)correct / total * 100.0);

            categoryScores.Add(new CategoryScoreDto(
                group.Key,
                correct,
                total,
                percentage));
        }

        return categoryScores;
    }

    private static int CountCorrectAnswers(
        List<SessionAnswer> answers,
        List<Question> questions)
    {
        var correctCount = 0;

        foreach (var question in questions)
        {
            var answer = answers.FirstOrDefault(a => a.QuestionId == question.Id);
            if (answer == null)
            {
                // Unanswered questions count as incorrect
                continue;
            }

            var correctOption = question.Options.FirstOrDefault(o => o.IsCorrect);
            if (correctOption != null && answer.SelectedOptionId == correctOption.Id)
            {
                correctCount++;
            }
        }

        return correctCount;
    }
}
