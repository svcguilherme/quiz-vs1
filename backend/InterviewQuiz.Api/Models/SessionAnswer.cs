using System.ComponentModel.DataAnnotations;

namespace InterviewQuiz.Api.Models;

public class SessionAnswer
{
    public Guid Id { get; set; }

    public Guid SessionId { get; set; }

    public Guid QuestionId { get; set; }

    public Guid SelectedOptionId { get; set; }

    public DateTime AnsweredAt { get; set; }

    // Navigation properties
    public Session Session { get; set; } = null!;
    public Question Question { get; set; } = null!;
    public AnswerOption SelectedOption { get; set; } = null!;
}
