using Microsoft.AspNetCore.Mvc;
using SchoolProject1.Models;
using SchoolProject1.Validations;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class CreateInstViewModel
    {

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        [NameValidation]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [Remote(
            action: "VerifyEmail",
            controller: "Admin"
        )]
        public string Email { get; set; }

        public IFormFile? Image { get; set; }

        [Required(ErrorMessage = "Specialization is required")]
        public string Specialization { get; set; }
        public string OfficeNumber { get; set; }


        [Required(ErrorMessage = "Hire date is required")]
        public DateTime HireDate { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public int DepartmentId { get; set; }

        [Required]
        public string Password { get; set; }
        
    }
}
