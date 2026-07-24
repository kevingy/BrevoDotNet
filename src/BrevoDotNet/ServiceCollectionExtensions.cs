using System.Text.Json;
using BrevoDotNet.Api;
using BrevoDotNet.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using static BrevoDotNet.Client.ClientUtils;

namespace BrevoDotNet
{
    /// <summary>
    /// Extension methods for configuring Brevo services in an <see cref="IServiceCollection"/>.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds Brevo services to the specified <see cref="IServiceCollection"/>.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
        /// <param name="apiKey">The Brevo API key for authentication.</param>
        /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
        public static IServiceCollection AddBrevo(this IServiceCollection services, string apiKey)
        {
            services.AddSingleton<JsonSerializerOptionsProvider>(provider =>
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    PropertyNameCaseInsensitive = true,
                    // ... other config
                };
                return new JsonSerializerOptionsProvider(options);
            });

            services.AddHttpClient();

            services.AddTransient<SMTPApiEvents>();

            services.AddSingleton<TokenProvider<ApiKeyToken>, RateLimitProvider<ApiKeyToken>>(
                x =>
                {
                    var apiKeyToken = new ApiKeyToken(apiKey, ApiKeyHeader.Api_key);
                    return new RateLimitProvider<ApiKeyToken>(new TokenContainer<ApiKeyToken>([apiKeyToken]));
                });

            services.AddTransient<SMTPApi>();

            return services;
        }

        /// <summary>
        /// Adds Brevo services to the specified <see cref="IServiceCollection"/>.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to add services to.</param>
        /// <param name="configuration">The configuration (reserved for future use).</param>
        /// <param name="apiKey">The Brevo API key for authentication.</param>
        /// <returns>The <see cref="IServiceCollection"/> so that additional calls can be chained.</returns>
        public static IServiceCollection AddBrevo(this IServiceCollection services,
#pragma warning disable IDE0060
            IConfiguration configuration,
#pragma warning restore IDE0060
            string apiKey)
        {
            services.AddSingleton<JsonSerializerOptionsProvider>(provider =>
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    PropertyNameCaseInsensitive = true,
                    // ... other config
                };
                return new JsonSerializerOptionsProvider(options);
            });

            services.AddHttpClient();

            services.AddTransient<SMTPApiEvents>();

            services.AddSingleton<TokenProvider<ApiKeyToken>, RateLimitProvider<ApiKeyToken>>(
                x =>
                {
                    var apiKeyToken = new ApiKeyToken(apiKey, ApiKeyHeader.Api_key);
                    return new RateLimitProvider<ApiKeyToken>(new TokenContainer<ApiKeyToken>([apiKeyToken]));
                });

            services.AddTransient<SMTPApi>();

            return services;
        }
    }
}