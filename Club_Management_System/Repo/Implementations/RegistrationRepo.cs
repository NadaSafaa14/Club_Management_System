using Club_Management_System.Data;
using Club_Management_System.Models;
using Club_Management_System.Repo.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Club_Management_System.Repo.Implementations
{
    public class RegistrationRepo : IRegistrationRepo
    {
        protected readonly AppDbContext db;
        public RegistrationRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(Registration registration)
        {
            db.Registrations.Add(registration);
        }

        public void Delete(int id)
        {
            var registration = GetById(id);
            if (registration != null)
            {
                db.Registrations.Remove(registration);
            }
        }

        public List<Registration> GetAll()
        {
            var registrations = db.Registrations
                .Include(r => r.Member)
                .Include(r => r.Activity)
                .ToList();
            return registrations;
        }

        public List<ClubActivity> GetAllActivities()
        {
            var activities = db.ClubActivities.ToList();
            return activities;
        }

        public List<Member> GetAllMembers()
        {
            var members = db.Members.ToList();  
            return members;
        }

        public Registration GetById(int id)
        {
            var registration = db.Registrations.Find(id);
            return registration;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Registration registration)
        {
            db.Registrations.Update(registration);
        }
    }
}
