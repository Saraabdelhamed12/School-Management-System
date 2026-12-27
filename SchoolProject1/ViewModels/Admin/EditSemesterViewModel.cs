using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class EditSemesterViewModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Semester name is required")]
        [StringLength(50)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Academic year is required")]
        [Range(2000, 2100)]
        public int AcademicYear { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
    }
}
