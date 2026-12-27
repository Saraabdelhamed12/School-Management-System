namespace SchoolProject1.Models
{
    public class Semester : BaseEntity
    {
        public string Name { get; set; }

        public int AcademicYear { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public List<CourseSection> CourseSections { get; set; } = new List<CourseSection>();
    }
}
