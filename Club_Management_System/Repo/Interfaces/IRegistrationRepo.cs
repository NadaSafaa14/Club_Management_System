using Club_Management_System.Models;

namespace Club_Management_System.Repo.Interfaces
{
    public interface IRegistrationRepo
    {
        public List<Registration> GetAll();
        public Registration GetById(int id);
        public void Add(Registration registration);
        public void Update(Registration registration);
        public void Delete(int id);
        public void Save();
        public List<Member> GetAllMembers();
        public List<ClubActivity> GetAllActivities();
    }
}
