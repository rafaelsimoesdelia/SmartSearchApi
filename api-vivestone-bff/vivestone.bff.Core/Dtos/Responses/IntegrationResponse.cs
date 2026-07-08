using System.Net;

namespace vivestone.bff.Core.Dtos.Responses
{
    public class IntegrationResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public string Content { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
    }
}
