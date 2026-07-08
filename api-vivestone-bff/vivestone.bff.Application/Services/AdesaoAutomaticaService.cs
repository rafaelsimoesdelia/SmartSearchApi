using System;
using System.Collections.Generic;
using System.Text;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services;

public class AdesaoAutomaticaService(
    IAdesaoAutomaticaIntegration integration
    ) : IAdesaoAutomaticaService
{
    private readonly IAdesaoAutomaticaIntegration _integration = integration;
    public async Task<GetTitularBeneficiarioResponse?> ObterTitularBeneficiarioAsync(int codEmpresa, double numRegistro, int numPlano)
    {
        return await _integration.ObterTitularBeneficiarioAsync(codEmpresa, numRegistro, numPlano);
    }
}
