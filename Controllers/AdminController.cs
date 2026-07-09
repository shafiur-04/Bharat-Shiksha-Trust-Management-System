using System;
using System.Text;
using System.Web.Mvc;
using BharatShikshaTrustManagementSystem.Data;
using BharatShikshaTrustManagementSystem.Filters;
using BharatShikshaTrustManagementSystem.Models;

namespace BharatShikshaTrustManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly TrustRepository _repository = new TrustRepository();

        public ActionResult Login()
        {
            if (Session["AdminId"] != null)
            {
                return RedirectToAction("Dashboard");
            }

            return View(new AdminLoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(AdminLoginViewModel model)
        {
            // Demo authentication uses a SHA-256 hash stored in MySQL.
            // Production systems should add password salting and stronger identity management.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            AdminUser admin;
            try
            {
                admin = _repository.ValidateAdmin(model.Username, model.Password);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Database is not ready. Please start MySQL and import Database/bharat_shiksha_trust_db.sql. Details: " + ex.Message);
                return View(model);
            }
            if (admin == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid admin username or password.");
                return View(model);
            }

            Session["AdminId"] = admin.AdminId;
            Session["AdminName"] = admin.FullName;
            return RedirectToAction("Dashboard");
        }

        [AdminAuthorize]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        [AdminAuthorize]
        public ActionResult Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                Stats = _repository.GetDashboardStats(),
                MonthlyDonations = _repository.GetMonthlyDonations(),
                RecentApplications = _repository.GetStudentApplications(limit: 6),
                RecentDonations = _repository.GetRecentDonors(6)
            };

            return View(model);
        }

        [AdminAuthorize]
        public ActionResult Scholarships()
        {
            return View(_repository.GetScholarships(includeInactive: true));
        }

        [AdminAuthorize]
        public ActionResult CreateScholarship()
        {
            return View("ScholarshipForm", new Scholarship
            {
                LastDate = DateTime.Today.AddMonths(1),
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult CreateScholarship(Scholarship scholarship)
        {
            if (!ModelState.IsValid)
            {
                return View("ScholarshipForm", scholarship);
            }

            _repository.SaveScholarship(scholarship);
            TempData["Success"] = "Scholarship added successfully.";
            return RedirectToAction("Scholarships");
        }

        [AdminAuthorize]
        public ActionResult EditScholarship(int id)
        {
            var scholarship = _repository.GetScholarshipById(id);
            if (scholarship == null)
            {
                return HttpNotFound();
            }

            return View("ScholarshipForm", scholarship);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult EditScholarship(Scholarship scholarship)
        {
            if (!ModelState.IsValid)
            {
                return View("ScholarshipForm", scholarship);
            }

            _repository.SaveScholarship(scholarship);
            TempData["Success"] = "Scholarship updated successfully.";
            return RedirectToAction("Scholarships");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult DeleteScholarship(int id)
        {
            try
            {
                _repository.DeleteScholarship(id);
                TempData["Success"] = "Scholarship deleted successfully.";
            }
            catch
            {
                TempData["Error"] = "This scholarship has linked applications. Deactivate it instead of deleting.";
            }

            return RedirectToAction("Scholarships");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult ToggleScholarship(int id)
        {
            _repository.ToggleScholarshipStatus(id);
            return RedirectToAction("Scholarships");
        }

        [AdminAuthorize]
        public ActionResult Students(string search, string status)
        {
            ViewBag.Search = search;
            ViewBag.Status = status;
            return View(_repository.GetStudentApplications(search, status));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult UpdateStudentStatus(int studentId, string status, string remarks)
        {
            _repository.UpdateApplicationStatus(studentId, status, remarks);
            TempData["Success"] = "Application status updated.";
            return RedirectToAction("Students");
        }

        [AdminAuthorize]
        public ActionResult Donors(string search)
        {
            ViewBag.Search = search;
            return View(_repository.GetDonors(search));
        }

        [AdminAuthorize]
        public ActionResult DonationReport(string search)
        {
            var donors = _repository.GetDonors(search);
            var csv = new StringBuilder();
            csv.AppendLine("DonationId,DonatorName,Email,Phone,Amount,Purpose,PaymentMethod,DonationDate");

            foreach (var donor in donors)
            {
                csv.AppendLine(string.Format("{0},\"{1}\",{2},{3},{4},\"{5}\",{6},{7:yyyy-MM-dd}",
                    donor.DonationId,
                    donor.DonatorName,
                    donor.Email,
                    donor.PhoneNumber,
                    donor.DonationAmount,
                    donor.DonationPurpose,
                    donor.PaymentMethod,
                    donor.DonationDate));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "bharat-shiksha-donation-report.csv");
        }

        [AdminAuthorize]
        public ActionResult DonationReportPdf(string search)
        {
            var donors = _repository.GetDonors(search);
            var csv = new StringBuilder();
            csv.AppendLine("DonationId,DonatorName,Email,Phone,Amount,Purpose,PaymentMethod,DonationDate");

            foreach (var donor in donors)
            {
                csv.AppendLine(string.Format("{0},\"{1}\",{2},{3},{4},\"{5}\",{6},{7:yyyy-MM-dd}",
                    donor.DonationId,
                    donor.DonatorName,
                    donor.Email,
                    donor.PhoneNumber,
                    donor.DonationAmount,
                    donor.DonationPurpose,
                    donor.PaymentMethod,
                    donor.DonationDate));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "bharat-shiksha-donation-report.csv");
        }

        [AdminAuthorize]
        public ActionResult StudentReportPdf(string search, string status)
        {
            var students = _repository.GetStudentApplications(search, status);
            var csv = new StringBuilder();
            csv.AppendLine("StudentId,ApplicationId,FullName,MobileNumber,Email,State,CourseName,Status,AppliedAt");

            foreach (var student in students)
            {
                csv.AppendLine(string.Format("{0},\"{1}\",\"{2}\",{3},{4},{5},\"{6}\",{7},{8:yyyy-MM-dd}",
                    student.StudentId,
                    student.ApplicationId,
                    student.FullName,
                    student.MobileNumber,
                    student.Email,
                    student.State,
                    student.CourseName,
                    student.Status,
                    student.AppliedAt));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "bharat-shiksha-student-report.csv");
        }

        [AdminAuthorize]
        public ActionResult ScholarshipReportPdf()
        {
            var scholarships = _repository.GetScholarships(includeInactive: true);
            var csv = new StringBuilder();
            csv.AppendLine("ScholarshipId,Name,Type,Category,Amount,LastDate,IsActive");

            foreach (var scholarship in scholarships)
            {
                csv.AppendLine(string.Format("{0},\"{1}\",\"{2}\",{3},{4},{5:yyyy-MM-dd},{6}",
                    scholarship.ScholarshipId,
                    scholarship.ScholarshipName,
                    scholarship.ScholarshipType,
                    scholarship.Category,
                    scholarship.ScholarshipAmount,
                    scholarship.LastDate,
                    scholarship.IsActive ? "Yes" : "No"));
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "bharat-shiksha-scholarship-report.csv");
        }

        [AdminAuthorize]
        public ActionResult DashboardReportPdf()
        {
            var stats = _repository.GetDashboardStats();
            var csv = new StringBuilder();
            csv.AppendLine("Metric,Value");
            csv.AppendLine($"Total Donations,₹{stats.TotalDonations:N0}");
            csv.AppendLine($"Total Students,{stats.TotalStudentsSupported}");
            csv.AppendLine($"Active Scholarships,{stats.ActiveScholarships}");
            csv.AppendLine($"States Reached,{stats.StatesReached}");
            csv.AppendLine($"Pending Applications,{stats.PendingApplications}");
            csv.AppendLine($"Approved Students,{stats.ApprovedStudents}");
            csv.AppendLine($"Rejected Students,{stats.RejectedStudents}");

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "bharat-shiksha-dashboard-report.csv");
        }
    }
}