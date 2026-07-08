using System.Diagnostics;
using System.Net.Mime;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using vivestone.bff.Application.Exceptions;

namespace SmartSearchApi.Middleware;

/// <summary>
/// Converte exceções de domínio em ProblemDetails (RFC 7807).
/// </summary>
public sealed class GlobalExceptionHandlerMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionHandlerMiddleware> logger
)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            logger.LogError(
                ex,
                "Exceção não tratada. TraceId={TraceId}",
                Activity.Current?.TraceId.ToString()
            );

            context.Response.Clear();
            context.Response.ContentType = MediaTypeNames.Application.ProblemJson;

            var (statusCode, problem) = ex switch
            {
                SmartSearchNotFoundException notFound => (
                    StatusCodes.Status404NotFound,
                    CreateProblem(context, StatusCodes.Status404NotFound, notFound.Message)
                ),
                ArgumentException argument => (
                    StatusCodes.Status400BadRequest,
                    CreateProblem(context, StatusCodes.Status400BadRequest, argument.Message)
                ),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    CreateProblem(
                        context,
                        StatusCodes.Status500InternalServerError,
                        "Ocorreu um erro interno ao processar a solicitação."
                    )
                ),
            };

            problem.Extensions["traceId"] =
                Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(problem, JsonOptions),
                context.RequestAborted
            );
        }
    }

    private static ProblemDetails CreateProblem(
        HttpContext context,
        int status,
        string detail
    ) =>
        new()
        {
            Status = status,
            Title = GetTitle(status),
            Detail = detail,
            Instance = context.Request.Path,
        };

    private static string GetTitle(int status) =>
        status switch
        {
            StatusCodes.Status400BadRequest => "Requisição inválida",
            StatusCodes.Status404NotFound => "Recurso não encontrado",
            _ => "Erro interno do servidor",
        };
}
