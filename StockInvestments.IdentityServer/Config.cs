using Duende.IdentityServer.Models;

namespace StockInvestments.IdentityServer
{
    public static class Config
    {
        public static IEnumerable<IdentityResource> IdentityResources =>
            new IdentityResource[]
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile(),
                new IdentityResource("roles", "User roles", new[] { "role" })
            };

        public static IEnumerable<ApiScope> ApiScopes =>
            new ApiScope[]
            {
                new ApiScope("stockinvestments.api", "Stock Investments API", new[] {"role"})
            };

        public static IEnumerable<ApiResource> ApiResources =>
            new ApiResource[]
            {
                new ApiResource("stockinvestments.api", "Stock Investments API")
                {
                    Scopes = { "stockinvestments.api" },
                    UserClaims = { "role" }
                }
            };

        public static IEnumerable<Client> Clients =>
            new Client[]
            {
                new Client
                {
                    ClientId = "stockinvestments.ui",
                    //Test both GrantTypes.Code and grantTypes.ResourceOwnerPassword ,grantTypes.Hybrid to see the difference in the token response
                    AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                   // RequirePkce = true,
                  //  RequireClientSecret = true,
                   // RedirectUris = { "https://localhost:7096/signin-oidc" },
                  //  PostLogoutRedirectUris = { "https://localhost:7096/signout-callback-oidc" },
                    ClientSecrets =
                    {
                        new Secret("secret".Sha256())
                    },
                    AllowedScopes = { "openid", "profile", "roles", "stockinvestments.api" },
                    AllowOfflineAccess = true,
                    AccessTokenLifetime = 3600
                }
            };
    }
}
