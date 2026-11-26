using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopsSite.Models;
using WorkshopsSite.Security;

namespace WorkshopsSite.Controllers;

public class AccountController(LocalEditor editor) : Controller
{
    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl) => View(new LoginInput { ReturnUrl = returnUrl });

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInput input)
    {
        if (!ModelState.IsValid) return View(input);
        if (!editor.Accepts(input.UserName, input.Password))
        {
            ModelState.AddModelError("", "The user name or password is incorrect.");
            return View(input);
        }

        // The cookie handler protects the identity ticket and sends it to the browser.
        var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, LocalEditor.Name)], scheme);
        await HttpContext.SignInAsync(scheme, new ClaimsPrincipal(identity));
        if (Url.IsLocalUrl(input.ReturnUrl)) return LocalRedirect(input.ReturnUrl!);
        return RedirectToAction("Index", "Workshops");
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Workshops");
    }
}
