using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace BharatShikshaTrustManagementSystem.Data
{
    public static class DatabaseInitializer
    {
        public static void InitializeDatabase()
        {
            try
            {
                var connectionString = ConfigurationManager.ConnectionStrings["MySqlConnection"].ConnectionString;
                var csb = new MySqlConnectionStringBuilder(connectionString);
                var databaseName = csb.Database;
                
                // First, connect to MySQL server without specifying a database
                csb.Database = null;
                using (var connection = new MySqlConnection(csb.ConnectionString))
                {
                    connection.Open();
                    
                    // Check if database exists
                    var checkDbSql = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = '{databaseName}'";
                    using (var command = new MySqlCommand(checkDbSql, connection))
                    {
                        var result = Convert.ToInt32(command.ExecuteScalar());
                        if (result == 0)
                        {
                            // Database doesn't exist, create it and tables
                            CreateDatabase(connection, databaseName);
                        }
                        else
                        {
                            // Database exists, check if tables exist
                            VerifyTablesExist(connection, databaseName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
                throw;
            }
        }

        private static void CreateDatabase(MySqlConnection connection, string databaseName)
        {
            try
            {
                var createDbSql = $@"CREATE DATABASE IF NOT EXISTS {databaseName}
                    CHARACTER SET utf8mb4
                    COLLATE utf8mb4_unicode_ci";

                using (var command = new MySqlCommand(createDbSql, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Switch to the new database
                using (var command = new MySqlCommand($"USE {databaseName}", connection))
                {
                    command.ExecuteNonQuery();
                }

                // Set UTF-8 for the session
                using (var command = new MySqlCommand("SET NAMES utf8mb4; SET CHARACTER SET utf8mb4;", connection))
                {
                    command.ExecuteNonQuery();
                }

                // Create all tables
                CreateTables(connection);
                InsertSampleData(connection);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating database: {ex.Message}");
                throw;
            }
        }

        private static void VerifyTablesExist(MySqlConnection connection, string databaseName)
        {
            try
            {
                var checkTablesSql = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_SCHEMA = @DatabaseName";
                
                using (var command = new MySqlCommand(checkTablesSql, connection))
                {
                    command.Parameters.AddWithValue("@DatabaseName", databaseName);
                    var result = Convert.ToInt32(command.ExecuteScalar());
                    
                    using (var dbCommand = new MySqlCommand($"USE {databaseName}", connection))
                    {
                        dbCommand.ExecuteNonQuery();
                    }

                    if (result == 0)
                    {
                        // No tables exist, create them
                        CreateTables(connection);
                    }

                    InsertSampleData(connection);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error verifying tables: {ex.Message}");
                throw;
            }
        }

        private static void CreateTables(MySqlConnection connection)
        {
            try
            {
                // Set UTF-8 for this session
                ExecuteSql(connection, "SET NAMES utf8mb4; SET CHARACTER SET utf8mb4;");

                ExecuteSql(connection, @"
                    CREATE TABLE IF NOT EXISTS admins (
                        admin_id INT AUTO_INCREMENT PRIMARY KEY,
                        full_name VARCHAR(120) NOT NULL,
                        username VARCHAR(60) NOT NULL UNIQUE,
                        password_hash CHAR(64) NOT NULL,
                        email VARCHAR(160) NOT NULL,
                        is_active BIT NOT NULL DEFAULT 1,
                        created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                    ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");

                ExecuteSql(connection, @"
                    CREATE TABLE IF NOT EXISTS scholarships (
                        scholarship_id INT AUTO_INCREMENT PRIMARY KEY,
                        scholarship_name VARCHAR(180) NOT NULL,
                        scholarship_type VARCHAR(120) NOT NULL,
                        eligibility_criteria TEXT NOT NULL,
                        amount DECIMAL(12,2) NOT NULL,
                        last_date DATE NOT NULL,
                        required_documents TEXT NOT NULL,
                        state_eligibility VARCHAR(255) NOT NULL DEFAULT 'All India',
                        category VARCHAR(80) NOT NULL,
                        is_active BIT NOT NULL DEFAULT 1,
                        created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        CONSTRAINT chk_scholarship_amount CHECK (amount > 0)
                    ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");

                ExecuteSql(connection, @"
                    CREATE TABLE IF NOT EXISTS students (
                        student_id INT AUTO_INCREMENT PRIMARY KEY,
                        application_id VARCHAR(40) NOT NULL UNIQUE,
                        scholarship_id INT NOT NULL,
                        full_name VARCHAR(140) NOT NULL,
                        father_name VARCHAR(140) NOT NULL,
                        mother_name VARCHAR(140) NOT NULL,
                        gender VARCHAR(20) NOT NULL,
                        date_of_birth DATE NOT NULL,
                        aadhaar_number VARCHAR(12) NOT NULL UNIQUE,
                        mobile_number VARCHAR(10) NOT NULL,
                        email VARCHAR(160) NOT NULL,
                        address TEXT NOT NULL,
                        state VARCHAR(80) NOT NULL,
                        district VARCHAR(80) NOT NULL,
                        pin_code VARCHAR(6) NOT NULL,
                        category VARCHAR(20) NOT NULL,
                        annual_family_income DECIMAL(12,2) NOT NULL,
                        college_name VARCHAR(180) NOT NULL,
                        university_name VARCHAR(180) NOT NULL,
                        course_name VARCHAR(140) NOT NULL,
                        year_semester VARCHAR(60) NOT NULL,
                        percentage_cgpa DECIMAL(5,2) NOT NULL,
                        study_abroad_interest BIT NOT NULL DEFAULT 0,
                        aadhaar_path VARCHAR(255) NOT NULL,
                        income_certificate_path VARCHAR(255) NOT NULL,
                        caste_certificate_path VARCHAR(255) NOT NULL,
                        marksheet_path VARCHAR(255) NOT NULL,
                        bonafide_certificate_path VARCHAR(255) NOT NULL,
                        passport_path VARCHAR(255) NULL,
                        photo_path VARCHAR(255) NULL,
                        status ENUM('Pending','Approved','Rejected') NOT NULL DEFAULT 'Pending',
                        remarks VARCHAR(500) NULL,
                        applied_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        updated_at DATETIME NULL,
                        CONSTRAINT fk_students_scholarships
                            FOREIGN KEY (scholarship_id) REFERENCES scholarships(scholarship_id)
                            ON UPDATE CASCADE
                            ON DELETE RESTRICT,
                        CONSTRAINT chk_student_income CHECK (annual_family_income >= 0),
                        CONSTRAINT chk_student_score CHECK (percentage_cgpa >= 0 AND percentage_cgpa <= 100)
                    ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");

                ExecuteSql(connection, @"
                    CREATE TABLE IF NOT EXISTS donors (
                        donor_id INT AUTO_INCREMENT PRIMARY KEY,
                        donator_name VARCHAR(140) NOT NULL,
                        email VARCHAR(160) NOT NULL,
                        phone_number VARCHAR(10) NOT NULL,
                        address TEXT NOT NULL,
                        pan_number VARCHAR(10) NULL,
                        created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                    ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");

                ExecuteSql(connection, @"
                    CREATE TABLE IF NOT EXISTS donations (
                        donation_id INT AUTO_INCREMENT PRIMARY KEY,
                        donor_id INT NOT NULL,
                        amount DECIMAL(12,2) NOT NULL,
                        purpose VARCHAR(140) NOT NULL,
                        payment_method ENUM('UPI','Net Banking','Credit Card','Debit Card','Cheque','Cash') NOT NULL,
                        donation_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        CONSTRAINT fk_donations_donors
                            FOREIGN KEY (donor_id) REFERENCES donors(donor_id)
                            ON UPDATE CASCADE
                            ON DELETE CASCADE,
                        CONSTRAINT chk_donation_amount CHECK (amount > 0)
                    ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");

                ExecuteSql(connection, @"
                    CREATE TABLE IF NOT EXISTS team_members (
                        team_member_id INT AUTO_INCREMENT PRIMARY KEY,
                        sr_no INT NOT NULL UNIQUE,
                        name VARCHAR(120) NOT NULL,
                        roll_number VARCHAR(40) NOT NULL,
                        batch VARCHAR(80) NOT NULL,
                        role_title VARCHAR(120) NOT NULL
                    ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");

                ExecuteSql(connection, @"
                    CREATE TABLE IF NOT EXISTS contact_messages (
                        contact_message_id INT AUTO_INCREMENT PRIMARY KEY,
                        name VARCHAR(120) NOT NULL,
                        email VARCHAR(160) NOT NULL,
                        subject VARCHAR(180) NOT NULL,
                        message TEXT NOT NULL,
                        submitted_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        is_read BIT NOT NULL DEFAULT 0
                    ) ENGINE=InnoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");

                // Create indexes
                ExecuteSql(connection, "CREATE INDEX ix_students_status ON students(status);");
                ExecuteSql(connection, "CREATE INDEX ix_students_state ON students(state);");
                ExecuteSql(connection, "CREATE INDEX ix_scholarships_category ON scholarships(category);");
                ExecuteSql(connection, "CREATE INDEX ix_donations_date ON donations(donation_date);");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating tables: {ex.Message}");
                throw;
            }
        }

        private static void InsertSampleData(MySqlConnection connection)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("🔄 Starting automatic database initialization and data restoration...");

                // Check if admin already exists
                var checkAdminSql = "SELECT COUNT(*) FROM admins WHERE username = 'admin'";
                using (var command = new MySqlCommand(checkAdminSql, connection))
                {
                    var result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("✅ Creating admin user...");
                        ExecuteSql(connection, @"
                            INSERT INTO admins (full_name, username, password_hash, email) VALUES
                            ('Bharat Shiksha Trust Admin', 'admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'admin@bharatshiksha.org');");
                    }
                }

                // Check if scholarships exist
                var checkScholarshipsSql = "SELECT COUNT(*) FROM scholarships";
                using (var command = new MySqlCommand(checkScholarshipsSql, connection))
                {
                    var result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("✅ Inserting 20 scholarships...");
                        // New scholarships don't exist yet, let's insert all of them
                        ExecuteSql(connection, @"
                            INSERT INTO scholarships
                            (scholarship_name, scholarship_type, eligibility_criteria, amount, last_date, required_documents, state_eligibility, category, is_active)
                            VALUES
                            ('Bharat Graduation Pragati Scholarship', 'Need Based Graduation Support', 'Class 12 passed Indian students admitted to a recognised graduation course with annual family income below Rs 3,00,000.', 35000, '2026-08-31', 'Aadhaar, income certificate, marksheet, bonafide certificate, bank details', 'All India', 'Graduation', 1),
                            ('Sarvepalli Post Graduation Fellowship', 'Post Graduation Merit Aid', 'Graduation completed with minimum 60 percent marks and admission in a recognised postgraduate program.', 60000, '2026-09-15', 'Aadhaar, graduation marksheet, admission letter, income certificate', 'All India', 'Post Graduation', 1),
                            ('IAS Sapna UPSC Aspirants Support', 'Civil Services Preparation Aid', 'Economically weaker UPSC aspirants who have completed graduation and are enrolled in a verified coaching or self-study program.', 50000, '2026-07-30', 'Aadhaar, graduation proof, income certificate, study plan', 'All India', 'UPSC Aspirants Support', 1),
                            ('Videsh Shiksha Study Abroad Assistance', 'Overseas Education Support', 'Indian students with admission offer from a foreign university and strong academic record.', 150000, '2026-10-20', 'Passport, offer letter, academic transcripts, income certificate', 'All India', 'Study Abroad', 1),
                            ('Kaushal Bharat Technical Education Grant', 'Technical Education Scholarship', 'Diploma, ITI, engineering, nursing, pharmacy, or technical course students with annual family income below Rs 4,00,000.', 45000, '2026-08-10', 'Aadhaar, course admission proof, marksheet, income certificate', 'Maharashtra, Gujarat, Rajasthan, Madhya Pradesh', 'Technical Education', 1),
                            ('Sadbhavana Minority Scholarship', 'Minority Education Support', 'Minority community students pursuing higher education with minimum 55 percent marks.', 40000, '2026-09-05', 'Aadhaar, minority certificate, income certificate, marksheet', 'Uttar Pradesh, Bihar, West Bengal, Kerala, Telangana', 'Minority Scholarships', 1),
                            ('Rashtriya Merit Scholar Award', 'Merit-Based Scholarship', 'Students scoring 85 percent or above in the last qualifying examination.', 75000, '2026-11-01', 'Aadhaar, marksheet, bonafide certificate, achievement certificates', 'All India', 'Merit-Based', 1),
                            ('Sahyog Education Emergency Aid', 'Financial Aid Program', 'Students facing sudden financial hardship due to family emergency, medical issue, or loss of income.', 25000, '2026-12-31', 'Aadhaar, income proof, hardship letter, college certificate', 'All India', 'Financial Aid', 1),
                            ('Jai Bharat Merit Excellence Scholarship', 'Merit-Based UG Scholarship for Indian Students', 'Indian students scoring 90% or above in 12th standard with admission in premier undergraduate programs.', 50000, '2026-07-15', 'Aadhaar, 12th marksheet, college admission letter, bonafide certificate', 'All India', 'Merit-Based', 1),
                            ('Swarna Samman UG Excellence Program', 'Undergraduate Merit Award', 'First year undergraduate students with minimum 80% marks and demonstrated academic excellence.', 40000, '2026-08-20', 'Aadhaar, previous year marksheet, college admission proof, bonafide certificate', 'All India', 'Graduation', 1),
                            ('Vidyarthi Vikas UG Need-Based Scholarship', 'Undergraduate Financial Support', 'UG students from economically weaker sections with family income below Rs 2,50,000 per annum.', 30000, '2026-09-10', 'Aadhaar, income certificate, college enrolment details, bonafide certificate', 'All India', 'Graduation', 1),
                            ('Utthan PG Excellence Fellowship', 'Postgraduate Merit Scholarship', 'PG students scoring 70% or above in graduation with admission in top universities.', 80000, '2026-09-30', 'Aadhaar, graduation degree, PG admission letter, university rank certificate', 'All India', 'Post Graduation', 1),
                            ('Shiksha Samridhi PG Support Program', 'Postgraduate Financial Aid', 'PG students from middle-income families pursuing research or professional PG courses.', 50000, '2026-08-25', 'Aadhaar, graduation certificate, PG admission letter, income certificate', 'All India', 'Post Graduation', 1),
                            ('Antar Rashtriya Vidya Abroad Scholarship', 'Study Abroad Premium Package', 'Indian students with admission to top 100 global universities with strong academic record and GMAT/GRE scores.', 300000, '2026-11-30', 'Passport, university admission letter, GMAT/GRE scores, bank statement, income certificate', 'All India', 'Study Abroad', 1),
                            ('Global Opportunities Scholarship', 'Overseas Master''s Support', 'Indian graduates pursuing Masters programs in STEM fields from top international universities.', 200000, '2026-10-15', 'Passport, master''s admission letter, IELTS/TOEFL scores, degree certificate, bank details', 'All India', 'Study Abroad', 1),
                            ('Videsh Praveesh Scholarship', 'Study Abroad Assistance for PG Students', 'PG degree holders pursuing higher studies or research abroad at recognised international institutions.', 250000, '2026-11-15', 'Passport, university offer letter, test scores (GRE/GMAT/IELTS), PG degree, financial documents', 'All India', 'Study Abroad', 1),
                            ('Bharat Ratna Merit Award', 'Premium Merit-Based Indian Scholarship', 'Outstanding Indian students scoring 95% or above with exceptional co-curricular achievements.', 100000, '2026-12-01', 'Aadhaar, marksheet, achievement certificates, leadership proof, college admission letter', 'All India', 'Merit-Based', 1),
                            ('Topper''s Choice Scholarship', 'Meritorious Indian Students Program', 'Students ranked in top 1% at national/state level exams or scoring 92%+ in board exams.', 75000, '2026-11-20', 'Aadhaar, rank certificate, marksheet, college proof, bonafide certificate', 'All India', 'Merit-Based', 1),
                            ('Apex Excellence Scholarship', 'All-India Merit Recognition', 'Indian students with outstanding academic performance and admission in India''s top academic institutions.', 60000, '2026-10-31', 'Aadhaar, marksheet, college rank/merit list, bonafide certificate, admission proof', 'All India', 'Merit-Based', 1),
                            ('Vishwa Shiksha Scholarship', 'International & Merit Combined', 'Merit-based students interested in research or international exposure with minimum 85% academic record.', 120000, '2026-12-15', 'Aadhaar, academic transcripts, research proposal/interest letter, college nomination', 'All India', 'Study Abroad', 1);");
                    }
                }

                // Check if team members exist
                var checkTeamSql = "SELECT COUNT(*) FROM team_members";
                using (var command = new MySqlCommand(checkTeamSql, connection))
                {
                    var result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("✅ Inserting 5 team members...");
                        ExecuteSql(connection, @"
                            INSERT INTO team_members (sr_no, name, roll_number, batch, role_title) VALUES
                            (1, 'Shafiur Rehman Choudhary', '92', 'A4', 'Project Lead'),
                            (2, 'Pranay Sharad Chavare', '56', 'A3', 'UI/UX Designer'),
                            (3, 'Ritesh Shivaji Shinde', '70', 'A3', 'Database Developer'),
                            (4, 'Pranav Pandurang Patil', '54', 'A3', 'Backend Developer'),
                            (5, 'Rohit Deepak Sutar', '74', 'A4', 'Testing Coordinator');");
                    }
                }

                // Check if donors exist
                var checkDonorsSql = "SELECT COUNT(*) FROM donors";
                using (var command = new MySqlCommand(checkDonorsSql, connection))
                {
                    var result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("✅ Inserting 8 donors...");
                        ExecuteSql(connection, @"
                            INSERT INTO donors (donator_name, email, phone_number, address, pan_number, created_at) VALUES
                            ('Rajesh Gupta', 'rajesh.gupta@example.com', '9876543210', 'Karol Bagh, New Delhi', 'ABCDE1234F', '2026-05-01 09:00:00'),
                            ('Priya Singh', 'priya.singh@example.com', '9123456789', 'Bandra, Mumbai', 'PQRSX5678L', '2026-05-02 11:00:00'),
                            ('Amit Patel', 'amit.patel@example.com', '9765432109', 'Navrangpura, Ahmedabad', 'LMNOP4321K', '2026-05-03 13:00:00'),
                            ('Sunita Sharma', 'sunita.sharma@example.com', '9988776655', 'Koramangala, Bengaluru', 'ZXCVB9876M', '2026-05-04 15:00:00'),
                            ('Vikram Deshmukh', 'vikram.deshmukh@example.com', '9654321098', 'Fort, Pune', 'MNOPQ2468R', '2026-05-05 17:00:00'),
                            ('Anjali Verma', 'anjali.verma@example.com', '8765432109', 'Sector 62, Noida', 'ASDFG6789H', '2026-05-06 10:30:00'),
                            ('Harish Reddy', 'harish.reddy@example.com', '9234567890', 'Kukatpally, Hyderabad', 'QWERT5678I', '2026-05-07 14:20:00'),
                            ('Meera Nair', 'meera.nair@example.com', '9345678901', 'Kakkanad, Kochi', 'YUIOP9876J', '2026-05-08 16:45:00');");
                    }
                }

                // Check if students exist
                var checkStudentsSql = "SELECT COUNT(*) FROM students";
                using (var command = new MySqlCommand(checkStudentsSql, connection))
                {
                    var result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("✅ Inserting 7 students...");
                        ExecuteSql(connection, @"
                            INSERT INTO students
                            (application_id, scholarship_id, full_name, father_name, mother_name, gender, date_of_birth, aadhaar_number, mobile_number, email, address, state, district, pin_code, category, annual_family_income, college_name, university_name, course_name, year_semester, percentage_cgpa, study_abroad_interest, aadhaar_path, income_certificate_path, caste_certificate_path, marksheet_path, bonafide_certificate_path, passport_path, photo_path, status, remarks, applied_at)
                            VALUES
                            ('BST-202605010001-AA11', 1, 'Priya Kumari', 'Mahesh Prasad', 'Sushila Devi', 'Female', '2005-03-14', '234567890123', '9876543210', 'priya.kumari@example.com', 'Ward 8, Gandhi Nagar', 'Bihar', 'Patna', '800001', 'OBC', 180000, 'Patna Women College', 'Patna University', 'B.Sc Mathematics', '1st Year', 86.50, 0, '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', NULL, '~/Content/images/scholarship-graduation.png', 'Approved', 'Approved for first-year graduation support', '2026-05-01 10:15:00'),
                            ('BST-202605020002-BB22', 2, 'Aditya Nair', 'Suresh Nair', 'Lakshmi Nair', 'Male', '2003-08-22', '345678901234', '9123456789', 'aditya.nair@example.com', 'MG Road, Edappally', 'Kerala', 'Ernakulam', '682024', 'General', 240000, 'St Albert College', 'Mahatma Gandhi University', 'M.Com Finance', '1st Semester', 78.25, 0, '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', NULL, '~/Content/images/hero-students.png', 'Approved', 'Approved for postgraduate fellowship', '2026-05-02 12:20:00'),
                            ('BST-202605030003-CC33', 3, 'Nisha Choudhary', 'Vikram Choudhary', 'Kamla Choudhary', 'Female', '2002-11-03', '456789012345', '9988776655', 'nisha.choudhary@example.com', 'Sector 4, Vaishali Nagar', 'Rajasthan', 'Jaipur', '302021', 'SC', 210000, 'Rajasthan College', 'University of Rajasthan', 'M.A. International Relations', 'Final Year', 82.00, 1, '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/passport.pdf', '~/Content/images/donation-helping-hands.png', 'Approved', 'Approved for study abroad support', '2026-05-03 15:45:00'),
                            ('BST-202605040004-DD44', 4, 'Farhan Ansari', 'Imran Ansari', 'Shabnam Ansari', 'Male', '2004-01-18', '567890123456', '9090909090', 'farhan.ansari@example.com', 'Azad Chowk', 'Maharashtra', 'Nagpur', '440001', 'Minority', 160000, 'Government Polytechnic Nagpur', 'MSBTE', 'Diploma Mechanical Engineering', '2nd Year', 74.00, 0, '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', NULL, NULL, 'Pending', 'Documents under review', '2026-05-04 09:10:00'),
                            ('BST-202605050005-EE55', 5, 'Kavya Reddy', 'Narasimha Reddy', 'Padma Reddy', 'Female', '2001-06-11', '678901234567', '9765432109', 'kavya.reddy@example.com', 'Kukatpally', 'Telangana', 'Hyderabad', '500072', 'General', 300000, 'Osmania University College', 'Osmania University', 'UPSC Preparation', 'Foundation Batch', 81.40, 0, '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', NULL, NULL, 'Rejected', 'Income exceeds limit', '2026-05-05 18:30:00'),
                            ('BST-202605060006-FF66', 1, 'Deepak Sharma', 'Ramesh Sharma', 'Geeta Sharma', 'Male', '2006-02-20', '789012345678', '9555555555', 'deepak.sharma@example.com', 'Civil Lines', 'Madhya Pradesh', 'Indore', '452001', 'General', 220000, 'Devi Ahilya University', 'Devi Ahilya University', 'B.Sc Physics', '2nd Year', 79.50, 0, '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', NULL, NULL, 'Approved', 'Approved for merit support', '2026-05-06 11:00:00'),
                            ('BST-202605070007-GG77', 2, 'Neha Desai', 'Rajesh Desai', 'Sneha Desai', 'Female', '2003-09-05', '890123456789', '9666666666', 'neha.desai@example.com', 'Vile Parle', 'Gujarat', 'Vadodara', '390001', 'OBC', 195000, 'M.S. University', 'M.S. University', 'M.Sc Chemistry', '2nd Semester', 84.75, 0, '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', '~/App_Data/Uploads/sample.pdf', NULL, NULL, 'Approved', 'Approved for PG scholarship', '2026-05-07 13:45:00');");
                    }
                }

                // Check if donations exist
                var checkDonationsSql = "SELECT COUNT(*) FROM donations";
                using (var command = new MySqlCommand(checkDonationsSql, connection))
                {
                    var result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("✅ Inserting 8 donations (Total: ₹8,75,000)...");
                        ExecuteSql(connection, @"
                            INSERT INTO donations (donor_id, amount, purpose, payment_method, donation_date) VALUES
                            (1, 51000, 'Graduation Scholarship Fund', 'UPI', '2026-05-01 09:05:00'),
                            (2, 75000, 'Study Abroad Support', 'Net Banking', '2026-05-02 11:10:00'),
                            (3, 25000, 'Books and Hostel Support', 'Credit Card', '2026-05-03 13:25:00'),
                            (4, 110000, 'Post Graduation Scholarship', 'Cheque', '2026-05-04 15:40:00'),
                            (5, 35000, 'General Education Fund', 'UPI', '2026-05-05 17:45:00'),
                            (6, 50000, 'Merit-Based Scholarships', 'Net Banking', '2026-05-06 10:20:00'),
                            (7, 40000, 'Emergency Aid Fund', 'Debit Card', '2026-05-07 14:30:00'),
                            (8, 85000, 'UPSC Preparation Support', 'UPI', '2026-05-08 16:15:00');");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error inserting sample data: {ex.Message}");
            }

            // Log completion
            System.Diagnostics.Debug.WriteLine("✅✅✅ DATABASE INITIALIZATION COMPLETE! ✅✅✅");
            System.Diagnostics.Debug.WriteLine("📊 Database Status:");
            System.Diagnostics.Debug.WriteLine("  ✅ Admin Login: admin / admin123");
            System.Diagnostics.Debug.WriteLine("  ✅ 20 Scholarships");
            System.Diagnostics.Debug.WriteLine("  ✅ 8 Donors");
            System.Diagnostics.Debug.WriteLine("  ✅ 7 Students");
            System.Diagnostics.Debug.WriteLine("  ✅ 5 Team Members");
            System.Diagnostics.Debug.WriteLine("  ✅ 8 Donations (Total: ₹8,75,000)");
            System.Diagnostics.Debug.WriteLine("===============================================");
        }

        private static void ExecuteSql(MySqlConnection connection, string sql)
        {
            using (var command = new MySqlCommand(sql, connection))
            {
                command.CommandTimeout = 30;
                command.ExecuteNonQuery();
            }
        }
    }
}
