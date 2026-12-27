namespace SchoolProject1.ViewModels.Admin
{
    public class SemesterViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int AcademicYear { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int TotalSections { get; set; }
        public string DisplayName => $"{Name} | {AcademicYear}";

    }
}
