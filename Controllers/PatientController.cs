using Microsoft.AspNetCore.Mvc;
using HospitalRecordSystem.Models;
using HospitalRecordSystem.Repositories;

namespace HospitalRecordSystem.Controllers
{
    public class PatientController : Controller
    {
        private readonly IPatientRepository _repo;
        public PatientController(IPatientRepository repo) { _repo = repo; }

        private bool LoggedIn() => HttpContext.Session.GetInt32("UserId") != null;

        public IActionResult Index(string? search)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            ViewBag.Search = search;
            return View(_repo.GetAll(search));
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            return View("Form", new Patient());
        }

        [HttpPost]
        public IActionResult Create(string fullName, int age, string phone, string gender, string bloodGroup, string email, string address)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var p = new Patient();
            try
            {
                p.FullName = fullName; p.Age = age; p.Phone = phone;
                p.Gender = gender; p.BloodGroup = bloodGroup; p.Email = email; p.Address = address;
                _repo.Add(p);
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Form", p);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var p = _repo.GetById(id);
            if (p == null) return NotFound();
            return View("Form", p);
        }

        [HttpPost]
        public IActionResult Edit(int id, string fullName, int age, string phone, string gender, string bloodGroup, string email, string address)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var p = _repo.GetById(id);
            if (p == null) return NotFound();
            try
            {
                p.FullName = fullName; p.Age = age; p.Phone = phone;
                p.Gender = gender; p.BloodGroup = bloodGroup; p.Email = email; p.Address = address;
                _repo.Update(p);
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Form", p);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            try { _repo.Delete(id); }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                TempData["Error"] = "Cannot delete: this patient has appointments or bills.";
            }
            return RedirectToAction("Index");
        }
    }
}