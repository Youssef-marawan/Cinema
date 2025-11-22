using Microsoft.AspNetCore.Identity;


namespace Cinema.Models
{
    public class ApplicationUser : IdentityUser
    {
        string Name { get; set; } = string.Empty;
        string? Address { get; set; }
    }
}
