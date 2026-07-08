using System;
using System.Collections.Generic;
using System.Text;
using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Core.Interfaces;

public interface IAdesaoAutomaticaIntegration
{
    Task<GetTitularBeneficiarioResponse?> ObterTitularBeneficiarioAsync(int codEmpresa, double numRegistro, int numPlano);
}
