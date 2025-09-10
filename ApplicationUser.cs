using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MahekParfumeAPI
{
    public class ApplicationUser : IdentityUser  
    {
        [Required]
        public string? FirstName { get; set; }

        [Required]
        public string? LastName { get; set; }

        public string? Organization { get; set; }
        public bool IsActive { get; set; } = false;

        public string? ProviderKey { get; set; } 
        public string? ProviderName { get; set; } 
        public string? PasswordRefreshToken { get; set; }
        public DateTime? TokenExpiration { get; set; }
    }
}
