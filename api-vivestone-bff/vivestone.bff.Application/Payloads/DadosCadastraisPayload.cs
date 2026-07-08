using System;
using System.Collections.Generic;
using System.Text;
using vivestone.bff.Application.Context;
using Vivestone.Bff.Application.Payloads;

namespace vivestone.bff.Application.Payloads
{
    public sealed class DadosCadastraisPayload
    {
        public int NumIdntfRptant { get; init; }
        public string NomePlano { get; init; } = string.Empty;
        public long CpfParticipante { get; init; }
        public string Perfil { get; init; } = string.Empty;
        public DateTime Admissao { get; init; }
        public string NumeroPlano { get; init; } = string.Empty;
        public IReadOnlyList<object> Contribuicoes { get; init; } = [];
        public string Organization { get; init; } = string.Empty;
        public string NomeParticipante { get; init; } = string.Empty;
        public long Cpf { get; init; }
        public DateTime AdesaoPlano { get; init; }
        public string Celular { get; init; } = string.Empty;
        public string Registration { get; init; } = string.Empty;
        public string DataNascimento { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
    }
}
