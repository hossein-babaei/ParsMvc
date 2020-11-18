using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        [StringLength(128, MinimumLength = 2)]
        public string Firstname { get; set; }
        [PersonalData]
        [StringLength(128, MinimumLength = 2)]
        public string Lastname { get; set; }
        [PersonalData]
        [StringLength(128, MinimumLength = 2)]
        public string Avatar { get; set; }
        [PersonalData]
        public bool? Gender { get; set; }

        public virtual ICollection<Blog> Blogs { get; set; }
    }
}