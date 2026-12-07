using AmazonDocumentdb.Servers;

namespace AmazonDocumentdb;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApiOptions DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi { get; set; } = new();
}
