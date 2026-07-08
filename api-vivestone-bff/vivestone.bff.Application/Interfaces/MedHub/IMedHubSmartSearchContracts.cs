using vivestone.bff.Application.Models.MedHub.SmartSearch;

using vivestone.bff.Core.Dtos.Requests.MedHub;

using vivestone.bff.Core.Dtos.Responses.MedHub;



namespace vivestone.bff.Application.Interfaces.MedHub;



/// <summary>

/// Orquestra a busca inteligente na rede credenciada MedHub a partir de palavra-chave clínica.

/// </summary>

public interface IMedHubSmartSearchService

{

    /// <summary>

    /// Interpreta <paramref name="request"/>.<see cref="MedHubSmartSearchRequest.Keyword"/> e consulta o MedHub.

    /// </summary>

    Task<MedHubSmartSearchResponse> SearchAsync(

        MedHubSmartSearchRequest request,

        CancellationToken cancellationToken = default

    );

}



/// <summary>

/// Extrai especialidades de uma palavra-chave clínica (sintoma, exame ou parte do corpo).

/// </summary>

public interface ISearchIntentParser

{

    /// <summary>

    /// Analisa a palavra-chave usando o catálogo de especialidades MedHub e overrides JSON.

    /// </summary>

    ParsedSearchIntent Parse(string query, IReadOnlyList<SpecialtyCatalogEntry> catalog);

}



/// <summary>

/// Resolve especialidade a partir da palavra-chave e do catálogo MedHub.

/// </summary>

public interface ISpecialtyIntentResolver

{

    /// <summary>

    /// Mapeia termos clínicos/sinônimos para entradas do catálogo de especialidades.

    /// Retorna múltiplas sugestões quando a consulta é ambígua (ex.: dor no corpo).

    /// </summary>

    IReadOnlyList<SpecialtyMatch> Resolve(

        string query,

        IReadOnlyList<SpecialtyCatalogEntry> catalog

    );

}



/// <summary>

/// Fornece o catálogo de especialidades MedHub com cache em memória.

/// </summary>

public interface ISpecialtyCatalogProvider

{

    /// <summary>

    /// Obtém o catálogo normalizado de especialidades.

    /// </summary>

    Task<IReadOnlyList<SpecialtyCatalogEntry>> GetCatalogAsync(

        CancellationToken cancellationToken = default

    );

}



/// <summary>

/// Converte filtros da tela + especialidade inferida em parâmetros do endpoint MedHub <c>/address</c>.

/// </summary>

public interface ISmartSearchQueryMapper

{

    /// <summary>

    /// Monta <see cref="MedHubSearchAddressesRequest"/> a partir dos filtros da tela e da intenção.

    /// </summary>

    MedHubSearchAddressesRequest Map(

        MedHubSmartSearchRequest request,

        ParsedSearchIntent intent

    );

}



/// <summary>

/// Monta a resposta enriquecida da busca inteligente.

/// </summary>

public interface ISmartSearchResponseBuilder

{

    /// <summary>

    /// Combina intenção, filtros e resultados MedHub em <see cref="MedHubSmartSearchResponse"/>.

    /// </summary>

    MedHubSmartSearchResponse Build(

        MedHubSmartSearchRequest request,

        ParsedSearchIntent intent,

        MedHubSearchAddressesRequest medHubRequest,

        System.Text.Json.JsonElement results

    );

}


