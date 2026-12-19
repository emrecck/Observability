using Elasticsearch.Net;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Exceptions;
using Serilog.Sinks.Elasticsearch;

namespace Observability.Logging
{
    public class Logging
    {
        public static Action<HostBuilderContext, LoggerConfiguration> ConfigureLogging => (context, config) =>
        {
            var environment = context.HostingEnvironment;

            config.ReadFrom.Configuration(context.Configuration)
                  .Enrich.FromLogContext() // TraceId leri ve loglara ekler.
                  .Enrich.WithExceptionDetails()
                  .Enrich.WithProperty("Environment", environment.EnvironmentName)
                  .Enrich.WithProperty("AppName", context.HostingEnvironment.ApplicationName);

            var elasticSearch = context.Configuration.GetSection("ElasticSearch");
            var baseUrl = elasticSearch["BaseUrl"];
            var username = elasticSearch["Username"];
            var password = elasticSearch["Password"];
            var indexName = elasticSearch["IndexName"]?.Trim().ToLowerInvariant();

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var elasticSearchUri) ||
                (elasticSearchUri.Scheme != Uri.UriSchemeHttp && elasticSearchUri.Scheme != Uri.UriSchemeHttps))
            {
                throw new InvalidOperationException("ElasticSearch:BaseUrl must be an absolute HTTP or HTTPS URL.");
            }

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("ElasticSearch:Username and ElasticSearch:Password must be configured.");
            }

            if (string.IsNullOrWhiteSpace(indexName))
            {
                throw new InvalidOperationException("ElasticSearch:IndexName must be configured as the index name.");
            }

            config.WriteTo.Elasticsearch(new ElasticsearchSinkOptions(elasticSearchUri)
            {
                AutoRegisterTemplate = true,
                AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv8,
                DetectElasticsearchVersion = true,
                IndexFormat = $"{indexName}-{environment.EnvironmentName}-logs-{{0:yyyy.MM.dd}}",
                ModifyConnectionSettings = settings => settings.BasicAuthentication(username, password)
            });
        };
    }
}
