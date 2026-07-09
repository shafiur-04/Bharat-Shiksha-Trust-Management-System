using System;
using System.Collections.Generic;
using System.Web.Mvc;
using BharatShikshaTrustManagementSystem.Data;
using BharatShikshaTrustManagementSystem.Models;

namespace BharatShikshaTrustManagementSystem.Controllers
{
    public class ScholarshipController : Controller
    {
        private readonly TrustRepository _repository = new TrustRepository();

        public ActionResult Index(string search, string category, string state)
        {
            try
            {
                var model = new ScholarshipFilterViewModel
                {
                    Search = search,
                    Category = category,
                    State = state,
                    Scholarships = _repository.GetScholarships(search, category, state),
                    Categories = _repository.GetScholarshipCategories(),
                    States = _repository.GetScholarshipStates()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseError = "Database is not ready. Please start MySQL and import Database/bharat_shiksha_trust_db.sql. Details: " + ex.Message;
                return View(new ScholarshipFilterViewModel
                {
                    Search = search,
                    Category = category,
                    State = state,
                    Scholarships = new List<Scholarship>(),
                    Categories = new List<string>(),
                    States = new List<string>()
                });
            }
        }

        public ActionResult Details(int id)
        {
            try
            {
                var scholarship = _repository.GetScholarshipById(id);
                if (scholarship == null)
                {
                    return HttpNotFound();
                }

                return Json(new
                {
                    scholarship.ScholarshipId,
                    scholarship.ScholarshipName,
                    scholarship.ScholarshipType,
                    scholarship.EligibilityCriteria,
                    Amount = scholarship.ScholarshipAmount.ToString("N0"),
                    LastDate = scholarship.LastDate.ToString("dd MMM yyyy"),
                    scholarship.RequiredDocuments,
                    scholarship.StateEligibility,
                    scholarship.Category
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 503;
                return Json(new { Error = "Database is not ready: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
