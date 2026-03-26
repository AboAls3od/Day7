using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Entities
{
    /// <summary>
    /// Librarain is the ASP.NET Core Identity user (authenticated login user).
    /// </summary>
    public class Librarain : IdentityUser
    {
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// 1–1 provider profile linked to this identity user.
        /// </summary>
        public virtual Member? Member { get; set; }
    }
}

