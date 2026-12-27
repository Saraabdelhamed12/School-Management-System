using SchoolProject1.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class CourseSectionViewModel
    {
        public int Id { get; set; }

        public string CourseName { get; set; }
        public string CourseCode { get; set; }

        public string InstructorName { get; set; }

        public string SemesterName { get; set; }
        public string AcademicYear { get; set; }

        public string? ClassroomName { get; set; }

        public string Day { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public int Capacity { get; set; }

        public int StudentCount { get; set; }
    }
}
