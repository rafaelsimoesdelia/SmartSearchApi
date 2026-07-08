namespace vivestone.bff.Core.Dtos.Requests;

/// <summary>
/// Solicitação da carteirinha digital Vivest One (CPF consultado na API de dados cadastrais / Facil).
/// </summary>
public sealed record GetVivestOneCarteirinhaDigitalRequest
{
    /// <summary>CPF do beneficiário (11 dígitos ou com formatação; a API de cadastro normaliza).</summary>
    public required string Cpf { get; init; }
}
