using AspNetCoreSecurity;
using Duende.IdentityServer;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Always configure data proteciton
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new("c:\\temp\\dpkeys"))
    .ProtectKeysWithDpapi() // Simple on Windows, probably not good for real world
    .SetApplicationName("demo");

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ManageCustomer", p =>
    {
        p.RequireAuthenticatedUser();

        // Turns out to be wrong, requirements are
        // either a manager anywhere or anyone in sales.
        //p.RequireRole("manager");
        //p.RequireClaim("department", "sales");

        // RequireAssertion = just let me write the code!
        p.RequireAssertion(ctx =>
            ctx.User.IsInRole("manager") || ctx.User.HasClaim("department", "sales")
        );
    });

builder.Services.AddIdentityServer(opt =>
{
    // Use events to implement audit logging.
    opt.Events.RaiseSuccessEvents = true;
    opt.Events.RaiseErrorEvents = true;
    opt.Events.RaiseInformationEvents = true;
}
    )
    .AddInMemoryIdentityResources(Config.IdentityResources)
    .AddInMemoryApiScopes(Config.ApiScopes)
    .AddInMemoryClients(Config.Clients)
    .AddTestUsers(TestUsers.Users)
    .AddScopeParser<ScopeParser>()
    .AddProfileService<AccountProfileService>()
    //.AddCustomAuthorizeRequestValidator<CustomerClientValidator>()
    .AddInMemoryApiResources(Config.ApiResources);

builder.Services.AddAuthentication()
    .AddOpenIdConnect("oidc", opt =>
    {
        opt.Authority = "https://localhost:5015";
        opt.ClientId = "web";

        // No thanks Microsoft, don't change claim names to XML/URL-style
        opt.MapInboundClaims = false;

        opt.SignInScheme = IdentityServerConstants.ExternalCookieAuthenticationScheme;
    });

var app = builder.Build();

app.UseStaticFiles();

app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path == "/userbefore")
    {
        await ctx.Response.WriteAsync($"Current User (checked before UseAuthentication(): {ctx.User.Identity!.Name}");
    }
    else
    {
        await next.Invoke();

        Console.WriteLine($"Current User (checked after rest of pipeline was invoked) {ctx.User.Identity!.Name}");
    }
});

// Added automatically at the start of the pipeline.
//app.UseAuthentication(); <<-- Included in UseIdentityServer
app.UseIdentityServer();

app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path == "/userafter")
    {
        await ctx.Response.WriteAsync($"Current User (checked after UseAuthentication(): {ctx.User.Identity!.Name}");
    }
    else
    {
        await next.Invoke();
    }
});

// Find out what endpoint to run, but don't run it yet.
app.UseRouting();

// Needs to go after UseRouting & UseAuthentication
app.UseAuthorization();

app.MapRazorPages();

// Runs the resolved endpoint. Implicitly added at the end of the pipeline.
// app.UseEndpoints();

app.Run();