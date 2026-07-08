using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses
{
    /// <summary>Envelope alinhado à API de dados cadastrais (<c>data</c> + <c>errors</c>).</summary>
    public class GetDadosCadastraisResponse<TData>
        where TData : class
    {
        [JsonPropertyName("data")]
        public TData? Data { get; set; }

        [JsonPropertyName("errors")]
        public List<object> Errors { get; set; } = [];
    }
}
