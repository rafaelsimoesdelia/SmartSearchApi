using System.Net.Mime;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Core.Dtos.Requests.MedHub;
using vivestone.bff.Core.Dtos.Responses.MedHub;

namespace SmartSearchApi.Controllers;

/// <summary>
/// Proxy público para a API MedHub (rede credenciada), sem autenticação JWT.
/// </summary>
[ApiController]
[Route("api/v1/medhub")]
[Tags("MedHub — Rede credenciada")]
public sealed class MedHubController(
    IMedHubHealthPlansService medHubHealthPlansService,
    IMedHubService medHubService,
    IMedHubSmartSearchService medHubSmartSearchService
) : ControllerBase
{
    [HttpGet("health-plans")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<JsonElement>> GetHealthPlansAsync(
        CancellationToken cancellationToken = default
    )
    {
        var data = await medHubHealthPlansService
            .GetOrderedCatalogAsync(cancellationToken)
            .ConfigureAwait(false);
        return Ok(data);
    }

    [HttpGet("specialty-registrations")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<JsonElement>> GetSpecialtyRegistrationsAsync(
        CancellationToken cancellationToken = default
    )
    {
        var data = await medHubService.GetSpecialtyRegistrationsAsync(cancellationToken);
        return Ok(data);
    }

    [HttpGet("google-places/autocomplete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<JsonElement>> GetGooglePlacesAutocompleteAsync(
        [FromQuery] string input,
        CancellationToken cancellationToken
    )
    {
        var data = await medHubService.GetGooglePlacesAutocompleteAsync(input, cancellationToken);
        return Ok(data);
    }

    [HttpGet("google-places/details")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<JsonElement>> GetGooglePlacesDetailsAsync(
        [FromQuery] string placeId,
        CancellationToken cancellationToken
    )
    {
        var data = await medHubService.GetGooglePlacesDetailsAsync(placeId, cancellationToken);
        return Ok(data);
    }

    [HttpGet("table-items")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<JsonElement>> GetTableItemsAsync(
        [FromQuery] string filter,
        [FromQuery] string healthPlanId,
        [FromQuery] int page = 1,
        [FromQuery] int perPage = 10,
        CancellationToken cancellationToken = default
    )
    {
        var data = await medHubService.GetTableItemsAsync(
            filter,
            healthPlanId,
            page,
            perPage,
            cancellationToken
        );
        return Ok(data);
    }

    /// <summary>
    /// Busca inteligente por palavra-chave clínica na rede credenciada.
    /// </summary>
    [HttpPost("smart-search")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(MedHubSmartSearchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MedHubSmartSearchResponse>> SmartSearchAsync(
        [FromBody] MedHubSmartSearchRequest request,
        CancellationToken cancellationToken
    )
    {
        var data = await medHubSmartSearchService.SearchAsync(request, cancellationToken);
        return Ok(data);
    }

    [HttpGet("addresses")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<JsonElement>> SearchAddressesAsync(
        [FromQuery] MedHubSearchAddressesRequest request,
        CancellationToken cancellationToken
    )
    {
        var data = await medHubService.SearchAddressesAsync(request, cancellationToken);
        return Ok(data);
    }

    [HttpGet("addresses/{addressId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<JsonElement>> GetAddressDetailAsync(
        [FromRoute] string addressId,
        [FromQuery] string healthPlanId,
        CancellationToken cancellationToken
    )
    {
        var data = await medHubService.GetAddressDetailAsync(
            addressId,
            healthPlanId,
            cancellationToken
        );
        return Ok(data);
    }

    [HttpGet("subnets/{subnetId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<JsonElement>> GetSubnetAsync(
        [FromRoute] string subnetId,
        [FromQuery] string serviceProviderId,
        CancellationToken cancellationToken
    )
    {
        var data = await medHubService.GetSubnetAsync(
            subnetId,
            serviceProviderId,
            cancellationToken
        );
        return Ok(data);
    }
}
