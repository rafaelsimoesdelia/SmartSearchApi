namespace vivestone.bff.Core.Dtos.Requests
{
    public class GetSaldosTotaisContribuicaoRequest
    {
        public required int Empresa { get; set; }
        public required long Matricula { get; set; }
        public required short CodPlano { get; set; }
        public int? Codigo_Representante { get; set; }
        public DateTime? Data_Ref { get; set; }
    }
}
