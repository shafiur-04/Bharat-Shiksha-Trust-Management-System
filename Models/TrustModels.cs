using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace BharatShikshaTrustManagementSystem.Models
{
    public class HomeIndexViewModel
    {
        public DashboardStats Stats { get; set; }
        public List<StudentTestimonial> Testimonials { get; set; }
        public List<Scholarship> FeaturedScholarships { get; set; }
    }

    public class DashboardStats
    {
        public decimal TotalDonations { get; set; }
        public int TotalStudentsSupported { get; set; }
        public int ActiveScholarships { get; set; }
        public int StatesReached { get; set; }
        public int PendingApplications { get; set; }
        public int ApprovedStudents { get; set; }
        public int RejectedStudents { get; set; }
    }

    public class Scholarship
    {
        public int ScholarshipId { get; set; }

        [Required, Display(Name = "Scholarship Name")]
        public string ScholarshipName { get; set; }

        [Required, Display(Name = "Scholarship Type")]
        public string ScholarshipType { get; set; }

        [Required, Display(Name = "Eligibility Criteria")]
        public string EligibilityCriteria { get; set; }

        [Required, Range(1000, 5000000), Display(Name = "Scholarship Amount")]
        public decimal ScholarshipAmount { get; set; }

        [Required, Display(Name = "Last Date")]
        [DataType(DataType.Date)]
        public DateTime LastDate { get; set; }

        [Required, Display(Name = "Required Documents")]
        public string RequiredDocuments { get; set; }

        [Required, Display(Name = "State Eligibility")]
        public string StateEligibility { get; set; }

        [Required]
        public string Category { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ScholarshipFilterViewModel
    {
        public string Search { get; set; }
        public string Category { get; set; }
        public string State { get; set; }
        public List<Scholarship> Scholarships { get; set; }
        public List<string> Categories { get; set; }
        public List<string> States { get; set; }
    }

    public class StudentApplication
    {
        public int StudentId { get; set; }
        public string ApplicationId { get; set; }

        [Required, Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required, Display(Name = "Father Name")]
        public string FatherName { get; set; }

        [Required, Display(Name = "Mother Name")]
        public string MotherName { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required, Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required, RegularExpression(@"^\d{12}$", ErrorMessage = "Aadhaar must contain exactly 12 digits."), Display(Name = "Aadhaar Number")]
        public string AadhaarNumber { get; set; }

        [Required, RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid Indian mobile number."), Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        public string District { get; set; }

        [Required, RegularExpression(@"^\d{6}$", ErrorMessage = "PIN code must contain 6 digits."), Display(Name = "Pin Code")]
        public string PinCode { get; set; }

        [Required]
        public string Category { get; set; }

        [Required, Range(0, 10000000), Display(Name = "Annual Family Income")]
        public decimal AnnualFamilyIncome { get; set; }

        [Required, Display(Name = "College Name")]
        public string CollegeName { get; set; }

        [Required, Display(Name = "University Name")]
        public string UniversityName { get; set; }

        [Required, Display(Name = "Course Name")]
        public string CourseName { get; set; }

        [Required, Display(Name = "Year/Semester")]
        public string YearSemester { get; set; }

        [Required, Range(0, 100), Display(Name = "Percentage/CGPA")]
        public decimal PercentageCgpa { get; set; }

        [Required, Display(Name = "Scholarship Applying For")]
        public int ScholarshipId { get; set; }

        [Display(Name = "Study Abroad Interest")]
        public bool StudyAbroadInterest { get; set; }

        public string AadhaarPath { get; set; }
        public string IncomeCertificatePath { get; set; }
        public string CasteCertificatePath { get; set; }
        public string MarksheetPath { get; set; }
        public string BonafideCertificatePath { get; set; }
        public string PassportPath { get; set; }
        public string PhotoPath { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
        public DateTime AppliedAt { get; set; }

        public HttpPostedFileBase AadhaarFile { get; set; }
        public HttpPostedFileBase IncomeCertificateFile { get; set; }
        public HttpPostedFileBase CasteCertificateFile { get; set; }
        public HttpPostedFileBase MarksheetFile { get; set; }
        public HttpPostedFileBase BonafideCertificateFile { get; set; }
        public HttpPostedFileBase PassportFile { get; set; }
        public HttpPostedFileBase PhotoFile { get; set; }
    }

    public class StudentListItem
    {
        public int StudentId { get; set; }
        public string ApplicationId { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string State { get; set; }
        public string CourseName { get; set; }
        public string ScholarshipName { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
        public DateTime AppliedAt { get; set; }
    }

    public class StudentTestimonial
    {
        public string StudentName { get; set; }
        public string State { get; set; }
        public string Course { get; set; }
        public string ScholarshipReceived { get; set; }
        public string PhotoPath { get; set; }
        public string Quote { get; set; }
    }

    public class DonationPageViewModel
    {
        public Donation Donation { get; set; }
        public List<DonorSummary> RecentDonors { get; set; }
        public List<DonorSummary> TopContributors { get; set; }
        public DashboardStats Stats { get; set; }
    }

    public class Donation
    {
        public int DonationId { get; set; }
        public int DonorId { get; set; }

        [Required, Display(Name = "Donator Name")]
        public string DonatorName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid Indian mobile number.")]
        public string PhoneNumber { get; set; }

        [Required]
        public string Address { get; set; }

        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Enter a valid PAN number.")]
        public string PanNumber { get; set; }

        [Required, Range(1, 10000000), Display(Name = "Donation Amount")]
        public decimal DonationAmount { get; set; }

        [Required, Display(Name = "Donation Purpose")]
        public string DonationPurpose { get; set; }

        [Required, Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        public DateTime DonationDate { get; set; }
    }

    public class DonorSummary
    {
        public int DonationId { get; set; }
        public string DonatorName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public decimal DonationAmount { get; set; }
        public string DonationPurpose { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime DonationDate { get; set; }
    }

    public class TeamMember
    {
        public int TeamMemberId { get; set; }
        public int SrNo { get; set; }
        public string Name { get; set; }
        public string RollNumber { get; set; }
        public string Batch { get; set; }
        public string RoleTitle { get; set; }
    }

    public class ContactMessage
    {
        public int ContactMessageId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Message { get; set; }
    }

    public class AdminLoginViewModel
    {
        [Required]
        public string Username { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class AdminUser
    {
        public int AdminId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public DashboardStats Stats { get; set; }
        public List<ChartPoint> MonthlyDonations { get; set; }
        public List<StudentListItem> RecentApplications { get; set; }
        public List<DonorSummary> RecentDonations { get; set; }
    }

    public class ChartPoint
    {
        public string Label { get; set; }
        public decimal Value { get; set; }
    }
}
