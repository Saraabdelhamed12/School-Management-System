using SchoolProject1.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class StudentViewModel
    {
        
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Image { get; set; }
        public string Major { get; set; }
        public string DepartmentName { get; set; }
        public double GPA { get; set; }

    }
}
