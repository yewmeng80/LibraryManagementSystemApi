using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace LibraryManagementSystemApi.Authentication;

public class ApiKeyAuthenticationHandler(
    IOptionsMonitor<ApiKeyAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IConfiguration configuration,
    IHostEnvironment environment)
    : AuthenticationHandler<ApiKeyAuthenticationOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ApiKeyAuthenticationOptions.HeaderName, out var providedKey))
        {
            return Task.FromResult(AuthenticateResult.Fail($"Missing '{ApiKeyAuthenticationOptions.HeaderName}' header."));
        }

        var configuredKey = environment.IsDevelopment()
            ? configuration["Authentication:ApiKey"]
            : GetApiKeyFromSecretManager(configuration, environment);

        if (string.IsNullOrEmpty(configuredKey) || providedKey != configuredKey)
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid API key."));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "ApiKeyClient"),
            new Claim(ClaimTypes.NameIdentifier, ApiKeyAuthenticationOptions.ClientId.ToString())
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    private static string GetApiKeyFromSecretManager(IConfiguration configuration, IHostEnvironment environment)
    {
        // TODO: secret manager not yet decided (e.g. Azure Key Vault, AWS Secrets Manager, HashiCorp Vault).
        // Wire up the chosen provider here to fetch "Authentication:ApiKey" for the current environment.
        throw new NotImplementedException(
            $"API key retrieval from a secret manager is not yet implemented for the '{environment.EnvironmentName}' environment.");
    }
}
