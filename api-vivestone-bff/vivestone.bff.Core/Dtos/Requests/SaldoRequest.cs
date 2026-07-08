using System;
using System.Collections.Generic;
using System.Text;

namespace vivestone.bff.Core.Dtos.Requests
{
    public sealed class SaldoRequest
    {
        public DateTime? DataReferencia { get; set; }

        public required string Organization { get; set; } = string.Empty;
        public required string Registration { get; set; } = string.Empty;
        public required string NumPlano { get; set; } = string.Empty;
    }
}
