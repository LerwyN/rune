using Microsoft.AspNetCore.Identity;
using RUNE.Models;
using RUNE.Models.ViewModels.Account;

namespace RUNE.Services.Implementations;

public sealed class AccountService(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn) : IAccountService
{
    public async Task<SignInResult> SignInAsync(LoginViewModel model)
    {
        var login = model.UserName.Trim();
        var user = await users.FindByNameAsync(login)
            ?? await users.FindByEmailAsync(login);

        return user is null
            ? SignInResult.Failed
            : await signIn.PasswordSignInAsync(user, model.Password, isPersistent: false, lockoutOnFailure: false);
    }

    public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
    {
        var user = new ApplicationUser { UserName = model.UserName, Email = model.Email };
        var result = await users.CreateAsync(user, model.Password);
        if (!result.Succeeded)
            return result;

        await users.AddToRoleAsync(user, "User");
        await signIn.SignInAsync(user, isPersistent: false);
        return result;
    }

    public Task SignOutAsync() => signIn.SignOutAsync();
}
