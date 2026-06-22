using InterviewQuiz.Api.DTOs;
using InterviewQuiz.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InterviewQuiz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionController : ControllerBase
{
    private readonly IQuestionSearchService _searchService;

    public QuestionController(IQuestionSearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<QuestionDto>>> Search(
        [FromQuery] string? text,
        [FromQuery] string? category,
        [FromQuery] string? difficulty)
    {
        var results = await _searchService.SearchAsync(text, category, difficulty);
        return Ok(results);
    }
}
