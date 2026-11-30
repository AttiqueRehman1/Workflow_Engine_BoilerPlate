namespace Wfe.Application.Abstractions;

/// <summary>New entity ids (UUIDv7). Use this instead of <c>Guid.NewGuid()</c> outside Infrastructure.</summary>
public interface IIdGenerator
{
    Guid NewId();
}
