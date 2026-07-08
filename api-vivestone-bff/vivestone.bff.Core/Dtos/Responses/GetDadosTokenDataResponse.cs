using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses
{
    public class GetDadosTokenDataResponse
    {
        public int? NumIdntfRptant { get; set; }
        public string? NomePlano { get; set; }
        public long? CpfParticipante { get; set; }
        public string? Perfil { get; set; }
        public string? Admissao { get; set; }
        public string? NumeroPlano { get; set; }
        public IReadOnlyList<object> Contribuicoes { get; set; } = [];
        public string? Organization { get; set; }
        public string? NomeParticipante { get; set; }
        public long? Cpf { get; set; }
        public string? AdesaoPlano { get; set; }
        public string? Celular { get; set; }
        public string? Registration { get; set; }
        public string? DataNascimento { get; set; }
        public string? Email { get; set; }
    }
}
