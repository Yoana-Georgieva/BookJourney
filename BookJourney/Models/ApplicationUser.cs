using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BookJourney.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string? FirstName { get; set; } 
        public string? LastName { get; set; }
        public string? ProfileImagePath { get; set; }

        public const string DefaultProfileImagePath = "/images/register/default_profile_picture.png";
    }
}
