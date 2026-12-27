using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.ViewModels.Admin
{
    public class EditClassroomViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Classroom name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Building is required")]
        [StringLength(100)]
        public string Building { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(200)]
        public string Location { get; set; }
    }
}
