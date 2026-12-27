using SchoolProject1.Models;

namespace SchoolProject1.ViewModels.Admin
{
    public class StudentDetailsViewModel
    {
        // Student Information
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Major { get; set; }

        public double GPA { get; set; }

        public string? Image { get; set; }

        public string DepartmentName { get; set; }


        // Statistics
        public int TotalCourses { get; set; }

        public int CompletedCourses { get; set; }

        public int CurrentCourses { get; set; }


        // Academic Record
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
