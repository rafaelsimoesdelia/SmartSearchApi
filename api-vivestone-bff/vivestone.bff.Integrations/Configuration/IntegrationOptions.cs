namespace vivestone.bff.Integrations.Configuration
{
    public class IntegrationsOptions
    {
        public string ApiGateWay { get; set; } = string.Empty;

        /// <summary>
        /// Serviços externos integrados
        /// </summary>
        public Dictionary<string, IntegrationServiceOptions> Services { get; set; } = [];

        /// <summary>
        /// API MedHub (Rede Credenciada / saúde), chamada diretamente pelo BFF — não passa pelo API Gateway Vivest.
        /// </summary>
        public MedHubOptions MedHub { get; set; } = new();

        public FacRegulacaoOptions FacRegulacao { get; set; } = new();
    }
}
