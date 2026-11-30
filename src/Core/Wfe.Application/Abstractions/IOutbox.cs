namespace Wfe.Application.Abstractions;

/// <summary>
/// Adds an outbound effect to the current unit of work (ADR-005). Wfe.Worker delivers it after
/// commit, so nothing leaves the system inside a request.
/// </summary>
public interface IOutbox
{
    /// <param name="containsSecrets">True when the payload holds a secret (link token, code); it is scrubbed once sent.</param>
    void Enqueue<TPayload>(string type, TPayload payload, bool containsSecrets)
        where TPayload : class;
}
