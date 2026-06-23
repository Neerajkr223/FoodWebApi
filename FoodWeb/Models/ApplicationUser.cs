using Microsoft.AspNetCore.Identity;

namespace FoodWeb.Models
{
    public class ApplicationUser :IdentityUser
    {
        public string Name { get; set; } = string.Empty;

    }
}
