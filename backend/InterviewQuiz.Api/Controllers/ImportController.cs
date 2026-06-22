using InterviewQuiz.Api.DTOs;
using InterviewQuiz.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InterviewQuiz.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportController : ControllerBase
{
    private readonly IImportService _importService;

    public ImportController(IImportService importService)
    {
        _importService = importService;
    }

    /// <summary>
    /// Importa perguntas a partir de um arquivo CSV.
    /// </summary>
    [HttpPost("csv")]
    [ProducesResponseType(typeof(ImportResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ImportResultDto>> ImportCsv(IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { title = "Arquivo CSV é obrigatório." });
        }

        using var stream = file.OpenReadStream();
        var result = await _importService.ImportFromCsvAsync(stream);

        return Ok(result);
    }
}
