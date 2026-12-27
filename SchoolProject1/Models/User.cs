using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.Models
{
    public abstract class User : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public  string Name { get; set; }
        [EmailAddress]
        [Required]
        public  string Email { get; set; }
        public string? Image { get; set; } = null;
        public string PasswordHash { get; set; }
        public string Role { get; set; }
    }
    
}
