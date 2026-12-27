namespace SchoolProject1.ViewModels.Admin
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalCourses { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalCourseSections { get; set; }
        public int TotalEnrollments { get; set; }
        public int TotalClassrooms { get; set; }
        public int TotalSemesters { get; set; }
        public List<DepartmentStatisticsViewModel> DepartmentStatistics { get; set; } = new();
        public List<RecentEnrollmentViewModel> RecentEnrollments { get; set; } = new();
        public List<EnrollmentStatusViewModel> EnrollmentStatistics { get; set; } = new();

    }


   
}