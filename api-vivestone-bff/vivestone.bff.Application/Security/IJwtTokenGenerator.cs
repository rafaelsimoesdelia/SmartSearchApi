using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Application.Security
{
    public interface IJwtTokenGenerator
    {
        /// <summary>JWT com claims string (integrações legadas).</summary>
        string GenerateToken(IDictionary<string, string> data, string secret, TimeSpan expiresIn);

        /// <summary>
        /// JWT HS256 com claims tipadas (números, arrays) para WebViews do portal.
        /// </summary>
        string GenerateTokenFromPayload(IDictionary<string, object> payload, string secret);
    }
}
