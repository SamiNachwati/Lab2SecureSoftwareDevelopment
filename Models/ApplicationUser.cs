using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Lab1SecureSoftwareDevelopment.Models
{
    /// <summary>
    /// Model class for Application User
    /// </summary>
    public class ApplicationUser:IdentityUser
    {
        [Required, Display(Name = "First Name")]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;

        [Required, Display(Name = "Last Name")]
        [StringLength(50)]
        public string LastName { get; set; } = null!;

        [Display(Name = "City")]
        [StringLength(100)]
        public string? City { get; set; }

    }
}
