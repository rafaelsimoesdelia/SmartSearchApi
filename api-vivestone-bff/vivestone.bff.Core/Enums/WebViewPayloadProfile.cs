namespace vivestone.bff.Core.Enums;

/// <summary>
/// Perfil de claims assinadas no JWT de WebView.
/// </summary>
public enum WebViewPayloadProfile
{
    /// <summary>Pacote completo retornado por <c>dadosToken</c> (portal / kits).</summary>
    DadosTokenFull = 0,

    /// <summary>Empréstimo: <c>iss</c>, <c>aud</c> e identificação do participante.</summary>
    Loan = 1,

    /// <summary>Documentos IRPF: subset com <c>nomeParticipante</c> em maiúsculas.</summary>
    IrpfDocuments = 2,
}
