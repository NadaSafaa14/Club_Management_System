using System.ComponentModel.DataAnnotations;

namespace Club_Management_System.Models
{
    public class Member
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [MinLength(11)]
        [MaxLength(11)]
        public string PhoneNumber { get; set; }
        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
