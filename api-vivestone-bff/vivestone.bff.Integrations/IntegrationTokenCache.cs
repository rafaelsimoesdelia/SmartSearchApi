using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Integrations
{
    public sealed class IntegrationTokenCache(
        IConnectionMultiplexer multiplexer,
        IMemoryCache cache,
        ILogger<IntegrationTokenCache> logger
    ) : IIntegrationTokenCache
    {
        private readonly IConnectionMultiplexer _multiplexer = multiplexer;
        private readonly IDatabase _redis = multiplexer.GetDatabase();
        private readonly IMemoryCache _memory = cache;
        private readonly ILogger<IntegrationTokenCache> _logger = logger;

        public async Task<string?> GetAsync(string key)
        {
            try
            {
                _logger.LogDebug(
                    "Integração token cache GET: tentando Redis (IsConnected={IsConnected}). Key: {CacheKey}",
                    _multiplexer.IsConnected,
                    key
                );

                var redisValue = await _redis.StringGetAsync(key);

                if (redisValue.HasValue)
                {
                    _logger.LogDebug(
                        "Integração token cache GET: hit no Redis. Key: {CacheKey}",
                        key
                    );
                    return redisValue.ToString();
                }

                _logger.LogDebug("Integração token cache GET: miss no Redis. Key: {CacheKey}", key);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Integração token cache GET: erro ao ler Redis (IsConnected={IsConnected}); tentando memória. Key: {CacheKey}",
                    _multiplexer.IsConnected,
                    key
                );
            }

            if (
                _memory.TryGetValue(key, out string? memoryValue)
                && !string.IsNullOrWhiteSpace(memoryValue)
            )
            {
                _logger.LogDebug(
                    "Integração token cache GET: hit na memória (Redis miss ou indisponível). Key: {CacheKey}",
                    key
                );
                return memoryValue;
            }

            _logger.LogDebug(
                "Integração token cache GET: miss total (nem Redis nem memória). Key: {CacheKey}",
                key
            );
            return null;
        }

        public async Task SetAsync(string key, string token, TimeSpan ttl)
        {
            _memory.Set(key, token, ttl);
            _logger.LogDebug(
                "Integração token cache SET: gravado em IMemoryCache (sempre). Key: {CacheKey}, TTL: {Ttl}",
                key,
                ttl
            );

            try
            {
                _logger.LogDebug(
                    "Integração token cache SET: tentando Redis (IsConnected={IsConnected}). Key: {CacheKey}, TTL: {Ttl}",
                    _multiplexer.IsConnected,
                    key,
                    ttl
                );

                var redisAccepted = await _redis.StringSetAsync(key, token, ttl);
                if (redisAccepted)
                {
                    _logger.LogDebug(
                        "Integração token cache SET: gravado no Redis com sucesso. Key: {CacheKey}, TTL: {Ttl}",
                        key,
                        ttl
                    );
                }
                else
                {
                    _logger.LogWarning(
                        "Integração token cache SET: Redis retornou false para StringSet (token pode não ter sido persistido). Key: {CacheKey}",
                        key
                    );
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Integração token cache SET: falha ao gravar no Redis (IsConnected={IsConnected}); token ficou só na memória deste processo. Key: {CacheKey}",
                    _multiplexer.IsConnected,
                    key
                );
            }
        }
    }
}
