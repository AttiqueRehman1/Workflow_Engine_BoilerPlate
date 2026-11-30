using Wfe.Application.Abstractions;

namespace Wfe.Api.Correlation;

internal sealed class HttpCorrelationContext(IHttpContextAccessor httpContextAccessor) : ICorrelationContext
{
    public string? CorrelationId => httpContextAccessor.HttpContext?.TraceIdentifier;
}
