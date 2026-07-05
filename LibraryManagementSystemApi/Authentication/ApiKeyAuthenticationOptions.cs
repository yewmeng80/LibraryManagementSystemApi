using Microsoft.AspNetCore.Authentication;

namespace LibraryManagementSystemApi.Authentication;

public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
    public const string DefaultScheme = "ApiKey";
    public const string HeaderName = "X-Api-Key";

    // Well-known identity used to stamp CreatedBy/LastModifiedBy for requests authenticated with the shared API key.
    public static readonly Guid ClientId = Guid.Parse("11111111-1111-1111-1111-111111111111");
}
