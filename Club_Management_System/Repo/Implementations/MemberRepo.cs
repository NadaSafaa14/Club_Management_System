using Club_Management_System.Data;
using Club_Management_System.Models;
using Club_Management_System.Repo.Interfaces;

namespace Club_Management_System.Repo.Implementations
{
    public class MemberRepo : IMemberRepo
    {
        protected readonly AppDbContext db;
        public MemberRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(Member member)
        {
            db.Members.Add(member);
        }

        public void Delete(int id)
        {
            var member = GetById(id);   
            if (member != null)
            {
                db.Members.Remove(member);
            }
        }

        public List<Member> GetAll()
        {
            var members = db.Members.ToList();
            return members;
        }

        public Member GetById(int id)
        {
            var member = db.Members.Find(id);
            return member;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Member member)
        {
            db.Members.Update(member);
        }
    }
}
