using System.ComponentModel.DataAnnotations;

namespace vivestone.bff.Core.Dtos.Requests.MedHub;

/// <summary>
/// Parâmetros de consulta para <c>GET /address</c> no MedHub, alinhados ao app (Rede Credenciada).
/// </summary>
public sealed class MedHubSearchAddressesRequest
{
    [RegularExpression("^\\d{11}$", ErrorMessage = "Document deve ter 11 dígitos.")]
    public string? Document { get; set; }

    [Required(ErrorMessage = "HealthPlanId é obrigatório.")]
    public string HealthPlanId { get; set; } = string.Empty;

    public string? Type { get; set; }

    public string? Name { get; set; }

    public string? SpecialtyRegistration { get; set; }

    public string? AttendanceType { get; set; }

    public bool? EssentialNetwork { get; set; }

    public string? LocalizationType { get; set; }

    public decimal? MaxDistance { get; set; }

    public decimal? Lat { get; set; }

    public decimal? Long { get; set; }

    public string? OsmId { get; set; }

    public string? TableItemId { get; set; }

    public int Page { get; set; } = 1;

    public int PerPage { get; set; } = 10;
}
