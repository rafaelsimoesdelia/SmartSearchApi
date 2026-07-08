using vivestone.bff.Core.Enums;

namespace vivestone.bff.Core.Dtos.Requests
{
    public sealed class UpdateEmailParticipanteRequest
    {
        public required long Cpf { get; set; }
        public required int CodEmprs { get; set; }
        public required int NumRgtroEmprg { get; set; }
        public int? NumIdntfRptant { get; set; }
        public required string Email { get; set; }
        public required TipoEmail TipoEmail { get; set; }
    }
}
