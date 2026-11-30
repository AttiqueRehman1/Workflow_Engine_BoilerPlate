using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Wfe.Infrastructure.BotCheck;

internal sealed class BotCheckOptionsValidator(IHostEnvironment environment) : IValidateOptions<BotCheckOptions>
{
    public const string TestingEnvironment = "Testing";

    public ValidateOptionsResult Validate(string? name, BotCheckOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (!string.Equals(options.Provider, BotCheckOptions.NoProvider, StringComparison.OrdinalIgnoreCase))
        {
            return ValidateOptionsResult.Fail(
                $"Bot check provider '{options.Provider}' is not supported yet. Add its adapter in Wfe.Infrastructure/BotCheck.");
        }

        return environment.IsDevelopment() || environment.IsEnvironment(TestingEnvironment)
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(
                $"BotCheck:Provider is '{BotCheckOptions.NoProvider}' in {environment.EnvironmentName}. A real bot-check provider is required outside Development (ADR-017).");
    }
}
