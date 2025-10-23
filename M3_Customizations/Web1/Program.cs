using Duende.AccessTokenManagement.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// Always configure Data Protection explicitly
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new("c:\\temp\\dpkeys"))
    .ProtectKeysWithDpapi()
    .SetApplicationName("Web1");

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultScheme = "Cookies";
    opt.DefaultChallengeScheme = "oidc";
})
    .AddCookie("Cookies", opt =>
    {
        opt.Cookie.Name = "Web1";
    })
    .AddOpenIdConnect("oidc", opt =>
    {
        opt.Authority = "https://localhost:5000";

        opt.ClientId = "Web1";
        opt.ClientSecret = "3245u8dgfskjl32";

        opt.Scope.Add("api1");
        opt.Scope.Add("customer");
        
        opt.Scope.Add("offline_access");
        opt.Scope.Add("account:458");

        opt.Resource = "urn:invoices";

        opt.ResponseType = "code";

        // No, don't "fix" the claim names, they are fine as they are. Thank you.
        opt.MapInboundClaims = false;

        opt.SaveTokens = true;

        // This is the right way to get all the user information.
        opt.GetClaimsFromUserInfoEndpoint = true;
    });

builder.Services.AddOpenIdConnectAccessTokenManagement(opt =>
{
    // Default is 1 minute which is good for real life, but
    // we have a 10 second access token expiry and want lower refresh threshold.
    opt.RefreshBeforeExpiration = TimeSpan.FromSeconds(5);
});

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages()
    .RequireAuthorization(); // Require authenticated user on all pages.

app.Run();
