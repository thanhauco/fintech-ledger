using IdentityServer4.Models;

public static class Config
{
    public static IEnumerable<ApiScope> ApiScopes =>
        new List<ApiScope> { new ApiScope("ledger", "Ledger API") };

    public static IEnumerable<Client> Clients =>
        new List<Client>
        {
            new Client
            {
                ClientId = "fintech_portal",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = false,
                RedirectUris = { "http://localhost:8080/callback" },
                AllowedScopes = { "openid", "profile", "ledger" }
            }
        };
}