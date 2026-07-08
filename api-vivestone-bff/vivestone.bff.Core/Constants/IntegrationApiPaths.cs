namespace vivestone.bff.Core.Constants;

/// <summary>
/// Rotas relativas ao API Gateway (sem barra inicial). Templates usam placeholders <c>{nome}</c>.
/// </summary>
public static class IntegrationApiPaths
{
    public static class ApiExtratoMovimentacao
    {
        public const string ExtratoSaldoTotal =
            "apis/previdencia/api-extrato-movimentacao/v1/contribuicoes/extrato/saldo-total/{empresa}/{matricula}/{plano}";

        public const string ExtratoPlanos =
            "apis/previdencia/api-extrato-movimentacao/v1/Planos/{empresa}/{matricula}/{plano}";
    }

    /// <summary>
    /// Rotas no <strong>API Gateway</strong> para o microsserviço de extrato previdenciário (rentabilidade).
    /// </summary>
    /// <remarks>
    /// O deployment no AKS pode chamar-se <c>api-extrato-previdenciario</c>; no APIM o produto costuma permanecer como
    /// <c>apis/api-extrato/…</c> (mesmo prefixo usado pelo app legado). Se o gateway passar a expor outro path, alinhe aqui.
    /// </remarks>
    public static class ApiExtratoPrevidenciario
    {
        /// <summary>
        /// Template: <c>GET …/Authorize/Token/{{organization}}/{{registration}}</c> (somente subscription key no APIM).
        /// </summary>
        public const string AuthorizeToken =
            "apis/api-extrato/v1/Authorize/Token/{organization}/{registration}";

        /// <summary>
        /// Template alinhado ao ExtratoPrevidenciarioBackEnd:
        /// <c>GetPeriodRentability/{{productCode}}/{{monthsToReturn}}/{{rentabilityTypeId}}</c>.
        /// </summary>
        public const string RentabilidadePeriodo =
            "apis/api-extrato/v1/Rentability/GetPeriodRentability/{codigoPlano}/{meses}/{tipoRentabilidade}";
    }

    public static class ApiDadosCadastrais
    {
        public const string Salario =
            "apis/api-cadastro-dados-cadastrais/v1/previdencia/titular/salario/{empresa}/{matricula}";

        public const string DadosToken =
            "apis/api-cadastro-dados-cadastrais/v1/previdencia/titular/dadosToken/{codEmpresa}/{numRegistro}/{numPlano}";

        public const string DadosSimuladorAposentadoria =
            "apis/api-cadastro-dados-cadastrais/v1/previdencia/titular/dados-simulador-aposentadoria/{codEmpresa}/{numRegistro}/{numPlano}";

        public const string VivestoneHome =
            "apis/api-cadastro-dados-cadastrais/v1/home/vivestone/{cpf}";

        public const string VivestOneCarteirinhaDigital =
            "apis/api-cadastro-dados-cadastrais/v1/saude/vivestone/carteirinha-digital/{cpf}";

        public const string AtualizaEmail =
            "apis/api-cadastro-dados-cadastrais/v1/previdencia/contatos/atualiza-email";

        public const string AtualizaTelefone =
            "apis/api-cadastro-dados-cadastrais/v1/previdencia/contatos/atualiza-telefone";

        public const string Saldo = "apis/api-cadastro-dados-cadastrais/v1/previdencia/Saldo";
        public const string ConsultaGrupoFamiliarFacil =
            "apis/api-cadastro-dados-cadastrais/v1/Saude/consulta-grupo-familiar/{cpf}";
        public const string GetParticipante =
            "apis/api-cadastro-dados-cadastrais/v1/previdencia/Participante";

        public const string DadosCarteirinhaUnimed =
            "apis/api-cadastro-dados-cadastrais/v1/Unimed/dados-carteirinha";

        public const string GetCredenciados =
            "apis/api-cadastro-dados-cadastrais/v1/saude/credenciados";

        public const string DeleteCredenciadoFavorito =
            "apis/api-cadastro-dados-cadastrais/v1/saude/credenciados";

        public const string PostCredenciadoFavorito =
            "apis/api-cadastro-dados-cadastrais/v1/saude/credenciados";
    }

    public static class ApiNotificacao
    {
        public const string NotificacaoVivestUsuarioModulo =
            "apis/api-notificacao/api/v1.0/notificacao-usuarios/{modulo}";

        public const string NotificacaoVivestUsuarioNaoLidasCount =
            "apis/api-notificacao/api/v1.0/notificacao-usuarios/{modulo}/nao-lidas/count";

        public const string NotificacaoVivestUsuarioPorId =
            "apis/api-notificacao/api/v1.0/notificacao-usuarios/{idNotificacaoUsuario}";

        public const string NotificacaoVivestUsuarioMarcarTodasLidas =
            "apis/api-notificacao/api/v1.0/notificacao-usuarios/marcar-todas-lidas/{modulo}";

        public const string NotificacaoConfirmacaoSms =
            "apis/api-notificacao/v1/Notificacao/confirmacao-sms";

        public const string NotificacaoConfirmacaoEmail =
            "apis/api-notificacao/v1/Notificacao/confirmacao-email";

        public const string NotificacaoConfirmacaoValidar =
            "apis/api-notificacao/v1/Notificacao/validar";
    }

    public static class ApiContribuicaoPrevidencia
    {
        public const string ContribuicaoBasicaAtual =
            "apis/contribuicao-previdencia-api/v1/Contribuicao/basica/atual";

        public const string ContribuicaoVoluntariaAtual =
            "apis/contribuicao-previdencia-api/v1/Contribuicao/voluntaria/atual";
    }

    /// <summary>
    /// Rotas do microsserviço <c>api-simulador-regime-tributario</c> no API Gateway.
    /// </summary>
    public static class ApiSimuladorRegimeTributario
    {
        /// <summary>
        /// Template:
        /// <c>GET …/v1/simulacao/{{empresa}}/{{plano}}/{{matricula}}/{{tipoSimulacao}}</c>
        /// (<c>tipoSimulacao</c>: 1 = benefício, 2 = resgate).
        /// </summary>
        public const string DadosSimulacao =
            "apis/api-simulador-regime-tributario/v1/simulacao/{empresa}/{plano}/{matricula}/{tipoSimulacao}";
    }

    public static class ApiFacilAutorizacao
    {
        /// <summary>
        /// Extrato mensal de utilização (Chatbot Financeiro), produto <c>facil-autorizacao</c> no APIM.
        /// </summary>
        public const string DemonstrativoUtilizacao =
            "apis/facil-autorizacao/api/Chatbot/Financeiro/DemonstrativoUtilizacao";

        /// <summary>
        /// Demonstrativo de IR (PDF/base64), produto <c>facil-autorizacao</c> no APIM.
        /// </summary>
        public const string DemonstrativoIr =
            "apis/facil-autorizacao/api/Chatbot/Financeiro/DemonstrativoIR";
    }

    public static class ApiProtheus
    {
        /// <summary>
        /// Template: <c>GET …/apis/protheus/rest/FCWS0602/get_all?cpf={cpf}</c> (somente subscription key no APIM).
        /// </summary>
        public const string Boletos = "apis/protheus/rest/FCWS0602/get_all?cpf={cpf}";
    }

    /// <summary>
    /// Produto catch-all <c>apis/facil</c> no APIM; o sufixo (ex. <c>Api/Beneficiario/Carencias</c>) é concatenado pelo BFF.
    /// </summary>
    public static class ApiFacil
    {
        public const string GatewayPrefix = "apis/facil";
    }

    /// <summary>
    /// Produto catch-all <c>apis/squidex</c> no APIM (proxy para conteúdo/assets www3; autenticação client_credentials no APIM).
    /// </summary>
    public static class ApiSquidex
    {
        public const string Documentos = "apis/squidex/content/vivest-portal/documentos";

        public const string ModalTemplate = "apis/squidex/content/vivest-portal/modal/{modalId}";

        public const string PesquisaSiteSettings = "apis/squidex/content/site-settings/pesquisa";

        public const string NoticiasLista = "apis/squidex/content/vivest-portal/noticias";

        public const string NoticiaPorIdTemplate =
            "apis/squidex/content/vivest-portal/noticias/{noticiaId}";

        public const string AssetTemplate = "apis/squidex/assets/vivest-portal/{idImagem}";
    }

    public static class FacRegulacao
    {
        public const string Token = "token";
    }

    public static class ApiAdesaoAutomatica
    {
        public const string TitularBeneficiario =
            "apis/api-adesao-automatica-previdencia/v1/titular/detalhado";
    }

    /// <summary>
    /// Produto <c>api-prestadores</c> no APIM — consultas de rede credenciada (views Oracle DB Link).
    /// </summary>
    public static class ApiPrestadores
    {
        public const string TiposEstabelecimentoPorPlano =
            "apis/api-prestadores/v1/ConsultaRedeCredenciada/tipos-estabelecimento?codPlano={codPlano}";

        public const string EspecialidadesPorPlano =
            "apis/api-prestadores/v1/ConsultaRedeCredenciada/especialidades?codPlano={codPlano}";
    }
}
