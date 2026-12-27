using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }

        public string DepartmentName { get; set; }

        public string Location { get; set; }

        public int StudentsCount { get; set; }

        public int InstructorsCount { get; set; }

        public int CoursesCount { get; set; }
    }
}
