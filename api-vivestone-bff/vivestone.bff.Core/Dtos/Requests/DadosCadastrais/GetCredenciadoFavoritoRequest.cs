using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Core.Dtos.Requests.DadosCadastrais
{
    public class GetCredenciadoFavoritoRequest : PagedRequest
    {
        public required string Cpf { get; set; }
    }
}
