using Club_Management_System.Models;

namespace Club_Management_System.ViewModels
{
    public class RegistrationVM
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int ActivityId { get; set; }
        public DateOnly RegistrationDate { get; set; }
        public List<Member> members { get; set; } = new List<Member>();
        public List<ClubActivity> activities { get; set; } = new List<ClubActivity>();
    }
}
