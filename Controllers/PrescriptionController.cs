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
        public IActionResult Add(int appointmentId, int medicineId, string dosage, int quantity)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            if (quantity < 1) quantity = 1;
            var err = _repo.AddAndDeductStock(new Prescription
            {
                AppointmentID = appointmentId,
                MedicineID = medicineId,
                Dosage = dosage ?? "",
                Quantity = quantity
            });
            if (err != null) TempData["Error"] = err;
            else TempData["Success"] = "Medicine added and stock updated.";
            return RedirectToAction("Index", new { appointmentId });
        }
    }
}