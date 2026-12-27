using SchoolProject1.Models;

namespace SchoolProject1.ViewModels.Admin
{
    public class EnrollmentViewModel
    {
        public int Id { get; set; }

        public string StudentName { get; set; }

        public string CourseName { get; set; }

        public string CourseCode { get; set; }

        public string InstructorName { get; set; }

        public string SemesterName { get; set; }


        public string Status { get; set; }

        public string? Grade { get; set; }
    }
}
