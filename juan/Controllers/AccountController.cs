using juan.Data;
using juan.Data;
using juan.Services;
using juan.ViewModels;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Encodings.Web;

namespace juan.Controllers;

public class AccountController : Controller
{
    private const string MemberRole = "Member";
    private const string GenericEmailResponse = "Əgər bu email ünvanı üçün sorğu uyğundursa, müvafiq təlimat göndəriləcək. Məktub gəlməzsə, bir qədər sonra yenidən cəhd edin.";
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IAccountEmailQueue _emailQueue;
    private readonly IEmailRequestRateLimiter _rateLimiter;
    private readonly AppDbContext _context;
    private readonly AccountLinkBuilder _linkBuilder;
    private readonly ICartService _cartService;

    public AccountController(
        SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager,
        IAccountEmailQueue emailQueue,
        IEmailRequestRateLimiter rateLimiter,
        AppDbContext context,
        AccountLinkBuilder linkBuilder,
        ICartService cartService)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _emailQueue = emailQueue;
        _rateLimiter = rateLimiter;
        _context = context;
        _linkBuilder = linkBuilder;
        _cartService = cartService;
    }

    [HttpGet("/login-register.html")]
    public IActionResult LegacyLogin() => RedirectToAction(nameof(Login));

    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user == null || !await _userManager.IsInRoleAsync(user, MemberRole))
        {
            ModelState.AddModelError(string.Empty, "Email və ya şifrə yanlışdır.");
            return View(model);
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);
        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Hesab müvəqqəti olaraq bloklanıb. Bir qədər sonra yenidən cəhd edin.");
            return View(model);
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Email və ya şifrə yanlışdır.");
            return View(model);
        }

        if (!await _userManager.IsEmailConfirmedAsync(user))
        {
            ModelState.AddModelError(string.Empty, "Daxil olmaq üçün email ünvanınızı təsdiqləyin. Təsdiq linkini yenidən istəyə bilərsiniz.");
            return View(model);
        }

        await _cartService.ClearGuestAsync(HttpContext.RequestAborted);
        await _signInManager.SignInAsync(user, model.RememberMe);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();
        var user = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = false
        };

        IdentityResult createResult;
        await using (var transaction = await _context.Database.BeginTransactionAsync())
        {
            createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AddIdentityErrors(createResult);
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, MemberRole);
            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AddIdentityErrors(roleResult);
                return View(model);
            }

            await transaction.CommitAsync();
        }

        var queued = await QueueConfirmationEmailAsync(user);
        TempData[queued ? "SuccessMessage" : "ErrorMessage"] = queued
            ? "Hesabınız yaradıldı. Email təsdiqi tamamlanmadan daxil ola bilməzsiniz. Təsdiq məktubu gəlməzsə, giriş səhifəsindən linki yenidən istəyin."
            : "Hesabınız yaradıldı, lakin təsdiq məktubunu göndərmək mümkün olmadı. Giriş səhifəsindən təsdiq linkini yenidən istəyin.";

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string? userId, string? token)
    {
        if (string.IsNullOrWhiteSpace(userId) || !TryDecodeToken(token, out var decodedToken))
        {
            TempData["ErrorMessage"] = "Təsdiq linki etibarsızdır və ya vaxtı bitib. Yeni link istəyin.";
            return RedirectToAction(nameof(Login));
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || !await _userManager.IsInRoleAsync(user, MemberRole))
        {
            TempData["ErrorMessage"] = "Təsdiq linki etibarsızdır və ya vaxtı bitib. Yeni link istəyin.";
            return RedirectToAction(nameof(Login));
        }

        if (await _userManager.IsEmailConfirmedAsync(user))
        {
            TempData["SuccessMessage"] = "Email ünvanı artıq təsdiqlənib. İndi daxil ola bilərsiniz.";
            return RedirectToAction(nameof(Login));
        }

        var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
            ? "Email ünvanınız təsdiqləndi. İndi daxil ola bilərsiniz."
            : "Təsdiq linki etibarsızdır və ya vaxtı bitib. Yeni link istəyin.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult ResendConfirmation() => View(new ResendConfirmationViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendConfirmation(ResendConfirmationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (TryAcquireEmailRequest(model.Email))
        {
            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user != null &&
                await _userManager.IsInRoleAsync(user, MemberRole) &&
                !await _userManager.IsEmailConfirmedAsync(user))
            {
                await QueueConfirmationEmailAsync(user);
            }
        }

        TempData["AccountNotice"] = GenericEmailResponse;
        return RedirectToAction(nameof(ForgotPassword));
    }

    [HttpGet]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (TryAcquireEmailRequest(model.Email))
        {
            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user != null &&
                await _userManager.IsInRoleAsync(user, MemberRole) &&
                await _userManager.IsEmailConfirmedAsync(user))
            {
                await QueuePasswordResetEmailAsync(user);
            }
        }

        TempData["AccountNotice"] = GenericEmailResponse;
        return RedirectToAction(nameof(ForgotPassword));
    }

    [HttpGet]
    public IActionResult ResetPassword(string? token, string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || !TryDecodeToken(token, out _))
        {
            TempData["ErrorMessage"] = "Sıfırlama linki etibarsızdır və ya vaxtı bitib. Yeni link istəyin.";
            return RedirectToAction(nameof(ForgotPassword));
        }

        return View(new ResetPasswordViewModel { Email = email, Token = token! });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid || !TryDecodeToken(model.Token, out var decodedToken))
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Sıfırlama linki etibarsızdır və ya vaxtı bitib. Yeni link istəyin.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user == null || !await _userManager.IsInRoleAsync(user, MemberRole))
        {
            ModelState.AddModelError(string.Empty, "Sıfırlama linki etibarsızdır və ya vaxtı bitib. Yeni link istəyin.");
            return View(model);
        }

        var result = await _userManager.ResetPasswordAsync(user, decodedToken, model.NewPassword);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Şifrəniz dəyişdirildi. Yeni şifrənizlə daxil ola bilərsiniz.";
            return RedirectToAction(nameof(Login));
        }

        if (result.Errors.Any(error => error.Code == "InvalidToken"))
        {
            ModelState.AddModelError(string.Empty, "Sıfırlama linki etibarsızdır və ya vaxtı bitib. Yeni link istəyin.");
        }
        else
        {
            AddIdentityErrors(result);
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _cartService.ClearGuestAsync(HttpContext.RequestAborted);
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private bool TryAcquireEmailRequest(string email)
    {
        var normalizedEmail = _userManager.NormalizeEmail(email.Trim()) ?? email.Trim().ToUpperInvariant();
        return _rateLimiter.TryAcquire(HttpContext.Connection.RemoteIpAddress?.ToString(), normalizedEmail);
    }

    private async Task<bool> QueueConfirmationEmailAsync(IdentityUser user)
    {
        try
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var relativeUrl = Url.Action(nameof(ConfirmEmail), "Account", new { userId = user.Id, token = encodedToken });
            if (string.IsNullOrWhiteSpace(relativeUrl))
            {
                return false;
            }

            var link = _linkBuilder.Build(relativeUrl);
            var safeLink = HtmlEncoder.Default.Encode(link);
            var body = $"<h3>Juan mağazasına xoş gəlmisiniz</h3><p>Email ünvanınızı təsdiqləmək üçün bu keçidə daxil olun:</p><p><a href=\"{safeLink}\">Emaili təsdiqlə</a></p>";
            return _emailQueue.TryQueue(user.Email!, "Juan hesabının email təsdiqi", body);
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private async Task<bool> QueuePasswordResetEmailAsync(IdentityUser user)
    {
        try
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var relativeUrl = Url.Action(nameof(ResetPassword), "Account", new { email = user.Email, token = encodedToken });
            if (string.IsNullOrWhiteSpace(relativeUrl))
            {
                return false;
            }

            var link = _linkBuilder.Build(relativeUrl);
            var safeLink = HtmlEncoder.Default.Encode(link);
            var body = $"<h3>Juan hesabı üçün şifrə yeniləmə</h3><p>Yeni şifrə təyin etmək üçün bu keçidə daxil olun:</p><p><a href=\"{safeLink}\">Şifrəni yenilə</a></p>";
            return _emailQueue.TryQueue(user.Email!, "Juan hesabının şifrə yeniləməsi", body);
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private static bool TryDecodeToken(string? encodedToken, out string token)
    {
        token = string.Empty;
        if (string.IsNullOrWhiteSpace(encodedToken))
        {
            return false;
        }

        try
        {
            var bytes = WebEncoders.Base64UrlDecode(encodedToken);
            token = new UTF8Encoding(false, true).GetString(bytes);
            return token.Length > 0;
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            return false;
        }
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            var message = error.Code switch
            {
                "PasswordTooShort" => "Şifrə ən azı 6 simvol olmalıdır.",
                "PasswordRequiresDigit" => "Şifrədə ən azı bir rəqəm olmalıdır.",
                "PasswordRequiresUpper" => "Şifrədə ən azı bir böyük hərf olmalıdır.",
                "PasswordRequiresNonAlphanumeric" => "Şifrədə ən azı bir xüsusi simvol olmalıdır.",
                "DuplicateEmail" or "DuplicateUserName" => "Bu email ünvanı artıq qeydiyyatdan keçib.",
                "InvalidEmail" => "Düzgün email ünvanı daxil edin.",
                _ => error.Description
            };
            ModelState.AddModelError(string.Empty, message);
        }
    }
}
