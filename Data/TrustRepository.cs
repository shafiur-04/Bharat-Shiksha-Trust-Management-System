using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using BharatShikshaTrustManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace BharatShikshaTrustManagementSystem.Data
{
    public class TrustRepository
    {
        // This repository keeps database access in one place.
        // Every query below uses MySqlCommand parameters instead of string-concatenating user input.
        public DashboardStats GetDashboardStats()
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                return new DashboardStats
                {
                    TotalDonations = GetDecimal(connection, "SELECT COALESCE(SUM(amount), 0) FROM donations"),
                    TotalStudentsSupported = GetInt(connection, "SELECT COUNT(*) FROM students WHERE status = 'Approved'"),
                    ActiveScholarships = GetInt(connection, "SELECT COUNT(*) FROM scholarships WHERE is_active = 1"),
                    StatesReached = GetInt(connection, "SELECT COUNT(DISTINCT state) FROM students"),
                    PendingApplications = GetInt(connection, "SELECT COUNT(*) FROM students WHERE status = 'Pending'"),
                    ApprovedStudents = GetInt(connection, "SELECT COUNT(*) FROM students WHERE status = 'Approved'"),
                    RejectedStudents = GetInt(connection, "SELECT COUNT(*) FROM students WHERE status = 'Rejected'")
                };
            }
        }

        public List<StudentTestimonial> GetTestimonials()
        {
            var testimonials = new List<StudentTestimonial>();
            const string sql = @"
                SELECT s.full_name, s.state, s.course_name, s.photo_path, sc.scholarship_name
                FROM students s
                LEFT JOIN scholarships sc ON sc.scholarship_id = s.scholarship_id
                WHERE s.status = 'Approved'
                ORDER BY s.applied_at DESC
                LIMIT 3";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var photoPath = GetString(reader, "photo_path");
                        var useDefaultPhoto = string.IsNullOrWhiteSpace(photoPath)
                            || !photoPath.StartsWith("~/Content/images/", StringComparison.OrdinalIgnoreCase);

                        testimonials.Add(new StudentTestimonial
                        {
                            StudentName = GetString(reader, "full_name"),
                            State = GetString(reader, "state"),
                            Course = GetString(reader, "course_name"),
                            ScholarshipReceived = GetString(reader, "scholarship_name"),
                            PhotoPath = useDefaultPhoto
                                ? "~/Content/images/scholarship-graduation.png"
                                : photoPath,
                            Quote = "This scholarship helped my family believe that higher education is possible."
                        });
                    }
                }
            }

            return testimonials;
        }

        public List<TeamMember> GetTeamMembers()
        {
            var members = new List<TeamMember>();
            const string sql = "SELECT * FROM team_members ORDER BY sr_no";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        members.Add(new TeamMember
                        {
                            TeamMemberId = GetInt32(reader, "team_member_id"),
                            SrNo = GetInt32(reader, "sr_no"),
                            Name = GetString(reader, "name"),
                            RollNumber = GetString(reader, "roll_number"),
                            Batch = GetString(reader, "batch"),
                            RoleTitle = GetString(reader, "role_title")
                        });
                    }
                }
            }

            return members;
        }

        public void SaveContactMessage(ContactMessage message)
        {
            const string sql = @"
                INSERT INTO contact_messages(name, email, subject, message)
                VALUES(@Name, @Email, @Subject, @Message)";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Name", message.Name);
                command.Parameters.AddWithValue("@Email", message.Email);
                command.Parameters.AddWithValue("@Subject", message.Subject);
                command.Parameters.AddWithValue("@Message", message.Message);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public List<Scholarship> GetScholarships(string search = null, string category = null, string state = null, bool includeInactive = false)
        {
            var scholarships = new List<Scholarship>();
            var sql = new StringBuilder("SELECT * FROM scholarships WHERE 1 = 1 ");

            if (!includeInactive)
            {
                sql.Append("AND is_active = 1 ");
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                sql.Append("AND (scholarship_name LIKE @Search OR eligibility_criteria LIKE @Search OR scholarship_type LIKE @Search) ");
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                sql.Append("AND category = @Category ");
            }

            if (!string.IsNullOrWhiteSpace(state))
            {
                sql.Append("AND (state_eligibility = 'All India' OR state_eligibility LIKE @State) ");
            }

            sql.Append("ORDER BY is_active DESC, last_date ASC");

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql.ToString(), connection))
            {
                if (!string.IsNullOrWhiteSpace(search))
                {
                    command.Parameters.AddWithValue("@Search", "%" + search.Trim() + "%");
                }

                if (!string.IsNullOrWhiteSpace(category))
                {
                    command.Parameters.AddWithValue("@Category", category);
                }

                if (!string.IsNullOrWhiteSpace(state))
                {
                    command.Parameters.AddWithValue("@State", "%" + state.Trim() + "%");
                }

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        scholarships.Add(MapScholarship(reader));
                    }
                }
            }

            return scholarships;
        }

        public List<string> GetScholarshipCategories()
        {
            return GetStringList("SELECT DISTINCT category FROM scholarships WHERE is_active = 1 ORDER BY category");
        }

        public List<string> GetScholarshipStates()
        {
            return GetStringList("SELECT DISTINCT state_eligibility FROM scholarships WHERE is_active = 1 ORDER BY state_eligibility");
        }

        public Scholarship GetScholarshipById(int id)
        {
            const string sql = "SELECT * FROM scholarships WHERE scholarship_id = @Id";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapScholarship(reader) : null;
                }
            }
        }

        public void SaveScholarship(Scholarship scholarship)
        {
            var insertSql = @"
                INSERT INTO scholarships
                (scholarship_name, scholarship_type, eligibility_criteria, amount, last_date, required_documents, state_eligibility, category, is_active)
                VALUES
                (@Name, @Type, @Eligibility, @Amount, @LastDate, @Documents, @StateEligibility, @Category, @IsActive)";

            var updateSql = @"
                UPDATE scholarships
                SET scholarship_name = @Name,
                    scholarship_type = @Type,
                    eligibility_criteria = @Eligibility,
                    amount = @Amount,
                    last_date = @LastDate,
                    required_documents = @Documents,
                    state_eligibility = @StateEligibility,
                    category = @Category,
                    is_active = @IsActive
                WHERE scholarship_id = @Id";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(scholarship.ScholarshipId == 0 ? insertSql : updateSql, connection))
            {
                command.Parameters.AddWithValue("@Id", scholarship.ScholarshipId);
                AddScholarshipParameters(command, scholarship);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteScholarship(int id)
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand("DELETE FROM scholarships WHERE scholarship_id = @Id", connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void ToggleScholarshipStatus(int id)
        {
            const string sql = "UPDATE scholarships SET is_active = CASE WHEN is_active = 1 THEN 0 ELSE 1 END WHERE scholarship_id = @Id";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public string SaveStudentApplication(StudentApplication application)
        {
            // Application IDs are generated on the server so students get a predictable tracking number.
            application.ApplicationId = GenerateApplicationId();

            const string sql = @"
                INSERT INTO students
                (application_id, scholarship_id, full_name, father_name, mother_name, gender, date_of_birth, aadhaar_number,
                 mobile_number, email, address, state, district, pin_code, category, annual_family_income, college_name,
                 university_name, course_name, year_semester, percentage_cgpa, study_abroad_interest, aadhaar_path,
                 income_certificate_path, caste_certificate_path, marksheet_path, bonafide_certificate_path, passport_path, photo_path)
                VALUES
                (@ApplicationId, @ScholarshipId, @FullName, @FatherName, @MotherName, @Gender, @DateOfBirth, @AadhaarNumber,
                 @MobileNumber, @Email, @Address, @State, @District, @PinCode, @Category, @AnnualFamilyIncome, @CollegeName,
                 @UniversityName, @CourseName, @YearSemester, @PercentageCgpa, @StudyAbroadInterest, @AadhaarPath,
                 @IncomePath, @CastePath, @MarksheetPath, @BonafidePath, @PassportPath, @PhotoPath)";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ApplicationId", application.ApplicationId);
                command.Parameters.AddWithValue("@ScholarshipId", application.ScholarshipId);
                command.Parameters.AddWithValue("@FullName", application.FullName);
                command.Parameters.AddWithValue("@FatherName", application.FatherName);
                command.Parameters.AddWithValue("@MotherName", application.MotherName);
                command.Parameters.AddWithValue("@Gender", application.Gender);
                command.Parameters.AddWithValue("@DateOfBirth", application.DateOfBirth);
                command.Parameters.AddWithValue("@AadhaarNumber", application.AadhaarNumber);
                command.Parameters.AddWithValue("@MobileNumber", application.MobileNumber);
                command.Parameters.AddWithValue("@Email", application.Email);
                command.Parameters.AddWithValue("@Address", application.Address);
                command.Parameters.AddWithValue("@State", application.State);
                command.Parameters.AddWithValue("@District", application.District);
                command.Parameters.AddWithValue("@PinCode", application.PinCode);
                command.Parameters.AddWithValue("@Category", application.Category);
                command.Parameters.AddWithValue("@AnnualFamilyIncome", application.AnnualFamilyIncome);
                command.Parameters.AddWithValue("@CollegeName", application.CollegeName);
                command.Parameters.AddWithValue("@UniversityName", application.UniversityName);
                command.Parameters.AddWithValue("@CourseName", application.CourseName);
                command.Parameters.AddWithValue("@YearSemester", application.YearSemester);
                command.Parameters.AddWithValue("@PercentageCgpa", application.PercentageCgpa);
                command.Parameters.AddWithValue("@StudyAbroadInterest", application.StudyAbroadInterest);
                command.Parameters.AddWithValue("@AadhaarPath", application.AadhaarPath);
                command.Parameters.AddWithValue("@IncomePath", application.IncomeCertificatePath);
                command.Parameters.AddWithValue("@CastePath", application.CasteCertificatePath);
                command.Parameters.AddWithValue("@MarksheetPath", application.MarksheetPath);
                command.Parameters.AddWithValue("@BonafidePath", application.BonafideCertificatePath);
                command.Parameters.AddWithValue("@PassportPath", (object)application.PassportPath ?? DBNull.Value);
                command.Parameters.AddWithValue("@PhotoPath", application.PhotoPath);
                connection.Open();
                command.ExecuteNonQuery();
            }

            return application.ApplicationId;
        }

        public List<StudentListItem> GetStudentApplications(string search = null, string status = null, int limit = 0)
        {
            var students = new List<StudentListItem>();
            var sql = new StringBuilder(@"
                SELECT s.student_id, s.application_id, s.full_name, s.mobile_number, s.email, s.state,
                       s.course_name, s.status, s.remarks, s.applied_at, sc.scholarship_name
                FROM students s
                LEFT JOIN scholarships sc ON sc.scholarship_id = s.scholarship_id
                WHERE 1 = 1 ");

            if (!string.IsNullOrWhiteSpace(search))
            {
                sql.Append("AND (s.application_id LIKE @Search OR s.full_name LIKE @Search OR s.mobile_number LIKE @Search OR s.state LIKE @Search) ");
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                sql.Append("AND s.status = @Status ");
            }

            sql.Append("ORDER BY s.applied_at DESC ");

            if (limit > 0)
            {
                sql.Append("LIMIT @Limit");
            }

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql.ToString(), connection))
            {
                if (!string.IsNullOrWhiteSpace(search))
                {
                    command.Parameters.AddWithValue("@Search", "%" + search.Trim() + "%");
                }

                if (!string.IsNullOrWhiteSpace(status))
                {
                    command.Parameters.AddWithValue("@Status", status);
                }

                if (limit > 0)
                {
                    command.Parameters.AddWithValue("@Limit", limit);
                }

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(MapStudentListItem(reader));
                    }
                }
            }

            return students;
        }

        public StudentListItem TrackApplication(string applicationId, string mobileNumber)
        {
            const string sql = @"
                SELECT s.student_id, s.application_id, s.full_name, s.mobile_number, s.email, s.state,
                       s.course_name, s.status, s.remarks, s.applied_at, sc.scholarship_name
                FROM students s
                LEFT JOIN scholarships sc ON sc.scholarship_id = s.scholarship_id
                WHERE s.application_id = @ApplicationId AND s.mobile_number = @MobileNumber";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ApplicationId", applicationId);
                command.Parameters.AddWithValue("@MobileNumber", mobileNumber);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapStudentListItem(reader) : null;
                }
            }
        }

        public void UpdateApplicationStatus(int studentId, string status, string remarks)
        {
            const string sql = "UPDATE students SET status = @Status, remarks = @Remarks, updated_at = NOW() WHERE student_id = @StudentId";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId);
                command.Parameters.AddWithValue("@Status", status);
                command.Parameters.AddWithValue("@Remarks", remarks ?? string.Empty);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void SaveDonation(Donation donation)
        {
            // Donor and donation are saved in one transaction so the records stay consistent.
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var donorSql = @"
                            INSERT INTO donors(donator_name, email, phone_number, address, pan_number)
                            VALUES(@Name, @Email, @Phone, @Address, @Pan)";

                        int donorId;
                        using (var donorCommand = DbConnectionFactory.CreateCommand(donorSql, connection, transaction))
                        {
                            donorCommand.Parameters.AddWithValue("@Name", donation.DonatorName);
                            donorCommand.Parameters.AddWithValue("@Email", donation.Email);
                            donorCommand.Parameters.AddWithValue("@Phone", donation.PhoneNumber);
                            donorCommand.Parameters.AddWithValue("@Address", donation.Address);
                            donorCommand.Parameters.AddWithValue("@Pan", (object)donation.PanNumber ?? DBNull.Value);
                            donorCommand.ExecuteNonQuery();
                            donorId = Convert.ToInt32(donorCommand.LastInsertedId);
                        }

                        var donationSql = @"
                            INSERT INTO donations(donor_id, amount, purpose, payment_method)
                            VALUES(@DonorId, @Amount, @Purpose, @PaymentMethod)";

                        using (var donationCommand = DbConnectionFactory.CreateCommand(donationSql, connection, transaction))
                        {
                            donationCommand.Parameters.AddWithValue("@DonorId", donorId);
                            donationCommand.Parameters.AddWithValue("@Amount", donation.DonationAmount);
                            donationCommand.Parameters.AddWithValue("@Purpose", donation.DonationPurpose);
                            donationCommand.Parameters.AddWithValue("@PaymentMethod", donation.PaymentMethod);
                            donationCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<DonorSummary> GetRecentDonors(int limit = 6)
        {
            return GetDonors(null, limit);
        }

        public List<DonorSummary> GetTopContributors(int limit = 5)
        {
            var donors = new List<DonorSummary>();
            const string sql = @"
                SELECT d.donation_id, dn.donator_name, dn.email, dn.phone_number, d.amount, d.purpose, d.payment_method, d.donation_date
                FROM donations d
                INNER JOIN donors dn ON dn.donor_id = d.donor_id
                ORDER BY d.amount DESC
                LIMIT @Limit";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Limit", limit);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donors.Add(MapDonor(reader));
                    }
                }
            }

            return donors;
        }

        public List<DonorSummary> GetDonors(string search = null, int limit = 0)
        {
            var donors = new List<DonorSummary>();
            var sql = new StringBuilder(@"
                SELECT d.donation_id, dn.donator_name, dn.email, dn.phone_number, d.amount, d.purpose, d.payment_method, d.donation_date
                FROM donations d
                INNER JOIN donors dn ON dn.donor_id = d.donor_id
                WHERE 1 = 1 ");

            if (!string.IsNullOrWhiteSpace(search))
            {
                sql.Append("AND (dn.donator_name LIKE @Search OR dn.email LIKE @Search OR dn.phone_number LIKE @Search OR d.purpose LIKE @Search) ");
            }

            sql.Append("ORDER BY d.donation_date DESC ");

            if (limit > 0)
            {
                sql.Append("LIMIT @Limit");
            }

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql.ToString(), connection))
            {
                if (!string.IsNullOrWhiteSpace(search))
                {
                    command.Parameters.AddWithValue("@Search", "%" + search.Trim() + "%");
                }

                if (limit > 0)
                {
                    command.Parameters.AddWithValue("@Limit", limit);
                }

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donors.Add(MapDonor(reader));
                    }
                }
            }

            return donors;
        }

        public List<ChartPoint> GetMonthlyDonations()
        {
            var chart = new List<ChartPoint>();
            const string sql = @"
                SELECT DATE_FORMAT(donation_date, '%b %Y') AS label, SUM(amount) AS total
                FROM donations
                GROUP BY YEAR(donation_date), MONTH(donation_date), DATE_FORMAT(donation_date, '%b %Y')
                ORDER BY YEAR(donation_date), MONTH(donation_date)";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        chart.Add(new ChartPoint
                        {
                            Label = GetString(reader, "label"),
                            Value = GetDecimal(reader, "total")
                        });
                    }
                }
            }

            return chart;
        }

        public AdminUser ValidateAdmin(string username, string password)
        {
            const string sql = "SELECT admin_id, full_name, username, password_hash FROM admins WHERE username = @Username AND is_active = 1";

            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    var storedHash = GetString(reader, "password_hash");
                    if (!string.Equals(storedHash, HashPassword(password), StringComparison.OrdinalIgnoreCase))
                    {
                        return null;
                    }

                    return new AdminUser
                    {
                        AdminId = GetInt32(reader, "admin_id"),
                        FullName = GetString(reader, "full_name"),
                        Username = GetString(reader, "username")
                    };
                }
            }
        }

        private static void AddScholarshipParameters(MySqlCommand command, Scholarship scholarship)
        {
            command.Parameters.AddWithValue("@Name", scholarship.ScholarshipName);
            command.Parameters.AddWithValue("@Type", scholarship.ScholarshipType);
            command.Parameters.AddWithValue("@Eligibility", scholarship.EligibilityCriteria);
            command.Parameters.AddWithValue("@Amount", scholarship.ScholarshipAmount);
            command.Parameters.AddWithValue("@LastDate", scholarship.LastDate);
            command.Parameters.AddWithValue("@Documents", scholarship.RequiredDocuments);
            command.Parameters.AddWithValue("@StateEligibility", scholarship.StateEligibility);
            command.Parameters.AddWithValue("@Category", scholarship.Category);
            command.Parameters.AddWithValue("@IsActive", scholarship.IsActive);
        }

        private static Scholarship MapScholarship(MySqlDataReader reader)
        {
            return new Scholarship
            {
                ScholarshipId = GetInt32(reader, "scholarship_id"),
                ScholarshipName = GetString(reader, "scholarship_name"),
                ScholarshipType = GetString(reader, "scholarship_type"),
                EligibilityCriteria = GetString(reader, "eligibility_criteria"),
                ScholarshipAmount = GetDecimal(reader, "amount"),
                LastDate = GetDateTime(reader, "last_date"),
                RequiredDocuments = GetString(reader, "required_documents"),
                StateEligibility = GetString(reader, "state_eligibility"),
                Category = GetString(reader, "category"),
                IsActive = GetBoolean(reader, "is_active"),
                CreatedAt = GetDateTime(reader, "created_at")
            };
        }

        private static StudentListItem MapStudentListItem(MySqlDataReader reader)
        {
            return new StudentListItem
            {
                StudentId = GetInt32(reader, "student_id"),
                ApplicationId = GetString(reader, "application_id"),
                FullName = GetString(reader, "full_name"),
                MobileNumber = GetString(reader, "mobile_number"),
                Email = GetString(reader, "email"),
                State = GetString(reader, "state"),
                CourseName = GetString(reader, "course_name"),
                ScholarshipName = GetString(reader, "scholarship_name"),
                Status = GetString(reader, "status"),
                Remarks = GetString(reader, "remarks"),
                AppliedAt = GetDateTime(reader, "applied_at")
            };
        }

        private static DonorSummary MapDonor(MySqlDataReader reader)
        {
            return new DonorSummary
            {
                DonationId = GetInt32(reader, "donation_id"),
                DonatorName = GetString(reader, "donator_name"),
                Email = GetString(reader, "email"),
                PhoneNumber = GetString(reader, "phone_number"),
                DonationAmount = GetDecimal(reader, "amount"),
                DonationPurpose = GetString(reader, "purpose"),
                PaymentMethod = GetString(reader, "payment_method"),
                DonationDate = GetDateTime(reader, "donation_date")
            };
        }

        private static decimal GetDecimal(MySqlConnection connection, string sql)
        {
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                var value = command.ExecuteScalar();
                return value == DBNull.Value ? 0 : Convert.ToDecimal(value);
            }
        }

        private static int GetInt(MySqlConnection connection, string sql)
        {
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                var value = command.ExecuteScalar();
                return value == DBNull.Value ? 0 : Convert.ToInt32(value);
            }
        }

        private static List<string> GetStringList(string sql)
        {
            var items = new List<string>();
            using (var connection = DbConnectionFactory.CreateConnection())
            using (var command = DbConnectionFactory.CreateCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(reader.GetString(0));
                    }
                }
            }

            return items;
        }

        private static int GetInt32(MySqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal) ? 0 : reader.GetInt32(ordinal);
        }

        private static string GetString(MySqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
        }

        private static decimal GetDecimal(MySqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal) ? 0 : reader.GetDecimal(ordinal);
        }

        private static DateTime GetDateTime(MySqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal) ? DateTime.MinValue : reader.GetDateTime(ordinal);
        }

        private static bool GetBoolean(MySqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            return !reader.IsDBNull(ordinal) && reader.GetBoolean(ordinal);
        }

        private static string GenerateApplicationId()
        {
            return "BST-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 4).ToUpperInvariant();
        }

        private static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
                var builder = new StringBuilder();
                foreach (var item in bytes)
                {
                    builder.Append(item.ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}
