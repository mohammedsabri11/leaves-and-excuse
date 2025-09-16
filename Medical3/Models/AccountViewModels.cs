using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Medical3.Models
{
  

  


    public class LoginViewModel
    {
        [Required]
        [Display(Name = "SuperUser Name")]
        
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }

    public class SuperUser
    {
        [Required]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "SuperUser Name")]
        public string UserName { get; set; }

         [Display(Name = "Is Activated")]
        public bool IsActivated { get; set; }
        [Required]
        [Display(Name = "SuperUser Type")]
        public string UserType { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    public class UserTable
    {
        [ForeignKey("SuperUser")]
        public string Id { get; set; }
        
        [Required]
        [Display(Name = "College")]
        public string College { get; set; }

        [Required]
        [Display(Name = "Department")]
        public string Department { get; set; }

        [Required]
        [Display(Name = "Major")]
        public string Major { get; set; }

        [Display(Name = "Level")]
        public bool Level { get; set; }
        [Required]
        [Display(Name = "Gender")]
        public string Gender { get; set; }

       
        public virtual ApplicationUser User { get; set; }
    } 

    
}
