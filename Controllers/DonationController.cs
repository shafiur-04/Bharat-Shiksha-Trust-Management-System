using System;
using System.Collections.Generic;
using System.Web.Mvc;
using BharatShikshaTrustManagementSystem.Data;
using BharatShikshaTrustManagementSystem.Models;

namespace BharatShikshaTrustManagementSystem.Controllers
{
    public class DonationController : Controller
    {
        private readonly TrustRepository _repository = new TrustRepository();

        public ActionResult Index()
        {
            return View(BuildDonationModel(new Donation()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DonationPageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(BuildDonationModel(model.Donation));
            }

            try
            {
                _repository.SaveDonation(model.Donation);
                TempData["Success"] = "Dhanyavaad. Your contribution has been recorded and will support a student's education.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Database is not ready. Please start MySQL and import Database/bharat_shiksha_trust_db.sql. Details: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        private DonationPageViewModel BuildDonationModel(Donation donation)
        {
            try
            {
                return new DonationPageViewModel
                {
                    Donation = donation,
                    RecentDonors = _repository.GetRecentDonors(),
                    TopContributors = _repository.GetTopContributors(),
                    Stats = _repository.GetDashboardStats()
                };
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseError = "Database is not ready. Please start MySQL and import Database/bharat_shiksha_trust_db.sql. Details: " + ex.Message;
                return new DonationPageViewModel
                {
                    Donation = donation,
                    RecentDonors = new List<DonorSummary>(),
                    TopContributors = new List<DonorSummary>(),
                    Stats = new DashboardStats()
                };
            }
        }
    }
}
