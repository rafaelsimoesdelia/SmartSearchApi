namespace vivestone.bff.Core.Dtos.Responses.DadosCadastrais
{
    public class CredenciadoFavoritoResponse
    {
        public required string Cpf { get; set; }
        public required string ProviderId { get; set; }
        public required string HealthPlanId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public int EssentialNetwork { get; set; }
        public List<string>? Specialties { get; set; }
    }
}
