namespace vivestone.bff.Core.Dtos.Requests.FacilAutorizacao
{

    namespace vivestone.bff.Core.Dtos.Requests
    {
        public class DemonstrativoUtilizacaoRequest
        {
            /// <summary>
            /// CPF no formato 999.999.999-99
            /// </summary>
            public string Cpf { get; set; } = string.Empty;

            /// <summary>
            /// Data inicial (primeiro dia do mês em ISO)
            /// </summary>
            public DateTime DataInicial { get; set; }

            /// <summary>
            /// Data final (mesmo valor da DataInicial)
            /// </summary>
            public DateTime DataFinal { get; set; }

            /// <summary>
            /// Indica se deve exibir parcelas
            /// </summary>
            public bool ExibirParcelas { get; set; } = true;

            /// <summary>
            /// Sempre true conforme regra do backend
            /// </summary>
            public bool GerarComoBeneficiario { get; set; } = true;
        }
    }
}
