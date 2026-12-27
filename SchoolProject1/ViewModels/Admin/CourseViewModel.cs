using SchoolProject1.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class CourseViewModel
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Title { get; set; }

        public int Credits { get; set; }

        public string DepartmentName { get; set; }
    }
}
