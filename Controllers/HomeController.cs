using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using BharatShikshaTrustManagementSystem.Data;
using BharatShikshaTrustManagementSystem.Models;

namespace BharatShikshaTrustManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly TrustRepository _repository = new TrustRepository();

        public ActionResult Index()
        {
            try
            {
                var model = new HomeIndexViewModel
                {
                    Stats = _repository.GetDashboardStats(),
                    Testimonials = _repository.GetTestimonials(),
                    FeaturedScholarships = _repository.GetScholarships().Take(3).ToList()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseError = BuildDatabaseMessage(ex);
                return View(BuildOfflineHomeModel());
            }
        }

        public ActionResult About()
        {
            try
            {
                return View(_repository.GetTeamMembers());
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseError = BuildDatabaseMessage(ex);
                return View(BuildOfflineTeamMembers());
            }
        }

        public ActionResult Contact()
        {
            return View(new ContactMessage());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactMessage message)
        {
            if (!ModelState.IsValid)
            {
                return View(message);
            }

            try
            {
                _repository.SaveContactMessage(message);
                TempData["Success"] = "Thank you. Bharat Shiksha Trust will respond to your message shortly.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = BuildDatabaseMessage(ex);
            }

            return RedirectToAction("Contact");
        }

        public ActionResult FAQ()
        {
            return View();
        }

        public ActionResult DownloadBrochure()
        {
            return File("~/Content/brochure/bharat-shiksha-trust-brochure.pdf",
                "application/pdf",
                "Bharat-Shiksha-Trust-Scholarship-Brochure.pdf");
        }

        private static HomeIndexViewModel BuildOfflineHomeModel()
        {
            return new HomeIndexViewModel
            {
                Stats = new DashboardStats(),
                Testimonials = new List<StudentTestimonial>
                {
                    new StudentTestimonial
                    {
                        StudentName = "Priya Kumari",
                        State = "Bihar",
                        Course = "B.Sc Mathematics",
                        ScholarshipReceived = "Graduation Support",
                        PhotoPath = "~/Content/images/scholarship-graduation.png",
                        Quote = "Education support can change the direction of an entire family."
                    }
                },
                FeaturedScholarships = new List<Scholarship>
                {
                    new Scholarship
                    {
                        ScholarshipName = "Bharat Graduation Pragati Scholarship",
                        ScholarshipType = "Need Based Graduation Support",
                        Category = "Graduation",
                        EligibilityCriteria = "Import the MySQL script to load live scholarship data.",
                        ScholarshipAmount = 35000,
                        LastDate = DateTime.Today.AddMonths(2),
                        RequiredDocuments = "Aadhaar, income certificate, marksheet",
                        StateEligibility = "All India",
                        IsActive = true
                    }
                }
            };
        }

        private static List<TeamMember> BuildOfflineTeamMembers()
        {
            return new List<TeamMember>
            {
                new TeamMember { SrNo = 1, Name = "Aarav Sharma", RollNumber = "BST2026CS001", Batch = "BCA Final Year 2026", RoleTitle = "Project Lead" },
                new TeamMember { SrNo = 2, Name = "Meera Iyer", RollNumber = "BST2026CS002", Batch = "BCA Final Year 2026", RoleTitle = "UI/UX Designer" },
                new TeamMember { SrNo = 3, Name = "Kabir Khan", RollNumber = "BST2026CS003", Batch = "BCA Final Year 2026", RoleTitle = "Database Developer" },
                new TeamMember { SrNo = 4, Name = "Ananya Patil", RollNumber = "BST2026CS004", Batch = "BCA Final Year 2026", RoleTitle = "Backend Developer" },
                new TeamMember { SrNo = 5, Name = "Rohan Verma", RollNumber = "BST2026CS005", Batch = "BCA Final Year 2026", RoleTitle = "Testing Coordinator" }
            };
        }

        private static string BuildDatabaseMessage(Exception ex)
        {
            return "Database is not ready. Please start MySQL and import Database/bharat_shiksha_trust_db.sql. Details: " + ex.Message;
        }
    }
}
