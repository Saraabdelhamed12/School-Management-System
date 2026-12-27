using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class EditDepartmentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(100)]
        public string Location { get; set; }
    }
}
