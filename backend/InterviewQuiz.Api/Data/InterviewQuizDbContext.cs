using Microsoft.EntityFrameworkCore;
using InterviewQuiz.Api.Models;

namespace InterviewQuiz.Api.Data;

public class InterviewQuizDbContext : DbContext
{
    public InterviewQuizDbContext(DbContextOptions<InterviewQuizDbContext> options)
        : base(options)
    {
    }

    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<SessionAnswer> SessionAnswers => Set<SessionAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Quiz>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(150).IsRequired();
            e.Property(x => x.Category).IsRequired();
            e.HasMany(x => x.Questions)
                .WithOne(q => q.Quiz)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Question>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Statement).HasMaxLength(1000).IsRequired();
            e.Property(x => x.Difficulty).HasMaxLength(10).IsRequired();
            e.Property(x => x.Category).HasMaxLength(100).HasDefaultValue(string.Empty);
            e.HasMany(x => x.Options)
                .WithOne(o => o.Question)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AnswerOption>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Text).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<Session>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.CandidateName).IsRequired();
            e.Property(x => x.CandidateEmail).IsRequired();
            e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            e.Property(x => x.ScorePercentage).HasPrecision(5, 1);
            e.HasOne(x => x.Quiz)
                .WithMany()
                .HasForeignKey(x => x.QuizId);
            e.HasMany(x => x.Answers)
                .WithOne(a => a.Session)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SessionAnswer>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Question)
                .WithMany()
                .HasForeignKey(x => x.QuestionId);
            e.HasOne(x => x.SelectedOption)
                .WithMany()
                .HasForeignKey(x => x.SelectedOptionId);
        });
    }
}
