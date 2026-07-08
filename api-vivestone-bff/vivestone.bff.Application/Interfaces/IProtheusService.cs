using System;
using System.Collections.Generic;
using System.Text;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Dtos.Responses.DadosCadastrais;

namespace vivestone.bff.Application.Interfaces
{
    public interface IProtheusService
    {
        Task<GetBoletosResponse?> ObterBoletoAsync(decimal cpf);
    }
}
