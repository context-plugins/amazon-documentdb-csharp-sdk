using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCertificates operation.
/// </summary>
public sealed record DescribeCertificatesRequest
{
    public required ActionDescribeCertificatesRequest Body { get; init; }
}
