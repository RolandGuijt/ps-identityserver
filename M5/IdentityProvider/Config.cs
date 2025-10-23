using Duende.IdentityServer.Models;

namespace IdentityProvider;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
    [
        new IdentityResources.OpenId(),
        new IdentityResources.Profile(),
        new IdentityResource("globomantics", ["employeeno"])
    ];

    public static IEnumerable<ApiScope> ApiScopes =>
    [
        new ApiScope("customer.read"),
        new ApiScope("customer.admin"),
        new ApiScope("conferenceapi"),
    ];
    
    public static IEnumerable<ApiResource> ApiResources =>
    [
        new ApiResource("customerapi", "Customer API")
        {
            Scopes = { "customer.read", "customer.admin" },
        },
        new ApiResource("conferenceapi", "Conferences API")
        {
            Scopes = { "conferenceapi" }
        }
    ];

    public static IEnumerable<Client> Clients =>
    [
        // m2m client credentials flow client
            new Client
            {
                ClientId = "m2m.client",
                ClientName = "Client Credentials Client",

                AllowedGrantTypes = GrantTypes.ClientCredentials,
                ClientSecrets = { new Secret("511536EF-F270-4058-80CA-1C89C192F69A".Sha256()) },

                AllowedScopes = { "customer.read" }
            },

            // interactive client using code flow + pkce
            new Client
            {
                ClientId = "interactive",
                ClientSecrets = { new Secret("49C1A7E1-0C79-4A89-A3D6-A37998FB86B0".Sha256()) },

                AllowedGrantTypes = GrantTypes.Code,

                RedirectUris = { "https://localhost:44300/signin-oidc" },
                FrontChannelLogoutUri = "https://localhost:44300/signout-oidc",
                PostLogoutRedirectUris = 
                    { "https://localhost:44300/signout-callback-oidc" },

                RequireConsent = true,
                AllowOfflineAccess = true,
                PushedAuthorizationLifetime = 1,
                
                AllowedScopes = { "openid", "profile", "globomantics", "conferenceapi" },
            }
    ];
}
