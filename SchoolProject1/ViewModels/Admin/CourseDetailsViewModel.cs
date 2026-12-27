using SchoolProject1.Models;

namespace SchoolProject1.ViewModels.Admin
{
    public class CourseDetailsViewModel
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Title { get; set; }

        public int Credits { get; set; }

        public string DepartmentName { get; set; }

        public int TotalSections { get; set; }

        public int TotalStudents { get; set; }

        public List<CourseSection> CourseSections { get; set; }
    }
}
