using vivestone.bff.Core.Enums;

namespace vivestone.bff.Core.Dtos.Requests.NotificacaoVivest
{
    public class NotificacaoValidarRequest
    {
        public required string Cpf { get; set; } 
        public required string VerificationCode { get; set; }
        public required ReceptorType ReceptorType { get; set; }
    }
}
