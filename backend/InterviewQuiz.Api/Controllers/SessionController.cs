using InterviewQuiz.Api.DTOs;
using InterviewQuiz.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InterviewQuiz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    /// <summary>
    /// Creates a new quiz session for a candidate.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SessionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateSessionDto dto)
    {
        var session = await _sessionService.CreateAsync(dto);
        return CreatedAtAction(
            nameof(GetResults),
            new { id = session.Id },
            session);
    }

    /// <summary>
    /// Starts a pending session, changing its status to "in_progress".
    /// </summary>
    [HttpPost("{id}/start")]
    [ProducesResponseType(typeof(SessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Start(Guid id)
    {
        var session = await _sessionService.StartAsync(id);
        return Ok(session);
    }

    /// <summary>
    /// Gets the current play state of a session (for candidate view).
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SessionPlayDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPlayState(Guid id)
    {
        var playState = await _sessionService.GetPlayStateAsync(id);
        return Ok(playState);
    }

    /// <summary>
    /// Submits an answer for a question in the session.
    /// </summary>
    [HttpPost("{id}/answer")]
    [ProducesResponseType(typeof(AnswerResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SubmitAnswer(
        Guid id,
        [FromBody] SubmitAnswerDto dto)
    {
        var result = await _sessionService.SubmitAnswerAsync(id, dto);
        return Ok(result);
    }

    /// <summary>
    /// Completes a session, calculating the final score.
    /// </summary>
    [HttpPost("{id}/complete")]
    [ProducesResponseType(typeof(SessionResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Complete(Guid id)
    {
        var result = await _sessionService.CompleteAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Gets the results of a completed session.
    /// </summary>
    [HttpGet("{id}/results")]
    [ProducesResponseType(typeof(SessionResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetResults(Guid id)
    {
        var result = await _sessionService.GetResultsAsync(id);
        return Ok(result);
    }
}
