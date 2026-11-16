using juan.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace juan.Areas.Admin.Controllers;

[Area("Admin")]
public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUserClaimsPrincipalFactory<IdentityUser> _principalFactory;

    public AccountController(
        SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager,
        IUserClaimsPrincipalFactory<IdentityUser> principalFactory)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _principalFactory = principalFactory;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        var user = await _userManager.FindByEmailAsync(email?.Trim() ?? string.Empty);
        if (user == null || !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            ViewBag.Error = "Admin emaili və ya şifrəsi yanlışdır.";
            return View();
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, password ?? string.Empty, lockoutOnFailure: true);
        if (result.IsLockedOut)
        {
            ViewBag.Error = "Admin hesabı müvəqqəti bloklanıb. Bir qədər sonra yenidən cəhd edin.";
            return View();
        }

        if (!result.Succeeded)
        {
            ViewBag.Error = "Admin emaili və ya şifrəsi yanlışdır.";
            return View();
        }

        var principal = await _principalFactory.CreateAsync(user);
        await HttpContext.SignInAsync(AdminAuthenticationDefaults.Scheme, principal,
            new AuthenticationProperties { IsPersistent = false, AllowRefresh = true });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    [Authorize(AuthenticationSchemes = AdminAuthenticationDefaults.Scheme, Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AdminAuthenticationDefaults.Scheme);
        return RedirectToAction("Login");
    }
}
