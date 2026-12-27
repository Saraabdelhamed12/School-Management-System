using SchoolProject1.Models;

namespace SchoolProject1.ViewModels.Admin
{
    public class InstructorDetailsViewModel
    {
       
            public int Id { get; set; }

            public string Name { get; set; }

            public string Email { get; set; }

            public string? Image { get; set; }

            public string OfficeNumber { get; set; }

            public DateTime HireDate { get; set; }

            public string Specialization { get; set; }

           public string DepartmentName { get; set; }

            public int CoursesTeaching { get; set; }

            public int TotalSections { get; set; }

            public int TotalStudents { get; set; }

            public List<CourseSection> Sections { get; set; }

            public List<Enrollment> Enrollments { get; set; }
    }
    
}
