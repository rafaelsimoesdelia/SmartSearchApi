using System;
using System.Collections.Generic;
using System.Text;

namespace vivestone.bff.Core.Interfaces
{
    public interface IIntegrationTokenCache
    {
        Task<string?> GetAsync(string key);
        Task SetAsync(string key, string token, TimeSpan ttl);
    }
}
