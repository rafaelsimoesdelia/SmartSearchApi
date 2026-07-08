namespace vivestone.bff.Integrations.Configuration
{
    public class IntegrationServiceOptions
    {
        /// <summary>
        /// Chave usada para requisições no APIM
        /// </summary>
        public string SubscriptionKey { get; set; } = string.Empty;
        /// <summary>
        /// Secret usado para gerar o token para os microsserviços
        /// </summary>
        public string JwtSecret { get; set; } = string.Empty;
        /// <summary>
        /// Secret auxiliar para quando houver mais de um token para o mesmo microsserviço
        /// </summary>
        public string JwtSecretParticipant { get; set; } = string.Empty;
        /// <summary>
        /// Quando preenchido para <c>ApiNotificacao</c>, o BFF substitui o Bearer do app por um JWT
        /// compatível com a validação de sessão na API de Notificação (claim <c>cpf</c>).
        /// </summary>
        public ParticipantJwtForwardOptions ParticipantJwt { get; set; } = new();
        
    }
}
