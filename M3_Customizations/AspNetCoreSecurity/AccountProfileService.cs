using System.Security.Claims;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;

namespace AspNetCoreSecurity;

public class AccountProfileService(ILogger<AccountProfileService> logger) 
    :DefaultProfileService(logger)
{
    public override async Task GetProfileDataAsync(ProfileDataRequestContext context)
    {
        await base.GetProfileDataAsync(context);
        var account = 
            context.RequestedResources.ParsedScopes.FirstOrDefault(x => 
                x.ParsedName == "account");
        if (account?.ParsedParameter != null)
        {
            context.IssuedClaims.Add(new Claim("account_id", 
                account.ParsedParameter));
        }
    }
}