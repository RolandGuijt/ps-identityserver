using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize("api1")]
public class ClaimsController : ControllerBase
{
    public async Task<IActionResult> OnGet()
    {
        var authResult = await HttpContext.AuthenticateAsync();

        var claims = authResult.Principal!.Claims.Select(c => $"{c.Type}:{c.Value}");

        return new ObjectResult(new
        {
            Message = "Hello Api!",
            IsAuthenticated = authResult.Principal?.Identity?.IsAuthenticated ?? false,
            Claims = string.Join(", ", claims)
        });
    }

}
