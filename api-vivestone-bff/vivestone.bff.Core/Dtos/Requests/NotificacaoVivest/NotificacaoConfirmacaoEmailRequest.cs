using System;
using System.Collections.Generic;
using System.Text;

namespace vivestone.bff.Core.Dtos.Requests.NotificacaoVivest
{
    public class NotificacaoConfirmacaoEmailRequest
    {
        public required string Cpf { get; set; }
        public required string Receptor { get; set; }
    }
}
