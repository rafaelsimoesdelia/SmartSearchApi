using System;
using System.Collections.Generic;
using System.Text;
using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Application.Interfaces;

public interface IAdesaoAutomaticaService
{
    Task<GetTitularBeneficiarioResponse?> ObterTitularBeneficiarioAsync(int codEmpresa, double numRegistro, int numPlano);
}
