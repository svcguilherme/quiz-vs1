using InterviewQuiz.Api.Data;
using InterviewQuiz.Api.DTOs;
using InterviewQuiz.Api.Models;

namespace InterviewQuiz.Api.Services;

public class ImportService : IImportService
{
    private static readonly HashSet<string> ValidDifficulties = new(StringComparer.OrdinalIgnoreCase)
    {
        "easy", "medium", "hard"
    };

    private const int MaxStatementLength = 1000;
    private const int MaxOptionLength = 500;
    private const int MinOptions = 2;
    private const int MaxOptions = 5;

    private readonly InterviewQuizDbContext _context;

    public ImportService(InterviewQuizDbContext context)
    {
        _context = context;
    }

    public async Task<ImportResultDto> ImportFromCsvAsync(Stream csvStream)
    {
        var errors = new List<string>();
        var questions = new List<Question>();

        using var reader = new StreamReader(csvStream);

        // Skip header line
        var headerLine = await reader.ReadLineAsync();
        if (headerLine is null)
        {
            return new ImportResultDto(0, 0, 0, new List<string>());
        }

        int lineNumber = 1; // header is line 1, data starts at 2

        while (await reader.ReadLineAsync() is { } line)
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            var lineErrors = ParseAndValidateLine(line, lineNumber);
            if (lineErrors.Errors.Count > 0)
            {
                errors.AddRange(lineErrors.Errors);
            }
            else
            {
                questions.Add(lineErrors.Question!);
            }
        }

        int totalProcessed = questions.Count + errors.Count;

        if (questions.Count > 0)
        {
            await SaveQuestionsAsync(questions);
        }

        return new ImportResultDto(
            totalProcessed,
            questions.Count,
            totalProcessed - questions.Count,
            errors
        );
    }

    private ParseResult ParseAndValidateLine(string line, int lineNumber)
    {
        var errors = new List<string>();

        var columns = line.Split(';');

        // CSV must have at least 6 columns: statement, difficulty, category, option1, option2, correct_answer
        // Full format: statement;difficulty;category;opt1;opt2;opt3;opt4;opt5;correct_answer
        if (columns.Length < 6)
        {
            errors.Add($"Linha {lineNumber}: número insuficiente de colunas (mínimo 6, encontrado {columns.Length})");
            return new ParseResult(null, errors);
        }

        // Determine column positions based on format
        // Expected: enunciado;dificuldade;categoria;opcao1;opcao2;opcao3;opcao4;opcao5;resposta_correta
        // That's 9 columns total, but options 3-5 can be empty
        string statement = columns[0].Trim();
        string difficulty = columns[1].Trim();
        string category = columns[2].Trim();

        // Options are in columns 3-7 (indices 3,4,5,6,7)
        // correct_answer is the last column (index 8)
        // But we need to handle varying column counts
        // Minimum: statement;difficulty;category;opt1;opt2;correct_answer (6 cols)
        // Maximum: statement;difficulty;category;opt1;opt2;opt3;opt4;opt5;correct_answer (9 cols)

        // The correct_answer is always the last column
        string correctAnswerStr = columns[^1].Trim();

        // Options are between category (index 2) and correct_answer (last)
        var optionColumns = columns[3..^1];

        // Validate statement
        if (string.IsNullOrWhiteSpace(statement))
        {
            errors.Add($"Linha {lineNumber}: enunciado não pode ser vazio");
        }
        else if (statement.Length > MaxStatementLength)
        {
            errors.Add($"Linha {lineNumber}: enunciado excede {MaxStatementLength} caracteres");
        }

        // Validate difficulty
        if (!ValidDifficulties.Contains(difficulty))
        {
            errors.Add($"Linha {lineNumber}: dificuldade inválida '{difficulty}' (valores aceitos: easy, medium, hard)");
        }

        // Validate category
        if (string.IsNullOrWhiteSpace(category))
        {
            errors.Add($"Linha {lineNumber}: categoria não pode ser vazia");
        }

        // Collect non-empty options
        var nonEmptyOptions = new List<string>();
        for (int i = 0; i < optionColumns.Length; i++)
        {
            var optionText = optionColumns[i].Trim();
            if (!string.IsNullOrWhiteSpace(optionText))
            {
                if (optionText.Length > MaxOptionLength)
                {
                    errors.Add($"Linha {lineNumber}: opção {i + 1} excede {MaxOptionLength} caracteres");
                }
                nonEmptyOptions.Add(optionText);
            }
        }

        // Validate option count
        if (nonEmptyOptions.Count < MinOptions)
        {
            errors.Add($"Linha {lineNumber}: mínimo de {MinOptions} opções não-vazias requerido (encontrado {nonEmptyOptions.Count})");
        }
        else if (nonEmptyOptions.Count > MaxOptions)
        {
            errors.Add($"Linha {lineNumber}: máximo de {MaxOptions} opções permitido (encontrado {nonEmptyOptions.Count})");
        }

        // Validate correct_answer
        if (!int.TryParse(correctAnswerStr, out int correctAnswerIndex))
        {
            errors.Add($"Linha {lineNumber}: resposta correta deve ser um número inteiro");
        }
        else if (nonEmptyOptions.Count >= MinOptions &&
                 (correctAnswerIndex < 1 || correctAnswerIndex > nonEmptyOptions.Count))
        {
            errors.Add($"Linha {lineNumber}: resposta correta '{correctAnswerIndex}' fora do intervalo válido (1 a {nonEmptyOptions.Count})");
        }

        if (errors.Count > 0)
        {
            return new ParseResult(null, errors);
        }

        // Build the Question entity
        var question = new Question
        {
            Id = Guid.NewGuid(),
            Statement = statement,
            Difficulty = difficulty.ToLowerInvariant(),
            Options = new List<AnswerOption>()
        };

        for (int i = 0; i < nonEmptyOptions.Count; i++)
        {
            question.Options.Add(new AnswerOption
            {
                Id = Guid.NewGuid(),
                QuestionId = question.Id,
                Text = nonEmptyOptions[i],
                IsCorrect = (i + 1) == correctAnswerIndex
            });
        }

        return new ParseResult(question, errors);
    }

    private async Task SaveQuestionsAsync(List<Question> questions)
    {
        var now = DateTime.UtcNow;
        var quiz = new Quiz
        {
            Id = Guid.NewGuid(),
            Title = $"Importação CSV - {now:yyyy-MM-dd HH:mm:ss}",
            Category = questions.First().Options.Count > 0
                ? "Importado"
                : "Geral",
            CreatedAt = now,
            UpdatedAt = now,
            Questions = questions
        };

        // Link questions to the quiz
        foreach (var question in questions)
        {
            question.QuizId = quiz.Id;
        }

        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();
    }

    private record ParseResult(Question? Question, List<string> Errors);
}
