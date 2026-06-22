using System.ComponentModel.DataAnnotations;

namespace InterviewQuiz.Api.Models;

public class AnswerOption
{
    public Guid Id { get; set; }

    public Guid QuestionId { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }

    // Navigation property
    public Question Question { get; set; } = null!;
}
