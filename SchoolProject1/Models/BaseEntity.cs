using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.Models
{
    public abstract class BaseEntity
    {
        [Required]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }= false;
        public DateTime? DeletedAt { get; set; }

    }
}
