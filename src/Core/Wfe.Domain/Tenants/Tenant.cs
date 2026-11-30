using Wfe.Domain.Common;

namespace Wfe.Domain.Tenants;

/// <summary>
/// A customer company. It is the tenant itself, so it is not <see cref="ITenantOwned"/>.
/// Starts Pending in Sandbox and becomes Active when the admin verifies the email.
/// </summary>
public sealed class Tenant
{
    public const int MaxNameLength = 200;

    private Tenant()
    {
        Code = string.Empty;
        Name = string.Empty;
        Country = string.Empty;
        TimeZone = string.Empty;
        BrandColor = Tenants.BrandColor.DefaultValue;
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; }

    public string Name { get; private set; }

    public Industry Industry { get; private set; }

    public CompanySize? Size { get; private set; }

    public string Country { get; private set; }

    public string TimeZone { get; private set; }

    public WorkspaceLanguage DefaultLanguage { get; private set; }

    public string BrandColor { get; private set; }

    public TenantStatus Status { get; private set; }

    public TenantEnvironment Environment { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset TermsAcceptedAt { get; private set; }

    public DateTimeOffset? ActivatedAt { get; private set; }

    public bool CanSignIn => Status == TenantStatus.Active;

    public static Tenant Register(Guid id, CompanyCode code, TenantProfile profile, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(profile);

        if (id == Guid.Empty)
        {
            throw new DomainException("tenant.id-required", "A company needs an id.");
        }

        var name = profile.Name?.Trim() ?? string.Empty;
        if (name.Length is 0 or > MaxNameLength)
        {
            throw new DomainException("tenant.name-invalid", $"The company name must be 1 to {MaxNameLength} characters.");
        }

        var utcNow = now.ToUniversalTime();
        return new Tenant
        {
            Id = id,
            Code = code.Value,
            Name = name,
            Industry = profile.Industry,
            Size = profile.Size,
            Country = profile.Country.ToUpperInvariant(),
            TimeZone = profile.TimeZone,
            DefaultLanguage = profile.DefaultLanguage,
            BrandColor = profile.BrandColor.Value,
            Status = TenantStatus.Pending,
            Environment = TenantEnvironment.Sandbox,
            CreatedAt = utcNow,
            TermsAcceptedAt = utcNow,
        };
    }

    /// <summary>Activates a Pending company. Activating an Active company again changes nothing.</summary>
    public void Activate(DateTimeOffset now)
    {
        switch (Status)
        {
            case TenantStatus.Active:
                return;
            case TenantStatus.Pending:
                Status = TenantStatus.Active;
                ActivatedAt = now.ToUniversalTime();
                return;
            default:
                throw new DomainException("tenant.not-activatable", "A suspended company cannot be activated by email verification.");
        }
    }
}
