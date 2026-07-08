namespace vivestone.bff.Core.Dtos.Requests
{
    public record DadosParticipanteRequest
    {
        public required double Registration { get; set; }
        public required int Organization { get; set; }
        public required int NumPlano { get; set; }
    }
}
