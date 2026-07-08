using System.Net;

namespace vivestone.bff.Core.Dtos.Responses.FacRegulacao
{
    public class FacRegulacaoResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public object Body { get; set; } = new();
    }
}
