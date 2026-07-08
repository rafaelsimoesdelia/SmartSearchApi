using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Core.Interfaces
{
    public interface IDadosTokenIntegration
    {
        Task<
            GetDadosCadastraisResponse<GetSimuladorAposentadoriaDataResponse>
        > GetDadosSimuladorAposentadoriaAsync(int codEmpresa, double numRegistro, int numPlano);
        Task<GetDadosCadastraisResponse<GetDadosTokenDataResponse>> ObterDadosTokenAsync(
            int empresa,
            double matricula,
            int numPlano
        );
    }
}
