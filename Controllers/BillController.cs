using Microsoft.AspNetCore.Mvc;
using HospitalRecordSystem.Models;
using HospitalRecordSystem.Repositories;

namespace HospitalRecordSystem.Controllers
{
    public class BillController : Controller
    {
        private readonly IBillRepository _repo;
        public BillController(IBillRepository repo) { _repo = repo; }

        private bool LoggedIn() => HttpContext.Session.GetInt32("UserId") != null;

        public IActionResult Index()
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            return View(_repo.GetAll());
        }

        [HttpGet]
        public IActionResult Create(int? appointmentId, string method = "Cash", decimal tax = 0)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            ViewBag.Appointments = _repo.GetAppointments();
            ViewBag.Selected = appointmentId;
            ViewBag.Method = method;
            ViewBag.Tax = tax;

            if (appointmentId.HasValue)
            {
                var (fee, meds, patientId) = _repo.GetCharges(appointmentId.Value);
                Billing bill = method == "Insurance" ? new InsuranceBilling() : new CashBilling();
                bill.ConsultationFee = fee;
                bill.MedicineCharges = meds;
                bill.TaxPercent = tax;
                ViewBag.Bill = bill;
                ViewBag.Lines = _repo.GetMedicineLines(appointmentId.Value);
            }
            return View();
        }

        [HttpPost]
        public IActionResult Create(int appointmentId, string method, decimal tax)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            var (fee, meds, patientId) = _repo.GetCharges(appointmentId);
            Billing bill = method == "Insurance" ? new InsuranceBilling() : new CashBilling();
            bill.ConsultationFee = fee;
            bill.MedicineCharges = meds;
            bill.TaxPercent = tax;
            _repo.Add(patientId, appointmentId, bill.CalculateFinalAmount(), bill.PaymentMethod, "Pending");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SetStatus(int id, string status)
        {
            if (!LoggedIn()) return RedirectToAction("Login", "Account");
            if (status == "Paid" || status == "Pending") _repo.SetStatus(id, status);
            return RedirectToAction("Index");
        }
    }
}