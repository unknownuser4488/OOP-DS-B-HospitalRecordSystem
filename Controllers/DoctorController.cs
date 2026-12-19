using Microsoft.AspNetCore.Mvc;
using HospitalRecordSystem.Models;
using HospitalRecordSystem.Repositories;

namespace HospitalRecordSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IDoctorRepository _repo;
        public DoctorController(IDoctorRepository repo) { _repo = repo; }

        private bool LoggedIn() => HttpContext.Session.GetInt32("UserId") != null;

        public IActionResult Index()
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            return View(_repo.GetAll());
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            ViewBag.Users = _repo.GetUsers();
            return View("Form", new DoctorInfo());
        }

        [HttpPost]
        public IActionResult Create(string fullName, string email, string phone, string specialization,
            string qualification, string availableDays, decimal consultationFee, int userId)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var d = new DoctorInfo();
            try
            {
                d.FullName = fullName; d.Email = email; d.Phone = phone;
                d.Specialization = specialization; d.Qualification = qualification;
                d.AvailableDays = availableDays; d.ConsultationFee = consultationFee; d.UserID = userId;
                _repo.Add(d);
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Users = _repo.GetUsers();
                return View("Form", d);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var d = _repo.GetById(id);
            if (d == null) return NotFound();
            ViewBag.Users = _repo.GetUsers();
            return View("Form", d);
        }

        [HttpPost]
        public IActionResult Edit(int id, string fullName, string email, string phone, string specialization,
            string qualification, string availableDays, decimal consultationFee, int userId)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var d = _repo.GetById(id);
            if (d == null) return NotFound();
            try
            {
                d.FullName = fullName; d.Email = email; d.Phone = phone;
                d.Specialization = specialization; d.Qualification = qualification;
                d.AvailableDays = availableDays; d.ConsultationFee = consultationFee; d.UserID = userId;
                _repo.Update(d);
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Users = _repo.GetUsers();
                return View("Form", d);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            try { _repo.Delete(id); }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                TempData["Error"] = "Cannot delete: this doctor has appointments.";
            }
            return RedirectToAction("Index");
        }
    }
}