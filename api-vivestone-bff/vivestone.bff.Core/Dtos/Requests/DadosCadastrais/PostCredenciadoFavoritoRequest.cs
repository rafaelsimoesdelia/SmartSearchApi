using System;
using System.Collections.Generic;
using System.Text;
using vivestone.bff.Core.Enums;

namespace vivestone.bff.Core.Dtos.Requests.DadosCadastrais
{
    public sealed class PostCredenciadoFavoritoRequest
    {
        public required string Cpf { get; set; }
        public required string ProviderId { get; set; }
        public required string HealthPlanId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public CredenciandoSourceEnum Source { get; set; }
        public int EssentialNetwork { get; set; }
        public List<string>? Specialties { get; set; }
    }
}
