namespace vivestone.bff.Core.Dtos.Responses
{
    public class GetSimuladorAposentadoriaDataResponse
    {
        /// <summary>
        /// Valor total das contribuições voluntárias.
        /// </summary>
        public decimal ValorVoluntaria { get; init; }

        /// <summary>
        /// Valor total das contribuições básicas.
        /// </summary>
        public decimal ValorBasica { get; init; }

        /// <summary>
        /// Data de nascimento do participante.
        /// </summary>
        public DateTime DataNascimento { get; init; }

        /// <summary>
        /// Data de adesão ao plano de benefício.
        /// </summary>
        public DateTime DataAdesao { get; init; }

        /// <summary>
        /// Número do plano de benefício.
        /// </summary>
        public int NumeroPlano { get; init; }

        /// <summary>
        /// Descrição do plano de benefício.
        /// </summary>
        public string DescricaoPlano { get; init; } = string.Empty;
    }
}
