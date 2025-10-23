using Duende.AccessTokenManagement;
using Duende.AccessTokenManagement.OpenIdConnect;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Web1.Pages;

public class SecureModel : PageModel
{
    public IEnumerable<Claim> Claims { get; private set; } = default!;
    public IDictionary<string, string?> Properties { get; private set; } = default!;

    public int ApiStatusCode { get; internal set; } = default!;

    public string? ApiResponse { get; internal set; }

    public int CustomerApiStatusCode { get; internal set; } = default!;

    private static HttpClient apiClient = new();

    public async Task OnGet()
    {
        var authResult = await HttpContext.AuthenticateAsync();

        var apiRequest = new HttpRequestMessage()
        {
            RequestUri = new("https://localhost:5010/api/Claims"),
        };

        // Microsoft's access token retrieval, doesn't care about expiry.
        //var accessToken = await HttpContext.GetTokenAsync("access_token");

        var accessTokenResult = await HttpContext.GetUserAccessTokenAsync();
        var accessToken = accessTokenResult.Token!.AccessToken;

        apiRequest.Headers.Authorization =
            new("Bearer", accessToken);

        var apiResult = await apiClient.SendAsync(apiRequest);

        ApiStatusCode = (int)apiResult.StatusCode;

        if (apiResult.IsSuccessStatusCode)
        {
            ApiResponse = await apiResult.Content.ReadAsStringAsync();
        }

        Claims = authResult.Principal!.Claims;
        Properties = authResult.Properties!.Items;

        apiRequest = new HttpRequestMessage()
        {
            // Alice is customer 42
            RequestUri = new("https://localhost:5010/api/Customer/42"),
        };

        var invoicesToken =
            await HttpContext.GetUserAccessTokenAsync(
                new UserTokenRequestParameters
                {
                    Resource = Resource.Parse("urn:invoices")
                });

        apiRequest.Headers.Authorization =
            new("Bearer", 
                invoicesToken.Token!.AccessToken);

        apiResult = await apiClient.SendAsync(apiRequest);

        CustomerApiStatusCode = (int)apiResult.StatusCode;

    }
}
