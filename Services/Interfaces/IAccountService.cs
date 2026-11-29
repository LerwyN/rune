using Microsoft.AspNetCore.Identity;
using RUNE.Models.ViewModels.Account;

namespace RUNE.Services;

public interface IAccountService
{
    Task<SignInResult> SignInAsync(LoginViewModel model);
    Task<IdentityResult> RegisterAsync(RegisterViewModel model);
    Task SignOutAsync();
}
