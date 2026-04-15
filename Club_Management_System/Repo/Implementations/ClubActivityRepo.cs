using Club_Management_System.Data;
using Club_Management_System.Models;
using Club_Management_System.Repo.Interfaces;

namespace Club_Management_System.Repo.Implementations
{
    public class ClubActivityRepo : IClubActivityRepo
    {
        protected readonly AppDbContext db;
        public ClubActivityRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(ClubActivity activity)
        {
            db.ClubActivities.Add(activity);
        }

        public void Delete(int id)
        {
            var activity = GetById(id);
            if (activity != null)
            {
                db.ClubActivities.Remove(activity);
            }
        }

        public List<ClubActivity> GetAll(string? name)
        {
            var activities = db.ClubActivities.AsQueryable();
            if (!string.IsNullOrEmpty(name))
            {
                activities = activities.Where(a => a.Name.Contains(name));
            }
            return activities.ToList();
        }

        public ClubActivity GetById(int id)
        {
            var activity = db.ClubActivities.Find(id);
            return activity;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(ClubActivity activity)
        {
            db.ClubActivities.Update(activity);
        }
    }
}
