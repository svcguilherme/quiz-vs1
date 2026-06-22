using System.ComponentModel.DataAnnotations;

namespace InterviewQuiz.Api.Models;

public class Question
{
    public Guid Id { get; set; }

    public Guid QuizId { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(1000)]
    public string Statement { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string Difficulty { get; set; } = "medium"; // easy, medium, hard

    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    // Navigation properties
    public Quiz Quiz { get; set; } = null!;
    public ICollection<AnswerOption> Options { get; set; } = new List<AnswerOption>();
}
