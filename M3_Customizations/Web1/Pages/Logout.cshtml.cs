using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web1.Pages;

public class LogoutModel : PageModel
{
    public IActionResult OnPost()
    {
        //await HttpContext.SignOutAsync();
        //return Redirect("/");

        AuthenticationProperties Properties = new()
        {
            RedirectUri = "/"
        };

        return SignOut(Properties, "oidc", "Cookies");
    }
}
