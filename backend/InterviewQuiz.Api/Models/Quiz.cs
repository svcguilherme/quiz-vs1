using System.ComponentModel.DataAnnotations;

namespace InterviewQuiz.Api.Models;

public class Quiz
{
    public Guid Id { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string Category { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<Question> Questions { get; set; } = new List<Question>();
}
