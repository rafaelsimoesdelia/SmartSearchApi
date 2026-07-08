namespace vivestone.bff.Application.Exceptions;

/// <summary>
/// Lançada quando o cliente envia um CPF/documento na query que não corresponde ao token de sessão.
/// </summary>
public sealed class CpfDocumentMismatchException()
    : Exception("O documento informado não corresponde ao participante autenticado.") { }
