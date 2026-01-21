using Microsoft.AspNetCore.Identity;

namespace LastSimulation.Models
{
    public class AppUser : IdentityUser
    {
        public string Fullname { get; set; }
    }
}
