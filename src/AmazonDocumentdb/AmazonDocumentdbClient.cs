using System.Net.Http;
using AmazonDocumentdb.Api;
using AmazonDocumentdb.Core;
using AmazonDocumentdb.Core.Configuration;
using AmazonDocumentdb.Core.Logging;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon DocumentDB with MongoDB compatibility. 5 operation(s).
/// </summary>
public sealed class AmazonDocumentdbClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDocumentdbClient(HttpClient httpClient, AmazonDocumentdbClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDocumentdbClient/2014-10-31 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2014-10-31"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DOCUMENTDB_LOG"),
            "AmazonDocumentdbClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AmazonDocumentdbApi AmazonDocumentdbApi => field ??= new AmazonDocumentdbApi(_rawClient, _server, _auth);

    public ClusterApi ClusterApi => field ??= new ClusterApi(_rawClient, _server, _auth);

    public ClusterSnapshotApi ClusterSnapshotApi => field ??= new ClusterSnapshotApi(_rawClient, _server, _auth);

    public DbClusterApi DbClusterApi => field ??= new DbClusterApi(_rawClient, _server, _auth);

    public DbClusterParameterGroupApi DbClusterParameterGroupApi =>
        field ??= new DbClusterParameterGroupApi(_rawClient, _server, _auth);

    public DbClusterSnapshotApi DbClusterSnapshotApi => field ??= new DbClusterSnapshotApi(_rawClient, _server, _auth);

    public DbSubnetGroupApi DbSubnetGroupApi => field ??= new DbSubnetGroupApi(_rawClient, _server, _auth);

    public EventSubscriptionApi EventSubscriptionApi => field ??= new EventSubscriptionApi(_rawClient, _server, _auth);

    public GlobalClusterApi GlobalClusterApi => field ??= new GlobalClusterApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public TagApi TagApi => field ??= new TagApi(_rawClient, _server, _auth);
}
