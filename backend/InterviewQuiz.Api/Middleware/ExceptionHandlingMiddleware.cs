using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using InterviewQuiz.Api.Exceptions;

namespace InterviewQuiz.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exceptions.ValidationException ex)
        {
            await HandleValidationException(context, ex);
        }
        catch (NotFoundException ex)
        {
            await HandleNotFoundException(context, ex);
        }
        catch (BusinessRuleException ex)
        {
            await HandleBusinessRuleException(context, ex);
        }
        catch (InvalidOperationException ex)
        {
            await HandleInvalidOperationException(context, ex);
        }
        catch (Exception ex)
        {
            await HandleUnhandledException(context, ex);
        }
    }

    private static async Task HandleValidationException(
        HttpContext context, Exceptions.ValidationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Erro de validação",
            Detail = ex.Message,
            Type = "https://tools.ietf.org/html/rfc7807"
        };
        problemDetails.Extensions["errors"] = ex.Errors;

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static async Task HandleNotFoundException(
        HttpContext context, NotFoundException ex)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Recurso não encontrado",
            Detail = ex.Message,
            Type = "https://tools.ietf.org/html/rfc7807"
        };
        problemDetails.Extensions["entityName"] = ex.EntityName;
        problemDetails.Extensions["entityId"] = ex.EntityId;

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static async Task HandleBusinessRuleException(
        HttpContext context, BusinessRuleException ex)
    {
        context.Response.StatusCode = StatusCodes.Status409Conflict;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Conflito de regra de negócio",
            Detail = ex.Message,
            Type = "https://tools.ietf.org/html/rfc7807"
        };
        problemDetails.Extensions["ruleCode"] = ex.RuleCode;

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static async Task HandleInvalidOperationException(
        HttpContext context, InvalidOperationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status422UnprocessableEntity,
            Title = "Operação inválida",
            Detail = ex.Message,
            Type = "https://tools.ietf.org/html/rfc7807"
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private async Task HandleUnhandledException(
        HttpContext context, Exception ex)
    {
        _logger.LogError(ex, "Erro inesperado ao processar requisição");

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Erro interno do servidor",
            Detail = "Ocorreu um erro inesperado. Tente novamente mais tarde.",
            Type = "https://tools.ietf.org/html/rfc7807"
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
