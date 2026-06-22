using System.ComponentModel.DataAnnotations;

namespace InterviewQuiz.Api.Models;

public class Session
{
    public Guid Id { get; set; }

    public Guid QuizId { get; set; }

    [Required]
    public string CandidateName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string CandidateEmail { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "pending"; // pending, in_progress, completed, expired

    [Range(5, 180)]
    public int TimeLimitMinutes { get; set; } = 30;

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public decimal? ScorePercentage { get; set; }

    public string? Result { get; set; } // approved, not_approved

    // Navigation properties
    public Quiz Quiz { get; set; } = null!;
    public ICollection<SessionAnswer> Answers { get; set; } = new List<SessionAnswer>();
}
