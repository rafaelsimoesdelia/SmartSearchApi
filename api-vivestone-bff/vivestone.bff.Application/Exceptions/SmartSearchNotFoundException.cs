namespace vivestone.bff.Application.Exceptions;

/// <summary>
/// Regra de negócio da busca inteligente que deve retornar HTTP 404 ao cliente.
/// </summary>
public sealed class SmartSearchNotFoundException(string message) : Exception(message);
