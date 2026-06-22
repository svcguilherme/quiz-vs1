using InterviewQuiz.Api.DTOs;
using InterviewQuiz.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InterviewQuiz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuizController : ControllerBase
{
    private readonly IQuizService _quizService;

    public QuizController(IQuizService quizService)
    {
        _quizService = quizService;
    }

    [HttpGet]
    public async Task<ActionResult<List<QuizListItemDto>>> GetAll()
    {
        var quizzes = await _quizService.GetAllAsync();
        return Ok(quizzes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<QuizDetailDto>> GetById(Guid id)
    {
        var quiz = await _quizService.GetByIdAsync(id);
        if (quiz is null)
            return NotFound();

        return Ok(quiz);
    }

    [HttpPost]
    public async Task<ActionResult<QuizDetailDto>> Create(CreateQuizDto dto)
    {
        var quiz = await _quizService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = quiz.Id }, quiz);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<QuizDetailDto>> Update(Guid id, UpdateQuizDto dto)
    {
        var quiz = await _quizService.UpdateAsync(id, dto);
        return Ok(quiz);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _quizService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id:guid}/duplicate")]
    public async Task<ActionResult<QuizDetailDto>> Duplicate(Guid id)
    {
        var quiz = await _quizService.DuplicateAsync(id);
        return CreatedAtAction(nameof(GetById), new { id = quiz.Id }, quiz);
    }
}
