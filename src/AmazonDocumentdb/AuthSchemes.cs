using AmazonDocumentdb.Core;
using AmazonDocumentdb.Core.Authentication;
using AmazonDocumentdb.Core.Authentication.ApiKey;

namespace AmazonDocumentdb;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDocumentdbClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DOCUMENTDB_SIGV4"));
    }
}
