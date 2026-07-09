using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;
using BharatShikshaTrustManagementSystem.Data;
using BharatShikshaTrustManagementSystem.Models;

namespace BharatShikshaTrustManagementSystem.Controllers
{
    public class ApplicationController : Controller
    {
        private readonly TrustRepository _repository = new TrustRepository();
        private static readonly string[] DocumentExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
        private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png" };
        private const int MaxUploadBytes = 5 * 1024 * 1024;
        private static readonly string[] StateOptions =
        {
            "Andaman and Nicobar Islands", "Andhra Pradesh", "Arunachal Pradesh", "Assam", "Bihar", "Chandigarh",
            "Chhattisgarh", "Dadra and Nagar Haveli and Daman and Diu", "Delhi", "Goa", "Gujarat", "Haryana",
            "Himachal Pradesh", "Jammu and Kashmir", "Jharkhand", "Karnataka", "Kerala", "Ladakh", "Lakshadweep",
            "Madhya Pradesh", "Maharashtra", "Manipur", "Meghalaya", "Mizoram", "Nagaland", "Odisha", "Puducherry",
            "Punjab", "Rajasthan", "Sikkim", "Tamil Nadu", "Telangana", "Tripura", "Uttar Pradesh", "Uttarakhand",
            "West Bengal"
        };

        public ActionResult Apply(int? scholarshipId)
        {
            var model = new StudentApplication
            {
                ScholarshipId = scholarshipId ?? 0,
                DateOfBirth = DateTime.Today.AddYears(-18)
            };
            PopulateScholarshipListSafely(model.ScholarshipId);
            PopulateStateList(model.State);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Apply(StudentApplication application)
        {
            PopulateScholarshipListSafely(application.ScholarshipId);
            PopulateStateList(application.State);

            SaveRequiredUploads(application);

            if (!ModelState.IsValid)
            {
                return View(application);
            }

            try
            {
                var applicationId = _repository.SaveStudentApplication(application);
                TempData["Success"] = "Your scholarship application was submitted successfully. Application ID: " + applicationId;
                return RedirectToAction("Status", new { applicationId = applicationId, mobileNumber = application.MobileNumber });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Database is not ready. Please start MySQL and import Database/bharat_shiksha_trust_db.sql. Details: " + ex.Message);
                return View(application);
            }
        }

        private void PopulateStateList(string selectedState = null)
        {
            ViewBag.States = new SelectList(StateOptions, selectedState);
        }

        public ActionResult Status(string applicationId, string mobileNumber)
        {
            if (!string.IsNullOrWhiteSpace(applicationId) && !string.IsNullOrWhiteSpace(mobileNumber))
            {
                try
                {
                    ViewBag.Application = _repository.TrackApplication(applicationId, mobileNumber);
                }
                catch (Exception ex)
                {
                    ViewBag.DatabaseError = "Database is not ready. Please start MySQL and import Database/bharat_shiksha_trust_db.sql. Details: " + ex.Message;
                }
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Status(FormCollection form)
        {
            var applicationId = form["applicationId"];
            var mobileNumber = form["mobileNumber"];
            try
            {
                ViewBag.Application = _repository.TrackApplication(applicationId, mobileNumber);
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseError = "Database is not ready. Please start MySQL and import Database/bharat_shiksha_trust_db.sql. Details: " + ex.Message;
            }
            ViewBag.ApplicationId = applicationId;
            ViewBag.MobileNumber = mobileNumber;
            return View();
        }

        private void PopulateScholarshipList(int selectedId = 0)
        {
            ViewBag.Scholarships = new SelectList(_repository.GetScholarships(), "ScholarshipId", "ScholarshipName", selectedId);
        }

        private void PopulateScholarshipListSafely(int selectedId = 0)
        {
            try
            {
                PopulateScholarshipList(selectedId);
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseError = "Database is not ready. Please start MySQL and import Database/bharat_shiksha_trust_db.sql. Details: " + ex.Message;
                ViewBag.Scholarships = new SelectList(new List<Scholarship>(), "ScholarshipId", "ScholarshipName", selectedId);
            }
        }

        private void SaveRequiredUploads(StudentApplication application)
        {
            application.AadhaarPath = SaveUpload(application.AadhaarFile, "Aadhaar", "Aadhaar Card", false, true);
            application.IncomeCertificatePath = SaveUpload(application.IncomeCertificateFile, "Income", "Income Certificate", false, true);
            application.CasteCertificatePath = SaveUpload(application.CasteCertificateFile, "Caste", "Caste Certificate", false, true);
            application.MarksheetPath = SaveUpload(application.MarksheetFile, "Marksheets", "Marksheet", false, true);
            application.BonafideCertificatePath = SaveUpload(application.BonafideCertificateFile, "Bonafide", "Bonafide Certificate", false, true);
            application.PassportPath = SaveUpload(application.PassportFile, "Passport", "Passport", false, false);
            application.PhotoPath = SaveUpload(application.PhotoFile, "Photos", "Passport Size Photo", true, true);
        }

        private string SaveUpload(HttpPostedFileBase file, string folder, string displayName, bool imageOnly, bool required)
        {
            // App_Data is intentionally used for uploaded documents because IIS blocks direct public browsing.
            if (file == null || file.ContentLength == 0)
            {
                if (required)
                {
                    ModelState.AddModelError(string.Empty, displayName + " is required.");
                }

                return null;
            }

            if (file.ContentLength > MaxUploadBytes)
            {
                ModelState.AddModelError(string.Empty, displayName + " must be less than 5 MB.");
                return null;
            }

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension))
            {
                ModelState.AddModelError(string.Empty, displayName + " file type is not allowed.");
                return null;
            }

            extension = extension.ToLowerInvariant();
            var allowedExtensions = imageOnly ? ImageExtensions : DocumentExtensions;
            if (Array.IndexOf(allowedExtensions, extension) < 0)
            {
                ModelState.AddModelError(string.Empty, displayName + " must be " + string.Join(", ", allowedExtensions) + ".");
                return null;
            }

            var safeFileName = Guid.NewGuid().ToString("N") + extension;
            var relativeFolder = "~/App_Data/Uploads/" + folder + "/";
            var absoluteFolder = Server.MapPath(relativeFolder);
            Directory.CreateDirectory(absoluteFolder);
            var absolutePath = Path.Combine(absoluteFolder, safeFileName);
            file.SaveAs(absolutePath);

            return relativeFolder + safeFileName;
        }
    }
}
