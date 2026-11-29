using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RUNE.Models.ViewModels.Account;
using RUNE.Services;

namespace RUNE.Controllers;

public class AccountController(IAccountService account) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl) => View(new LoginViewModel
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null
    });

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await account.SignInAsync(model);
        if (result.Succeeded)
        {
            TempData["SuccessTitle"] = "Başarılı";
            TempData["SuccessMessage"] = "Giriş yapıldı.";
            return Url.IsLocalUrl(model.ReturnUrl)
                ? LocalRedirect(model.ReturnUrl!)
                : RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await account.SignOutAsync();
        TempData["SuccessTitle"] = "Başarılı";
        TempData["SuccessMessage"] = "Çıkış yapıldı.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await account.RegisterAsync(model);
        if (result.Succeeded)
        {
            TempData["SuccessTitle"] = "Başarılı";
            TempData["SuccessMessage"] = "Hesabın oluşturuldu.";
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}


