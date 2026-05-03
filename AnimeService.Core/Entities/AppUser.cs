using Microsoft.AspNetCore.Identity;

namespace AnimeService.Core.Entities;

public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
