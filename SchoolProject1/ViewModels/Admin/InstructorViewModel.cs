namespace SchoolProject1.ViewModels.Admin
{
    public class InstructorViewModel
    {
        
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Image { get; set; }
        public string Specialization { get; set; }
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; }
        public string OfficeNumber { get; set; }
        public DateTime HireDate { get; set; }

    }
}
