using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [MaxLength(100)]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Member Type")]
        public string MemberType { get; set; } // "Provider" or "Client"

        // Provider specific
        [Display(Name = "Company Name")]
        public string? CompanyName { get; set; }
        
        [Display(Name = "Service Type")]
        public string? ServiceType { get; set; }

        // Client specific
        [Display(Name = "Membership Level")]
        public string? MembershipLevel { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; }
    }
}
