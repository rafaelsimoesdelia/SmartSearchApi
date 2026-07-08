namespace vivestone.bff.Core.Dtos.Requests.DadosCadastrais
{
    public sealed class BeneficiarioRequest
    {
        /// <summary>
        /// Cpf
        /// </summary>
        /// <value></value>
        public required string Cpf { get; set; }

        /// <summary>
        /// Codigo Empresa
        /// </summary>
        /// <value></value>
        public int Empresa { get; set; }

        /// <summary>
        /// Codigo Matricula
        /// </summary>
        /// <value></value>
        public string Matricula { get; set; } = string.Empty;

        /// <summary>
        /// Codigo Plano Previdencia
        /// </summary>
        /// <value></value>
        public int CodPlano { get; set; }
    }
}
