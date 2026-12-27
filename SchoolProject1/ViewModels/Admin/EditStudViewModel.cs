using Microsoft.AspNetCore.Mvc;
using SchoolProject1.Validations;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class EditStudViewModel
    {

        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        [NameValidation]
        public string Name { get; set; }
        [EmailAddress]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        public string Major { get; set; }
        [Required(ErrorMessage = "GPA is required")]
        [Range(0, 4)]
        public double GPA { get; set; }
        public int DepartmentId { get; set; }
    }
}
