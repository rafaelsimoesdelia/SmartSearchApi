namespace vivestone.bff.Core.Constants;

/// <summary>
/// Identificadores de rota para emissão de JWT de WebView (<c>POST /webview-tokens/{tipo}</c>).
/// </summary>
public static class WebViewTokenTypes
{
    public const string KitAdesao = "kit-adesao";
    public const string ExtratoMovimentacao = "extrato-movimentacao";
    public const string AvisoPagamento = "aviso-pagamento";
    public const string Beneficiarios = "beneficiarios";
    public const string Emprestimo = "emprestimo";
    public const string IrpfDocumentos = "irpf-documentos";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(
        StringComparer.OrdinalIgnoreCase
    )
    {
        KitAdesao,
        ExtratoMovimentacao,
        AvisoPagamento,
        Beneficiarios,
        Emprestimo,
        IrpfDocumentos,
    };
}
