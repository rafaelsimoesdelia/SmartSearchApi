using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;

namespace vivestone.bff.Application.Security
{
    public sealed class JwtTokenGenerator : IJwtTokenGenerator
    {
        private static readonly JsonSerializerOptions WebViewPayloadJsonOptions = new()
        {
            PropertyNamingPolicy = null,
            WriteIndented = false,
        };

        public string GenerateToken(
            IDictionary<string, string> data,
            string secret,
            TimeSpan expiresIn
        )
        {
            var now = DateTimeOffset.UtcNow;

            var claims = new List<Claim>();

            foreach (var item in data)
            {
                claims.Add(new Claim(item.Key, item.Value));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                notBefore: now.UtcDateTime,
                expires: now.Add(expiresIn).UtcDateTime,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Assina JWT HS256 compatível com o app (<c>crypto-js</c>): aceita secrets &lt; 256 bits
        /// (ex.: <c>VIVEST-AVISO-PAGAMENTO-PRD</c>), que o <see cref="JsonWebTokenHandler"/> rejeita.
        /// </summary>
        public string GenerateTokenFromPayload(IDictionary<string, object> payload, string secret)
        {
            const string headerJson = """{"alg":"HS256","typ":"JWT"}""";
            var payloadJson = JsonSerializer.Serialize(payload, WebViewPayloadJsonOptions);

            var headerPart = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
            var payloadPart = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));
            var data = $"{headerPart}.{payloadPart}";

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var signaturePart = Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(data)));

            return $"{data}.{signaturePart}";
        }

        private static string Base64UrlEncode(byte[] bytes) =>
            Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}
