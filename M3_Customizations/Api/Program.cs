using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddAuthentication()
    .AddJwtBearer(opt =>
    {
        opt.Authority = "https://localhost:5000";

        // We're using the simple scope-based model, so there
        // is no audience to validate.
        // And now that we have added resources to get and audience,
        // the audience validation is authorization and not part
        // of authentication so we still don't validate it here.
        opt.TokenValidationParameters.ValidateAudience = false;

        // No, we still don't want the claim names to change!
        opt.MapInboundClaims = false;

        // Default is 5 minutes which is mad when we have time sync
        // on our servers. Cannot set to 0, need 1 to allow for
        // race conditions on stepping the clock.
        opt.TokenValidationParameters.ClockSkew = TimeSpan.FromSeconds(1);
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("api1", p =>
    {
        // Kind bad naming, require authenticated caller.
        p.RequireAuthenticatedUser();

        p.RequireClaim("scope", "api1");
    })
    .AddPolicy("customer", p =>
    {
        // Not really user (naming is hard) - require valid access token.
        p.RequireAuthenticatedUser();

        // Check that client is allowed to use this set of APIs, checking scope
        p.RequireClaim("scope", "customer");

        // Enforce the right audience/resource to require resource isolation
        p.RequireClaim("aud", "urn:invoices");

        p.RequireAssertion(ctx =>
        {
            var requestedCustomerId = ctx.Resource?.ToString();

            var customerIdClaim = ctx.User.FindFirstValue("customerId");

            return requestedCustomerId == customerIdClaim;
        });
    });

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
