using System.Threading;
using System.Threading.Tasks;
using Workfront.Core.Models;

namespace Workfront.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
