namespace vivestone.bff.Core.Dtos.Responses.DadosCadastrais
{
    public class ParticipanteVMReponse
    {
        public string? Nome { get; set; }
        public string? Cpf { get; set; }
        public DateTime? DataNascimento { get; set; }
        public TiposContatoTelefonicoVM Telefone { get; set; } = new();
        public TiposContatoEmailVM Email { get; set; } = new();
    }

    public class TiposContatoEmailVM
    {
        public string? Principal { get; set; }
        public string? Pessoal { get; set; }
        public string? Comercial { get; set; }
    }
    public class TiposContatoTelefonicoVM
    {
        public TelefoneModelVM Residencial { get; set; } = new();
        public TelefoneModelVM Celular { get; set; } = new();
    }
    public class TelefoneModelVM
    {
        public int? DDD { get; set; }
        public decimal? Numero { get; set; }
    }
}
