using System.Net.Http;

namespace AmazonGlueDatabrew.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
