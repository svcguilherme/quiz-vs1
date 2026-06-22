using InterviewQuiz.Api.DTOs;

namespace InterviewQuiz.Api.Services;

public interface ISessionService
{
    Task<SessionDto> CreateAsync(CreateSessionDto dto);
    Task<SessionDto> StartAsync(Guid sessionId);
    Task<SessionPlayDto> GetPlayStateAsync(Guid sessionId);
    Task<AnswerResultDto> SubmitAnswerAsync(Guid sessionId, SubmitAnswerDto dto);
    Task<SessionResultDto> CompleteAsync(Guid sessionId);
    Task<SessionResultDto> GetResultsAsync(Guid sessionId);
}
