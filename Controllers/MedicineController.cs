using Microsoft.AspNetCore.Mvc;
using HospitalRecordSystem.Models;
using HospitalRecordSystem.Repositories;

namespace HospitalRecordSystem.Controllers
{
    public class MedicineController : Controller
    {
        private readonly IMedicineRepository _repo;
        public MedicineController(IMedicineRepository repo) { _repo = repo; }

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
            return View("Form", new Medicine());
        }

        [HttpPost]
        public IActionResult Create(string medicineName, decimal unitPrice, int stockQuantity)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var m = new Medicine();
            try
            {
                m.MedicineName = medicineName;
                m.UnitPrice = unitPrice;
                m.StockQuantity = stockQuantity;
                _repo.Add(m);
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Form", m);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var m = _repo.GetById(id);
            if (m == null) return NotFound();
            return View("Form", m);
        }

        [HttpPost]
        public IActionResult Edit(int id, string medicineName, decimal unitPrice, int stockQuantity)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var m = _repo.GetById(id);
            if (m == null) return NotFound();
            try
            {
                m.MedicineName = medicineName;
                m.UnitPrice = unitPrice;
                m.StockQuantity = stockQuantity;
                _repo.Update(m);
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                ViewBag.Error = ex.Message;
                return View("Form", m);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            try { _repo.Delete(id); }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                TempData["Error"] = "Cannot delete: this medicine is used in a prescription.";
            }
            return RedirectToAction("Index");
        }
    }
}