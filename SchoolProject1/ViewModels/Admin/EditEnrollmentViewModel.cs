using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class EditEnrollmentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student is required")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Course Section is required")]
        public int CourseSectionId { get; set; }


        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }

        public string? Grade { get; set; }
    }
}
