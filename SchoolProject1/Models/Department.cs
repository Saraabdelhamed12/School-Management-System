using SchoolProject1.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.Models
{
    public class Department:BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        [Required]
        [StringLength(100)]
        public string Location { get; set; }

        public List<Student> Students { get; set; } = new();

        public List<Instructor> Instructors { get; set; } = new();

        public List<Course> Courses { get; set; } = new();




    }
}
