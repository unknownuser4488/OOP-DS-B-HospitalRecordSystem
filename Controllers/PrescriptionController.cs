using Microsoft.AspNetCore.Mvc;
using HospitalRecordSystem.Models;
using HospitalRecordSystem.Repositories;

namespace HospitalRecordSystem.Controllers
{
    public class PrescriptionController : Controller
    {
        private readonly IPrescriptionRepository _repo;
        public PrescriptionController(IPrescriptionRepository repo) { _repo = repo; }

        private bool LoggedIn() => HttpContext.Session.GetInt32("UserId") != null;

        public IActionResult Index(int? appointmentId)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            ViewBag.Appointments = _repo.GetAppointments();
            ViewBag.Medicines = _repo.GetMedicines();
            ViewBag.SelectedAppointment = appointmentId;
            var list = appointmentId.HasValue
                ? _repo.GetByAppointment(appointmentId.Value)
                : new List<Prescription>();
            return View(list);
        }

        [HttpPost]
        public IActionResult Add(int appointmentId, int medicineId, string dosage)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");

            // dosage is free text (for example: 1-0-1, 3 times a day, after meals)
            dosage = (dosage ?? "").Trim();
            if (dosage.Length == 0)
            {
                TempData["Error"] = "Please write the dosage.";
                return RedirectToAction("Index", new { appointmentId });
            }
            if (dosage.Length > 100)
            {
                TempData["Error"] = "Dosage is too long (maximum 100 characters).";
                return RedirectToAction("Index", new { appointmentId });
            }

            // saves the prescription and reduces the medicine stock by 1 unit (one transaction)
            var err = _repo.AddAndDeductStock(new Prescription
            {
                AppointmentID = appointmentId,
                MedicineID = medicineId,
                Dosage = dosage
            });
            if (err != null) TempData["Error"] = err;
            else TempData["Success"] = "Medicine added and stock reduced by 1.";
            return RedirectToAction("Index", new { appointmentId });
        }
    }
}