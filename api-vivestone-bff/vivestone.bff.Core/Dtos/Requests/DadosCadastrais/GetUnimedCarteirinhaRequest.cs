namespace vivestone.bff.Core.Dtos.Requests.DadosCadastrais
{
    public sealed class GetUnimedCarteirinhaRequest
    {
        public required string Cpf { get; set; }
        public string? NumeroBeneficiario { get; set; }
        public string? NomeBeneficiario { get; set; }
        public string? Situacao { get; set; }         
    }
}