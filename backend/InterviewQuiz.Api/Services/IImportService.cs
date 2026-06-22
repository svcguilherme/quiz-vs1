using InterviewQuiz.Api.DTOs;

namespace InterviewQuiz.Api.Services;

public interface IImportService
{
    Task<ImportResultDto> ImportFromCsvAsync(Stream csvStream);
}
