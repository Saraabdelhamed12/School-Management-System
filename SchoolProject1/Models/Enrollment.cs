using SchoolProject1.Models;

namespace SchoolProject1.Models
{
    public class Enrollment:BaseEntity
    {
        
        public  Student Student { get; set; }
        public  int StudentId { get; set; }
        public CourseSection CourseSection { get; set; }
        public int CourseSectionId { get; set; }
        public  string? Grade { get; set; }
        public string Status { get; set; }

    }
}
