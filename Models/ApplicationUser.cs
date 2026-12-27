using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RUNE.Models;

public class ApplicationUser : IdentityUser
{
    [MaxLength(40)]
    public string? DisplayName { get; set; }

    [MaxLength(100)]
    public string? Handle { get; set; }

    [MaxLength(100)]
    public string? NormalizedHandle { get; set; }

    public bool IsHandleUnique { get; set; } = true;
}


