using Microsoft.AspNetCore.Mvc;
using SchoolProject1.Models;
using SchoolProject1.Validations;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class CreateStudViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        [NameValidation]
        public string Name { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "Email is required")]
        [Remote(action: "VerifyEmail", controller: "Admin", ErrorMessage = "This email is already in use.")]
        public string Email { get; set; }

        public IFormFile? Image { get; set; }
        [Required]
        public string Major { get; set; }

        [Required(ErrorMessage = "GPA is required")]
        [Range(0, 4)]
        public double GPA { get; set; }
        [Required]
        public int DepartmentId { get; set; }

        [Required]
        public string Password { get; set; }


    }
}
