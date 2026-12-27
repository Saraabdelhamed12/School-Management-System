using SchoolProject1.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.Models
{
    public class Student:User
    {
        public string Major { get; set; }
        [Required]
        [Range(0,4)]
        public double GPA { get; set; }
        public Department Department { get; set; }
        public int DepartmentId { get; set; }
        public List<Enrollment> Enrollments { get; set; } =new List<Enrollment>();


    }
}
