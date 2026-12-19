using Microsoft.AspNetCore.Mvc;
using HospitalRecordSystem.Models;
using HospitalRecordSystem.Repositories;

namespace HospitalRecordSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IAppointmentRepository _repo;
        public AppointmentController(IAppointmentRepository repo) { _repo = repo; }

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
            ViewBag.Patients = _repo.GetPatients();
            ViewBag.Doctors = _repo.GetDoctors();
            return View();
        }

        [HttpPost]
        public IActionResult Create(int patientId, int doctorId, DateTime appointmentDate, string reason)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            _repo.Add(new Appointment
            {
                PatientID = patientId,
                DoctorID = doctorId,
                AppointmentDate = appointmentDate,
                Reason = reason ?? "",
                Status = "Scheduled"
            });
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SetStatus(int id, string status)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            if (status == "Scheduled" || status == "Completed" || status == "Canceled")
                _repo.UpdateStatus(id, status);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            try { _repo.Delete(id); }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                TempData["Error"] = "Cannot delete: this appointment has a bill or prescription.";
            }
            return RedirectToAction("Index");
        }
    }
}