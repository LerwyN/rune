using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using RUNE.Models;

namespace RUNE.Services.Identity;

public sealed class ApplicationUserClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityOptions> optionsAccessor)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userManager, roleManager, optionsAccessor)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        var displayName = user.DisplayName?.Trim();
        var handle = (user.Handle ?? user.UserName)?.Trim().TrimStart('@');

        if (!string.IsNullOrWhiteSpace(displayName))
            identity.AddClaim(new Claim("rune:display_name", displayName));
        if (!string.IsNullOrWhiteSpace(handle))
            identity.AddClaim(new Claim("rune:handle", handle));

        return identity;
    }
}
