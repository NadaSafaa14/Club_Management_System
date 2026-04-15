using Club_Management_System.Models;
using Club_Management_System.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Club_Management_System.Controllers
{
    public class ClubActivityController : Controller
    {
        protected readonly IClubActivityRepo clubActivityRepo;
        public ClubActivityController(IClubActivityRepo clubActivityRepo)
        {
            this.clubActivityRepo = clubActivityRepo;
        }
        public IActionResult Index(string? name)
        {
            var activities = clubActivityRepo.GetAll(name);
            return View(activities);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(ClubActivity activity)
        {
            clubActivityRepo.Add(activity);
            clubActivityRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var activity = clubActivityRepo.GetById(id);
            if (activity == null)
            {
                return NotFound();
            }
            return View(activity);
        }
        [HttpPost]
        public IActionResult Update(ClubActivity activity)
        {
            clubActivityRepo.Update(activity);
            clubActivityRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        { 
            clubActivityRepo.Delete(id);
            clubActivityRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
