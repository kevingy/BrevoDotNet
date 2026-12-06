using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BrevoDotNet.Api;
using BrevoDotNet.Client;
using BrevoDotNet.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace BrevoDotNet.Test.Api
{
    /// <summary>
    /// Contract-style regression tests for representative non-transactional endpoints,
    /// verifying request composition (method, path, auth header) without calling the real Brevo API.
    /// </summary>
    public class NonTransactionalContractTests
    {
        private sealed class CapturingHandler : HttpMessageHandler
        {
            public HttpRequestMessage? LastRequest { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{}")
                });
            }
        }

        private static (IHost Host, CapturingHandler Handler) CreateHost()
        {
            CapturingHandler handler = new();

            IHost host = Host.CreateDefaultBuilder([])
                .ConfigureApi((context, services, options) =>
                {
                    options.AddTokens(new ApiKeyToken("test-key", ClientUtils.ApiKeyHeader.Api_key));
                    options.AddApiHttpClients(
                        client => client.BaseAddress = new Uri(ClientUtils.BASE_ADDRESS),
                        builder => builder.ConfigurePrimaryHttpMessageHandler(() => handler));
                })
                .Build();

            return (host, handler);
        }

        [Fact]
        public async Task GetAccountAsync_SendsGetRequestToAccountEndpointWithApiKeyHeader()
        {
            var (host, handler) = CreateHost();
            var accountApi = host.Services.GetRequiredService<IAccountApi>();

            await accountApi.GetAccountAsync(TestContext.Current.CancellationToken);

            Assert.NotNull(handler.LastRequest);
            Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
            Assert.Equal(new Uri("https://api.brevo.com/v3/account"), handler.LastRequest.RequestUri);
            Assert.True(handler.LastRequest.Headers.TryGetValues("api-key", out var values));
            Assert.Equal("test-key", values!.GetEnumerator() is var e && e.MoveNext() ? e.Current : null);
        }

        [Fact]
        public void ContactsApi_UsesConfiguredBrevoBaseAddress()
        {
            var (host, _) = CreateHost();
            var contactsApi = host.Services.GetRequiredService<IContactsApi>();

            Assert.Equal(new Uri(ClientUtils.BASE_ADDRESS), contactsApi.HttpClient.BaseAddress);
        }
    }
}
