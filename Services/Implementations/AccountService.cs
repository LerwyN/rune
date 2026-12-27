using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using RUNE.Models;
using RUNE.Models.ViewModels.Account;

namespace RUNE.Services.Implementations;

public sealed class AccountService(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    IConfiguration configuration) : IAccountService
{
    public async Task<SignInResult> SignInAsync(LoginViewModel model)
    {
        var login = model.UserName.Trim();
        var handle = NormalizeHandle(login);
        var handleUsers = await users.Users
            .Where(user => user.NormalizedHandle == handle.ToUpperInvariant())
            .ToListAsync();

        foreach (var handleUser in handleUsers)
        {
            var passwordResult = await signIn.CheckPasswordSignInAsync(
                handleUser,
                model.Password,
                lockoutOnFailure: false);
            if (passwordResult.Succeeded)
            {
                await signIn.SignInAsync(handleUser, isPersistent: false);
                return SignInResult.Success;
            }
        }

        if (handleUsers.Count > 0)
            return SignInResult.Failed;

        var user = await users.FindByEmailAsync(login)
            ?? await users.FindByNameAsync(login);

        return user is null
            ? SignInResult.Failed
            : await signIn.PasswordSignInAsync(user, model.Password, isPersistent: false, lockoutOnFailure: false);
    }

    public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
    {
        var handle = NormalizeHandle(model.UserName);
        var email = model.Email.Trim();
        var configuredAdminEmail = configuration["RUNE_ADMIN_EMAIL"]?.Trim();
        var isConfiguredAdmin = !string.IsNullOrWhiteSpace(configuredAdminEmail)
            && string.Equals(email, configuredAdminEmail, StringComparison.OrdinalIgnoreCase);

        if (!isConfiguredAdmin && !Regex.IsMatch(handle, @"^[\p{L}\p{N}._-]{3,24}$"))
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "InvalidUserName",
                Description = "Kullanıcı adı 3-24 karakter olmalı; harf, sayı, nokta, alt çizgi ve tire içerebilir."
            });
        }

        var normalizedHandle = handle.ToUpperInvariant();
        if (!isConfiguredAdmin && await users.Users.AnyAsync(user =>
                user.IsHandleUnique && user.NormalizedHandle == normalizedHandle))
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "DuplicateUserName",
                Description = "Bu kullanıcı adı zaten kullanılıyor. Başka bir kullanıcı adı seç."
            });
        }

        var user = new ApplicationUser
        {
            UserName = $"rune_{Guid.NewGuid():N}",
            Handle = handle,
            NormalizedHandle = normalizedHandle,
            IsHandleUnique = !isConfiguredAdmin,
            DisplayName = model.DisplayName.Trim(),
            Email = email
        };
        var result = await users.CreateAsync(user, model.Password);
        if (!result.Succeeded)
            return result;

        await users.AddToRoleAsync(user, "User");
        await signIn.SignInAsync(user, isPersistent: false);
        return result;
    }

    public Task SignOutAsync() => signIn.SignOutAsync();

    private static string NormalizeHandle(string value)
    {
        var handle = value.Trim();
        return handle.StartsWith('@') ? handle[1..].Trim() : handle;
    }
}
