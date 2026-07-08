using System;
using System.Collections.Generic;
using System.Text;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services
{
    public class ProtheusService(
    IProtheusIntegration integration
    ) : IProtheusService
    {
        private readonly IProtheusIntegration _integration = integration;
        public async Task<GetBoletosResponse?> ObterBoletoAsync(decimal cpf)
        {
            return await _integration.ObterBoletoAsync(cpf);
        }
    }
}
