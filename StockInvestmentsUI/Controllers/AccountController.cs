using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;

namespace StockInvestmentsUI.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet("/signin")]
        public IActionResult SignIn()
        {
            return Challenge(new AuthenticationProperties
            {
                RedirectUri = "/"
            });
        }

        [HttpGet("/signout")]
        public IActionResult SignOutUser()
        {
            return SignOut(new AuthenticationProperties
            {
                RedirectUri = "/"
            },
            "Cookies",
            "oidc");
        }
    }
}
