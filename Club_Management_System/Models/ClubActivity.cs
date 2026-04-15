using System.ComponentModel.DataAnnotations;

namespace Club_Management_System.Models
{
    public class ClubActivity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Type { get; set; }    
        public int Duration { get; set; } 
        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
