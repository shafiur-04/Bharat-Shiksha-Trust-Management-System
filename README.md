# Bharat Shiksha Trust Management System

A comprehensive ASP.NET MVC application designed to manage scholarship applications, donations, and student support across India.

## 🌐 Live Project

Visit the live application: **[https://bharatshikshatrust.runasp.net/](https://bharatshikshatrust.runasp.net/)**

---

## 📋 Project Overview

Bharat Shiksha Trust Management System is an educational scholarship portal that empowers deserving Indian students by providing:
- **Scholarship Applications**: Students can apply for various scholarship schemes
- **Application Tracking**: Real-time tracking of scholarship applications
- **Donation Management**: Donors can contribute to education support funds
- **Admin Dashboard**: Comprehensive management interface for scholarship and student data
- **Pan-India Reach**: Support for all Indian states and districts

---

## ✨ Features

### For Students
- **Apply for Scholarships**: Easy-to-use application form with 20+ scholarship options
- **Track Applications**: Real-time status tracking with application ID and mobile number
- **Multiple Scholarships**: Support for:
  - Graduation scholarships
  - Post-graduation scholarships
  - UPSC preparation support
  - Study abroad assistance
  - Merit-based scholarships
  - Technical education grants
  - Financial aid programs

### For Donors
- **Record Donations**: Simple donation form with multiple payment methods
- **View Impact**: See total donations and students helped
- **Donation Options**:
  - UPI
  - Net Banking
  - Credit/Debit Card
  - Cheque
  - Cash

### For Administrators
- **Dashboard**: Key metrics and statistics
- **Student Management**: View, approve, or reject applications
- **Scholarship Management**: Create and manage scholarship schemes
- **Donor Management**: Track donors and donations
- **Team Management**: Manage team members
- **Admin Controls**: Secure login system with password protection

### Application Features
- **State & District Selection**: Dynamic dropdowns for all Indian states and districts
- **Document Management**: Support for:
  - Aadhaar Card
  - Income Certificate
  - Caste Certificate
  - Marksheet
  - Bonafide Certificate
  - Passport (for abroad studies)
  - Passport Size Photo
- **Form Validation**: Client-side and server-side validation
- **Responsive Design**: Mobile-friendly interface
- **Dark Mode**: Theme toggle for user preference

---

## 🛠️ Technology Stack

- **Framework**: ASP.NET MVC 5
- **.NET Version**: .NET Framework 4.8
- **Language**: C#
- **Database**: MySQL 5.7+
- **Frontend**: 
  - HTML5
  - CSS
  - JavaScript 
  - Bootstrap Icons
- **ORM**: Direct MySQL queries with parameterized commands
- **Hosting**: MonsterASP (Free Tier)

---

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2015 or later (Community Edition supported)
- .NET Framework 4.8
- MySQL 5.7 or later
- IIS (Internet Information Services)

### Local Installation

1. **Clone the Repository**
   ```bash
   git clone https://github.com/shafiur-04/Bharat-Shiksha-Trust-Management-System.git
   cd "create-a-complete-enterprise-level-asp"
   ```

2. **Open in Visual Studio**
   - Open `BharatShikshaTrustManagementSystem.sln`
   - Build the solution (Ctrl+Shift+B)

3. **Configure Database Connection**
   - Edit `Web.config`:
   ```xml
   <connectionStrings>
     <add name="MySqlConnection"
          connectionString="server=localhost;port=3306;database=bharat_shiksha_trust_db;uid=root;pwd=your_password;Connection Timeout=5;SslMode=None;CharSet=utf8mb4;"
          providerName="MySql.Data.MySqlClient" />
   </connectionStrings>
   ```

4. **Setup Database**
   - Create MySQL database (or run the automatic initializer on first app start)
   - Import `Database/bharat_shiksha_trust_db.sql` into your database
   - Or run: `Database/RESTORE_DATABASE.bat` (requires MySQL in PATH)

5. **Run the Application**
   - Press F5 to start debugging
   - Application will open at `http://localhost:port/`
   - Default Admin Login: `admin` / `admin123`

---

## 📦 Deployment on MonsterASP

### Prerequisites
- MonsterASP account (Free Tier)
- Hosting configuration: .NET Framework 4.8, MySQL database
- FTP or Web Deploy access

### Steps

1. **Prepare Application**
   - Build solution in Release mode
   - Update `Web.config` with MonsterASP database credentials:
   ```xml
   <connectionStrings>
     <add name="MySqlConnection"
          connectionString="server=db51338.databaseasp.net;port=3306;database=db51338;uid=db51338;pwd=your_db_password;Connection Timeout=5;SslMode=None;CharSet=utf8mb4;"
          providerName="MySql.Data.MySqlClient" />
   </connectionStrings>
   ```

2. **Publish Application**
   - In Visual Studio: Right-click project → Publish
   - Select Web Deploy or FTP target
   - Enter MonsterASP hosting credentials
   - Configure to publish to `/wwwroot`

3. **Setup Database**
   - Login to MonsterASP control panel
   - Navigate to WebMySQL/phpMyAdmin
   - Create database if not exists
   - Import `Database/bharat_shiksha_trust_db.sql`
   - Or copy/paste entire SQL file into query window and execute

4. **Verify Deployment**
   - Visit your domain (e.g., `https://bharatshikshatrust.runasp.net/`)
   - Test application functionality
   - Verify admin login works

---

## 📁 Project Structure

```
BharatShikshaTrustManagementSystem/
├── App_Data/
│   └── Uploads/              # User uploaded files
├── Content/
│   ├── images/               # Static images
│   └── site.css              # Styling
├── Controllers/
│   ├── HomeController.cs
│   ├── ApplicationController.cs
│   ├── AdminController.cs
│   ├── ScholarshipController.cs
│   └── DonationController.cs
├── Data/
│   ├── DatabaseInitializer.cs
│   ├── DbConnectionFactory.cs
│   └── TrustRepository.cs
├── Database/
│   ├── bharat_shiksha_trust_db.sql
│   └── RESTORE_DATABASE.bat
├── Models/
│   └── TrustModels.cs
├── Scripts/
│   └── site.js               # Client-side logic & state/district data
├── Views/
│   ├── Home/
│   ├── Application/
│   ├── Admin/
│   ├── Scholarship/
│   ├── Donation/
│   └── Shared/
├── Filters/
│   └── AdminAuthorizeAttribute.cs
├── Web.config
└── Global.asax
```

---

## 🔐 Admin Access

### Default Credentials
- **Username**: `admin`
- **Password**: `admin123`

### Admin Dashboard Features
- View application statistics
- Approve/Reject student applications
- Manage scholarship schemes
- Track donations
- View team members
- Download data

⚠️ **Important**: Change default admin password immediately after first login

---

## 📝 Database Schema

### Key Tables
- **admins**: Admin user accounts
- **scholarships**: Available scholarship schemes (20+ options)
- **students**: Student application records
- **donors**: Donor information
- **donations**: Donation records (₹8,75,000+ in test data)
- **team_members**: Project team details
- **contact_messages**: Contact form submissions

### Sample Data Included
- 20 Scholarships across 8 categories
- 8 Donors with sample donations
- 7 Sample student applications
- 5 Team members

---

## 🌟 Key Features in Detail

### State & District Management
- 28 Indian states with complete district listings
- Dynamic dropdown selection
- State-based scholarship eligibility filtering

### Application Tracking System
- Unique application IDs for each student
- Real-time status updates (Pending/Approved/Rejected)
- Mobile number verification for privacy

### Admin Remarks & Comments
- Admins can add remarks to applications
- Tracking of approval/rejection reasons
- Audit trail for all changes

### Responsive Design
- Works on desktop, tablet, and mobile
- Dark mode toggle
- Accessible form design
- Bootstrap 5.3 framework

---

## 🐛 Known Limitations (Free Tier)

- MonsterASP Free Tier has file upload limits (5 MB per file)
- Limited to 1 database connection at a time
- Email functionality may be restricted
- 256 MB RAM and 5120 MB disk limit
- Uptime may vary compared to paid hosting

---

## 📧 Contact & Support

- **Organization**: Bharat Shiksha Trust
- **Email**: seva@bharatshiksha.org
- **Phone**: +91 98765 43210
- **Address**: 24, Vidya Marg, Kolhapur, Maharashtra - 416003, India
- **GitHub**: [shafiur-04/Bharat-Shiksha-Trust-Management-System](https://github.com/shafiur-04/Bharat-Shiksha-Trust-Management-System)

---

## 🤝 Contributing

Contributions are welcome! Please feel free to submit pull requests or open issues for bugs and feature requests.

---

## 📄 License

This project is created for educational purposes as part of an enterprise-level ASP.NET development project.

---

## 🎓 Technologies & Skills Demonstrated

✅ ASP.NET MVC 5 Architecture  
✅ MySQL Database Design & Optimization  
✅ Entity-Database Mapping  
✅ Form Validation (Client & Server-side)  
✅ Authentication & Authorization  
✅ File Upload Management  
✅ Responsive Web Design  
✅ Bootstrap Framework  
✅ JavaScript  
✅ Web Hosting & Deployment  
✅ Database Backup & Recovery  
✅ Admin Dashboard Development  

---

## 🚀 Future Enhancements

- Email notifications for application status
- SMS alerts for donors
- Advanced reporting & analytics
- Mobile app (native iOS/Android)
- Payment gateway integration for online donations
- Document verification system
- Scholarship recommendation engine
- Multi-language support

---

## ✨ Acknowledgments

Special thanks to:
- MonsterASP for free hosting
- Bootstrap for responsive design framework
- MySQL for reliable database

---

**Last Updated**: May 7, 2026  
**Version**: 1.0  
**Status**: Live & Operational ✅

---

*"Education is the lamp that lights both a family and a nation."*  
**~ Bharat Shiksha Trust**
