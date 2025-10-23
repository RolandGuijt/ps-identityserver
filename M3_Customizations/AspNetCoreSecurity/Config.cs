using Duende.IdentityServer.Models;

internal class Config
{
    public static ICollection<Client> Clients { get; } =
        [
            new()
            {
                ClientId = "Web1",
                ClientSecrets = { new("3245u8dgfskjl32".Sha256()) },

                RedirectUris = { "https://localhost:5001/signin-oidc" },

                AllowedGrantTypes = GrantTypes.Code,

                AllowedScopes = { "openid", "profile", "api1", "customer", "account" },
                AllowOfflineAccess = true,

                FrontChannelLogoutUri = "https://localhost:5001/signout-oidc",

                PostLogoutRedirectUris = { "https://localhost:5001/signout-callback-oidc" },

                // This will put everything in the id token instead of
                // using the user info endpoint.
                // AlwaysIncludeUserClaimsInIdToken = true;

                RequireConsent = true,

                // Normal behaviour is to just copy the existing access token on refresh and
                // issue a new access token with new timestamps. Use this setting to force
                // re-evaluation of claims (calling ClaimsService/ProfileService)
                UpdateAccessTokenClaimsOnRefresh = true,
                
                Properties = { { "customerId", "42"} }
            },
        ];
    public static IEnumerable<IdentityResource> IdentityResources { get; } =
        [
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
        ];

    public static IEnumerable<ApiScope> ApiScopes { get; } =
        [
            new("api1"),
            new("customer", "Manage Customer Records", [ "customerId" ]),
            new("account")
        ];

    public static IEnumerable<ApiResource> ApiResources { get; } =
        [
            new("urn:invoices")
            {
                Scopes = { "customer" },
                RequireResourceIndicator = true
            }
        ];
}