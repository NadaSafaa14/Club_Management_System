using Club_Management_System.Models;
using Club_Management_System.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Club_Management_System.Controllers
{
    public class MemberController : Controller
    {
        protected readonly IMemberRepo memberRepo;
        public MemberController(IMemberRepo memberRepo)
        {
            this.memberRepo = memberRepo;
        }
        public IActionResult Index()
        {
            var members = memberRepo.GetAll();
            return View(members);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Member member)
        {
            memberRepo.Add(member);
            memberRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var member = memberRepo.GetById(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }
        [HttpPost]
        public IActionResult Update(Member member)
        {
            memberRepo.Update(member);
            memberRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            memberRepo.Delete(id);
            memberRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
