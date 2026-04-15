using Club_Management_System.Models;
using Club_Management_System.Repo.Interfaces;
using Club_Management_System.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;

namespace Club_Management_System.Controllers
{
    public class RegistrationController : Controller
    {
        protected readonly IRegistrationRepo registrationRepo;
        public RegistrationController(IRegistrationRepo registrationRepo)
        {
            this.registrationRepo = registrationRepo;
        }
        public IActionResult Index()
        {
            var registrations = registrationRepo.GetAll();
            return View(registrations);
        }
        public IActionResult Add()
        {
            var vm = new RegistrationVM
            {
                members = registrationRepo.GetAllMembers(),
                activities = registrationRepo.GetAllActivities()
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Add(RegistrationVM vm)
        {
            var registration = new Registration
            {
                MemberId = vm.MemberId,
                ActivityId = vm.ActivityId,
                Id = vm.Id,
                RegistrationDate = vm.RegistrationDate
            };
            registrationRepo.Add(registration);
            registrationRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var registration = registrationRepo.GetById(id);
            if (registration == null)
            {
                return NotFound();
            }
            var vm = new RegistrationVM
            {
                Id = registration.Id,
                MemberId = registration.MemberId,
                ActivityId = registration.ActivityId,
                RegistrationDate = registration.RegistrationDate,
                members = registrationRepo.GetAllMembers(),
                activities = registrationRepo.GetAllActivities()
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Update(RegistrationVM vm)
        {
            var registration = new Registration
            {
                MemberId = vm.MemberId,
                ActivityId = vm.ActivityId,
                Id = vm.Id,
                RegistrationDate = vm.RegistrationDate
            };
            registrationRepo.Update(registration);
            registrationRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            registrationRepo.Delete(id);
            registrationRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
