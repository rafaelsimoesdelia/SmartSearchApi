namespace vivestone.bff.Core.Dtos.Requests.FacilAutorizacao
{
    namespace vivestone.bff.Core.Dtos.Requests
    {
        /// <summary>
        /// Corpo alinhado ao <c>POST …/api/Chatbot/Financeiro/DemonstrativoIR</c> no produto APIM facil-autorizacao.
        /// </summary>
        public class DemonstrativoIrRequest
        {
            /// <summary>
            /// CPF somente dígitos (ex.: <c>23596470838</c>) ou mascarado, conforme contrato da origem.
            /// </summary>
            public string Cpf { get; set; } = string.Empty;

            /// <summary>
            /// Ano de exercício do IR (ex.: <c>2023</c>).
            /// </summary>
            public int AnoExercicio { get; set; }
        }
    }
}
