using SchoolProject1.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.Models
{
    public class Course:BaseEntity
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public List<CourseSection> CourseSections { get; set; } = new();
    }
}
