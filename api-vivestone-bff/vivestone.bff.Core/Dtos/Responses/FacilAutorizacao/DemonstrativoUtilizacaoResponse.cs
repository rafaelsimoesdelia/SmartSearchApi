namespace vivestone.bff.Core.Dtos.Responses.FacilAutorizacao
{
    namespace vivestone.bff.Core.Dtos.Responses
    {
        public class DemonstrativoUtilizacaoResponse
        {
            /// <summary>
            /// Conteúdo do PDF em base64
            /// </summary>
            public string? Base64 { get; set; }

            /// <summary>
            /// Tipo do conteúdo retornado
            /// (application/pdf, application/json, etc)
            /// </summary>
            public string? ContentType { get; set; }

            /// <summary>
            /// Nome sugerido do arquivo
            /// </summary>
            public string? FileName { get; set; }

            /// <summary>
            /// Indica se a resposta foi retornada com sucesso
            /// </summary>
            public bool Sucesso { get; set; }

            /// <summary>
            /// Mensagem de erro (se houver)
            /// </summary>
            public string? MensagemErro { get; set; }
        }
    }
}
