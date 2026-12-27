using SchoolProject1.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.Models
{
    public class Instructor:User
    {
        
        public string OfficeNumber { get; set; }
        public string Specialization { get; set; }

        public DateTime HireDate { get; set; }
        public Department Department { get; set; }
        public int DepartmentId { get; set; }
        public List<CourseSection> CourseSections { get; set; } = new List<CourseSection>();

    }
}
