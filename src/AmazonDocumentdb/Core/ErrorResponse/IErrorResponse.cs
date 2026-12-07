using System.Threading;
using System.Threading.Tasks;
using AmazonDocumentdb.Core.Models;

namespace AmazonDocumentdb.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
