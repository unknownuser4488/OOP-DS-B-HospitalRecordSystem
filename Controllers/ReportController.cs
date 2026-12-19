using Microsoft.AspNetCore.Mvc;
using HospitalRecordSystem.Repositories;

namespace HospitalRecordSystem.Controllers
{
    public class ReportController : Controller
    {
        private readonly IReportRepository _repo;
        public ReportController(IReportRepository repo) { _repo = repo; }

        public IActionResult Index(DateTime? day)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");
            var d = day ?? DateTime.Today;
            ViewBag.Day = d;
            return View(_repo.Build(d));
        }
    }
}