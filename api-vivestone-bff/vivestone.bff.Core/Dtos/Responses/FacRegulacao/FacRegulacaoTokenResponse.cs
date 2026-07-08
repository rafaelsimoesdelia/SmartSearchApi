using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses.FacRegulacao
{
    public class FacRegulacaoTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; } = string.Empty;
    }
}
