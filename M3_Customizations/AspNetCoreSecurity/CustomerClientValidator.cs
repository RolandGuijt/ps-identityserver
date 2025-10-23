using Duende.IdentityModel;
using Duende.IdentityServer.Validation;
using System.Security.Claims;

internal class CustomerClientValidator : ICustomAuthorizeRequestValidator
{
    public Task ValidateAsync(CustomAuthorizeRequestValidationContext context)
    {
        var client = context.Result.ValidatedRequest.Client;

        var user = context.Result.ValidatedRequest.Subject;

        if (client.Properties.TryGetValue("customerId", out var customerId)
            && user.Identity.IsAuthenticated)
        {
            var userCustomerId = user.FindFirstValue("customerId");

            if (customerId != userCustomerId)
            {
                context.Result.IsError = true;
                context.Result.Error = 
                    OidcConstants.AuthorizeErrors.UnmetAuthenticationRequirements;
                context.Result.ErrorDescription = "Client not allowed for this user";
            }
        }

        return Task.CompletedTask;
    }
}