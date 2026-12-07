using System;
using System.Threading.Tasks;
using BrevoDotNet.Client;
using Xunit;

namespace BrevoDotNet.Test.ClientTests
{
    /// <summary>
    /// Regression tests ensuring that <see cref="RateLimitProvider{TTokenBase}"/> routes tokens
    /// to the correct header-specific queue and never hands out a token registered for a
    /// different header.
    /// </summary>
    public class RateLimitProviderTests
    {
        [Fact]
        public async Task GetAsync_WithOnlyApiKeyRegistered_ReturnsApiKeyToken()
        {
            ApiKeyToken apiKeyToken = new("api-key-value", ClientUtils.ApiKeyHeader.Api_key);
            RateLimitProvider<ApiKeyToken> provider = new(new TokenContainer<ApiKeyToken>([apiKeyToken]));

            ApiKeyToken result = await provider.GetAsync("api-key", TestContext.Current.CancellationToken);

            Assert.Same(apiKeyToken, result);
        }

        [Fact]
        public async Task GetAsync_WithOnlyPartnerKeyRegistered_FallsBackToPartnerKeyForApiKeyRequest()
        {
            ApiKeyToken partnerToken = new("partner-key-value", ClientUtils.ApiKeyHeader.Partner_key);
            RateLimitProvider<ApiKeyToken> provider = new(new TokenContainer<ApiKeyToken>([partnerToken]));

            ApiKeyToken result = await provider.GetAsync("api-key", TestContext.Current.CancellationToken);

            Assert.Same(partnerToken, result);
        }

        [Fact]
        public async Task GetAsync_WithOnlyPartnerKeyRegistered_ReturnsPartnerKeyTokenForPartnerKeyRequest()
        {
            ApiKeyToken partnerToken = new("partner-key-value", ClientUtils.ApiKeyHeader.Partner_key);
            RateLimitProvider<ApiKeyToken> provider = new(new TokenContainer<ApiKeyToken>([partnerToken]));

            ApiKeyToken result = await provider.GetAsync("partner-key", TestContext.Current.CancellationToken);

            Assert.Same(partnerToken, result);
        }

        [Fact]
        public async Task GetAsync_WithBothKeysRegistered_ApiKeyRequestNeverReturnsPartnerToken()
        {
            ApiKeyToken apiKeyToken = new("api-key-value", ClientUtils.ApiKeyHeader.Api_key);
            ApiKeyToken partnerToken = new("partner-key-value", ClientUtils.ApiKeyHeader.Partner_key);
            RateLimitProvider<ApiKeyToken> provider = new(new TokenContainer<ApiKeyToken>([apiKeyToken, partnerToken]));

            for (int i = 0; i < 10; i++)
            {
                ApiKeyToken result = await provider.GetAsync("api-key", TestContext.Current.CancellationToken);
                Assert.Same(apiKeyToken, result);
            }
        }

        [Fact]
        public async Task GetAsync_WithBothKeysRegistered_PartnerKeyRequestNeverReturnsApiKeyToken()
        {
            ApiKeyToken apiKeyToken = new("api-key-value", ClientUtils.ApiKeyHeader.Api_key);
            ApiKeyToken partnerToken = new("partner-key-value", ClientUtils.ApiKeyHeader.Partner_key);
            RateLimitProvider<ApiKeyToken> provider = new(new TokenContainer<ApiKeyToken>([apiKeyToken, partnerToken]));

            for (int i = 0; i < 10; i++)
            {
                ApiKeyToken result = await provider.GetAsync("partner-key", TestContext.Current.CancellationToken);
                Assert.Same(partnerToken, result);
            }
        }

        [Fact]
        public async Task GetAsync_WithNoMatchingHeaderAndNoPartnerFallback_ThrowsKeyNotFoundException()
        {
            ApiKeyToken apiKeyToken = new("api-key-value", ClientUtils.ApiKeyHeader.Api_key);
            RateLimitProvider<ApiKeyToken> provider = new(new TokenContainer<ApiKeyToken>([apiKeyToken]));

            await Assert.ThrowsAsync<System.Collections.Generic.KeyNotFoundException>(
                () => provider.GetAsync("partner-key", TestContext.Current.CancellationToken).AsTask());
        }
    }
}
