using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Lab1SecureSoftwareDevelopment.Models
{
    /// <summary>
    /// Class for Company model
    /// </summary>
    public class Company
    {
        public int Id { get; set; }

        [Required, Display(Name = "Company Name")]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [Required, Display(Name = "Years in Business")]
        [Range(0, 1000, ErrorMessage = "Years must be between 0 and 1000.")]
        public int YearsInBusiness { get; set; }

        [Required, Url]
        [Display(Name = "Website")]
        [StringLength(200)]
        public string Website { get; set; } = null!;

        [Display(Name = "Province")]
        [StringLength(50)]
        public string? Province { get; set; }

    }
}
