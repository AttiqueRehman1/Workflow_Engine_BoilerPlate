using System.ComponentModel.DataAnnotations;

namespace Wfe.Infrastructure.Email;

/// <summary>Configuration section <c>Email</c>.</summary>
public sealed class EmailOptions
{
    public const string SectionName = "Email";

    [Required]
    [EmailAddress]
    public string FromAddress { get; set; } = "no-reply@workflow-engine.local";

    [Required]
    public string FromName { get; set; } = "Workflow Engine";

    /// <summary>Folder where <see cref="PickupDirectoryEmailSender"/> writes .eml files. Defaults to a temp folder.</summary>
    public string? PickupDirectory { get; set; }
}
