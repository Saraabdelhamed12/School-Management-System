using SchoolProject1.Models;

namespace SchoolProject1.ViewModels.Admin
{
    public class DepartmentDetailsViewModel
    {
        public int Id { get; set; }

        public string DepartmentName { get; set; }

        public string Location { get; set; }

        public int StudentsCount { get; set; }

        public int InstructorsCount { get; set; }

        public int CoursesCount { get; set; }

        public List<Student> Students { get; set; } = new();

        public List<Instructor> Instructors { get; set; } = new();

        public List<Course> Courses { get; set; } = new();
    }
}
