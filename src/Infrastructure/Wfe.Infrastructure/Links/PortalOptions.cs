using System.ComponentModel.DataAnnotations;

namespace Wfe.Infrastructure.Links;

/// <summary>Configuration section <c>Portal</c>: the public address of Wfe.Portal used in emailed links.</summary>
public sealed class PortalOptions
{
    public const string SectionName = "Portal";

    [Required]
    public Uri? BaseUrl { get; set; }
}
