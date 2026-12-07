using AmazonDocumentdb.Core.Models;
using AmazonDocumentdb.Servers;

namespace AmazonDocumentdb;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi(string path) =>
        _options.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi.Resolve(_environment, path);
}
