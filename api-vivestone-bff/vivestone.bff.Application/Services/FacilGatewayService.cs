using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Application.Models;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services;

/// <summary>
/// Orquestra o POST catch-all Fácil: validação de path, chamada à integração, telemetria (path, CPF, deviceId, tempo)
/// e extração de detalhe em respostas 404 do backend.
/// </summary>
public sealed class FacilGatewayService(
    IFacilGatewayIntegration integration,
    IHttpContextAccessor httpContextAccessor,
    ILogger<FacilGatewayService> logger
) : IFacilGatewayService
{
    private const string FacilNotFoundDefaultDetail = "Não há dados a serem visualizados";

    private static readonly JsonSerializerOptions FacilProxyJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly IFacilGatewayIntegration _integration = integration;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly ILogger<FacilGatewayService> _logger = logger;

    /// <inheritdoc />
    public async Task<FacilGatewayPostResult> ExecutePostAsync(
        string path,
        Stream requestBody,
        string? contentType,
        CancellationToken cancellationToken
    )
    {
        path = NormalizeFacilSuffixPath(path);
        var sw = Stopwatch.StartNew();
        var (cpf, deviceId) = ResolveCallerIdentity();

        try
        {
            var validation = ValidatePath(path);
            if (validation is { } errorMessage)
            {
                sw.Stop();
                LogFacilRequest(path, cpf, deviceId, sw.ElapsedMilliseconds, "400_validation");
                return FacilGatewayPostResult.FromValidation(errorMessage);
            }

            HttpResponseMessage downstream;
            try
            {
                downstream = await _integration
                    .PostAsync(path, requestBody, contentType, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (ArgumentException ex)
            {
                sw.Stop();
                LogFacilRequest(path, cpf, deviceId, sw.ElapsedMilliseconds, "400_argument");
                return FacilGatewayPostResult.FromValidation(ex.Message);
            }

            if (downstream.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                var detail = await ResolveNotFoundDetailAsync(downstream, cancellationToken)
                    .ConfigureAwait(false);
                downstream.Dispose();
                sw.Stop();
                LogFacilRequest(path, cpf, deviceId, sw.ElapsedMilliseconds, "404");
                return FacilGatewayPostResult.FromNotFound(detail);
            }

            sw.Stop();
            LogFacilRequest(
                path,
                cpf,
                deviceId,
                sw.ElapsedMilliseconds,
                ((int)downstream.StatusCode).ToString()
            );
            return FacilGatewayPostResult.FromDownstream(downstream);
        }
        catch
        {
            sw.Stop();
            LogFacilRequest(path, cpf, deviceId, sw.ElapsedMilliseconds, "error");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<FacilGatewayPostResult> ExecutePostJsonAsync<T>(
        string path,
        T body,
        CancellationToken cancellationToken
    )
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(body, FacilProxyJsonOptions);
        await using var stream = new MemoryStream(bytes);
        return await ExecutePostAsync(path, stream, "application/json", cancellationToken)
            .ConfigureAwait(false);
    }

    private void LogFacilRequest(
        string path,
        string? cpf,
        string? deviceId,
        long elapsedMs,
        string outcome
    )
    {
        _logger.LogInformation(
            "Facil gateway POST concluído: Path={Path}, Cpf={Cpf}, DeviceId={DeviceId}, ElapsedMs={ElapsedMs}, Outcome={Outcome}",
            path,
            cpf ?? "(não informado)",
            deviceId ?? "(não informado)",
            elapsedMs,
            outcome
        );
    }

    /// <summary>
    /// Alinha o sufixo ao que a webapi Fácil espera: remove espaços, normaliza barras e decodifica
    /// segmentos escapados (ex.: <c>Api%2FBeneficiario</c> vindo de gateways/clientes).
    /// </summary>
    private static string NormalizeFacilSuffixPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return path;
        }

        var trimmed = path.Trim().TrimStart('/').Replace('\\', '/');
        return WebUtility.UrlDecode(trimmed) ?? trimmed;
    }

    private static string? ValidatePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return "Informe o sufixo após /facil/ (ex.: Api/Beneficiario/Carencias).";
        }

        if (!path.StartsWith("Api/", StringComparison.OrdinalIgnoreCase))
        {
            return "O sufixo deve começar com Api/ (ex.: Api/Beneficiario/Carencias).";
        }

        if (path.Contains("..", StringComparison.Ordinal))
        {
            return "Caminho inválido.";
        }

        return null;
    }

    private (string? Cpf, string? DeviceId) ResolveCallerIdentity()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            return (null, null);
        }

        var cpf =
            user.FindFirst("cpf")?.Value
            ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var deviceId = user.FindFirst("deviceId")?.Value;

        return (cpf, deviceId);
    }

    private static async Task<string> ResolveNotFoundDetailAsync(
        HttpResponseMessage downstream,
        CancellationToken cancellationToken
    )
    {
        var detail = FacilNotFoundDefaultDetail;
        if (downstream.Content is not { } notFoundContent)
        {
            return detail;
        }

        var mediaType = notFoundContent.Headers.ContentType?.MediaType;
        if (
            !string.IsNullOrEmpty(mediaType)
            && mediaType.Contains("json", StringComparison.OrdinalIgnoreCase)
        )
        {
            var raw = await notFoundContent
                .ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            if (TryExtractFacilExceptionMessage(raw, out var extracted))
            {
                detail = extracted;
            }
        }

        return detail;
    }

    private static bool TryExtractFacilExceptionMessage(
        string? jsonBody,
        [NotNullWhen(true)] out string? message
    )
    {
        message = null;
        if (string.IsNullOrWhiteSpace(jsonBody))
        {
            return false;
        }

        try
        {
            using var doc = JsonDocument.Parse(jsonBody);
            if (
                doc.RootElement.TryGetProperty("ExceptionMessage", out var prop)
                && prop.ValueKind == JsonValueKind.String
            )
            {
                var text = prop.GetString()?.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    message = text;
                    return true;
                }
            }
        }
        catch (JsonException)
        {
            // corpo não é JSON Fácil — usa mensagem padrão
        }

        return false;
    }
}
