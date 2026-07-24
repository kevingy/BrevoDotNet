using System;
using System.Linq;
using System.Net.Http;
using BrevoDotNet.Api;
using BrevoDotNet.Client;
using BrevoDotNet.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace BrevoDotNet.Test.Api
{
    public class TransactionalConfigurationTests
    {
        [Fact]
        public void ClientUtilsDefaultsUseBrevoV3()
        {
            Assert.Equal("https://api.brevo.com/v3", ClientUtils.BASE_ADDRESS);
            Assert.Equal("api.brevo.com", ClientUtils.HOST);
            Assert.Equal("/v3", ClientUtils.CONTEXT_PATH);
            Assert.Equal("https", ClientUtils.SCHEME);
        }

        [Fact]
        public void ApiKeyTokenUsesRawValueByDefault()
        {
            ApiKeyToken token = new("test-key", ClientUtils.ApiKeyHeader.Api_key);
            HttpRequestMessage request = new();

            token.UseInHeader(request);

            Assert.True(request.Headers.TryGetValues("api-key", out var values));
            Assert.Equal("test-key", values!.Single());
        }

        [Fact]
        public void DefaultHttpClientBaseAddressUsesBrevoV3()
        {
            using IHost host = Host.CreateDefaultBuilder([])
                .ConfigureApi((context, services, options) =>
                {
                    options.AddTokens(new ApiKeyToken("test-key", ClientUtils.ApiKeyHeader.Api_key));
                })
                .Build();

            var smtpApi = host.Services.GetRequiredService<ISMTPApi>();

            Assert.NotNull(smtpApi.HttpClient.BaseAddress);
            Assert.Equal(new Uri(ClientUtils.BASE_ADDRESS), smtpApi.HttpClient.BaseAddress);
        }
    }
}
