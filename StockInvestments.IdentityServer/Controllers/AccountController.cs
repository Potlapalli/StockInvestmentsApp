using Duende.IdentityServer;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace StockInvestments.IdentityServer.Controllers
{
    public class AccountController : Controller
    {
        private readonly IIdentityServerInteractionService _interaction;
        public AccountController(IIdentityServerInteractionService interaction)
        {
            _interaction = interaction;
        }

        [HttpGet]
        public async Task<IActionResult> Logout(string logoutId)
        {
            // Clear ASP.NET Identity cookie
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);

            // Clear IdentityServer cookie
            await HttpContext.SignOutAsync(IdentityServerConstants.DefaultCookieAuthenticationScheme);

            var logoutcontext = await _interaction.GetLogoutContextAsync(logoutId);

            if(logoutcontext?.PostLogoutRedirectUri != null)
            {
                return Redirect(logoutcontext.PostLogoutRedirectUri);
            }

            return Redirect("~/");
        }
    }
}
