using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class EditCourseSectionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course is required")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Instructor is required")]
        public int InstructorId { get; set; }

        [Required(ErrorMessage = "Semester is required")]
        public int SemesterId { get; set; }

        public int? ClassroomId { get; set; }

        [Required(ErrorMessage = "Day is required")]
        public string Day { get; set; }

        [Required(ErrorMessage = "Start time is required")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 500)]
        public int Capacity { get; set; }
    }
}
