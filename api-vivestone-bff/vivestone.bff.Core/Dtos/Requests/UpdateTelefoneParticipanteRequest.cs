using System;
using vivestone.bff.Core.Enums;

namespace vivestone.bff.Core.Dtos.Requests
{
    public sealed class UpdateTelefoneParticipanteRequest
    {
        public required long Cpf { get; set; }
        public required int CodEmprs { get; set; }
        public required int NumRgtroEmprg { get; set; }
        public int? NumIdntfRptant { get; set; }
        public required string DddTel { get; set; } = string.Empty;
        public required string Telefone { get; set; } = string.Empty;
        public required TipoContatoTelefone TipoContatoTelefone { get; set; }
    }
}
