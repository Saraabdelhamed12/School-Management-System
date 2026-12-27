using SchoolProject1.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.Models
{
    public class CourseSection:BaseEntity
    {
        
        public Course Course { get; set; }
    
        public int CourseId { get; set; }
        public  Instructor Instructor { get; set; }
        public int InstructorId { get; set; }
        public  int SemesterId { get; set; }
        public Semester Semester { get; set; }
        public int? ClassroomId { get; set; }
        public Classroom? Classroom { get; set; }
        public string Day { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public int Capacity { get; set; }
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
