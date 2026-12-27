using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class CreateCourseViewModel
    {
        [Required(ErrorMessage = "Course code is required")]
        [StringLength(20)]
        public string Code { get; set; }

        [Required(ErrorMessage = "Course title is required")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Credits are required")]
        [Range(1, 6, ErrorMessage = "Credits must be between 1 and 6")]
        public int Credits { get; set; }

        [Required(ErrorMessage = "Please select a department")]
        public int DepartmentId { get; set; }
    }
}
