using vivestone.bff.Core.Enums;

namespace vivestone.bff.Core.Dtos.Requests.FacRegulacao
{
    public class FacRegulacaoRequest
    {
        public string MetodoHttp { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string? ContentType { get; set; } = string.Empty;
        public Dictionary<string, string> Headers { get; set; } = [];
        public Dictionary<string, string> Query { get; set; } = [];
        public string Body { get; set; } = string.Empty;
        public Dictionary<string, string> Form { get; set; } = [];        
    }
}