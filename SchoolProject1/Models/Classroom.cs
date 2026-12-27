namespace SchoolProject1.Models
{
    public class Classroom : BaseEntity
    {
        public string Name { get; set; }

        public string Building { get; set; }

        public int Capacity { get; set; }

        public string Location { get; set; }

        public List<CourseSection> CourseSections { get; set; } = new List<CourseSection>();

    }
}
