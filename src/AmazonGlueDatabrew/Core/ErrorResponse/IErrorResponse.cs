using System.Threading;
using System.Threading.Tasks;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
