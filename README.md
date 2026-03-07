# 🚀 ASP.NET Core Professional Portfolio Application

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10.0-512BD4?style=for-the-badge&logo=.net)](https://docs.microsoft.com/aspnet/core)
[![Entity Framework](https://img.shields.io/badge/Entity_Framework-10.0-512BD4?style=for-the-badge&logo=.net)](https://docs.microsoft.com/ef/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-LocalDB-CC2927?style=for-the-badge&logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap)](https://getbootstrap.com/)

A **production-ready**, **fully-featured** ASP.NET Core MVC Portfolio Application with **modern UI/UX**, **admin panel**, **authentication**, **image uploads**, and **premium design**. Built following enterprise-level best practices with **Clean Architecture**, **Repository Pattern**, and **comprehensive error handling**.

---

## 🎯 **Why This Portfolio Stands Out**

✅ **Ready to Deploy** - Runs immediately after cloning, zero configuration  
✅ **Enterprise Architecture** - Repository Pattern, Unit of Work, Dependency Injection  
✅ **Fully Documented** - Complete setup, deployment, and customization guides  
✅ **Production-Grade** - Error handling, logging, security, performance optimization  
✅ **Modern Design** - Glassmorphism, animations, responsive, dark mode ready  
✅ **Admin Panel** - Full CRUD operations with validation and file uploads  
✅ **Security First** - Identity authentication, role-based authorization, HTTPS  

---

## ✨ **Features**

### 🎨 **Public Portfolio Frontend**
- 🌟 **Modern Premium Design** - Silicon Valley inspired with glassmorphism effects
- 📱 **Fully Responsive** - Perfect on mobile, tablet, and desktop
- 🌓 **Dark/Light Mode** - User preference with persistent storage
- ✨ **Smooth Animations** - AOS.js animations throughout the site
- 📊 **Animated Counters** - Professional statistics with counting animations
- 🎯 **Project Filtering** - Dynamic category filtering with smooth transitions
- 📈 **Skill Progress Bars** - Animated skill level indicators by category
- 🔗 **Social Integration** - GitHub, LinkedIn, and social media links
- 🚀 **Fast Loading** - Optimized images, compressed responses, caching
- 🎨 **Smooth Scrolling** - Professional navigation experience
- 📧 **Contact Section** - Direct communication options

### 🔐 **Secure Admin Panel**
- 🔒 **Authentication** - ASP.NET Core Identity with secure login
- 👤 **Role-based Authorization** - Admin-only access to management panel
- 📊 **Dashboard** - Statistics and overview of portfolio content
- 👨‍💼 **Profile Management** - Edit personal info, social links, upload CV
- 💼 **Projects Management** - CRUD operations with image uploads (multiple)
- 🎓 **Skills Management** - Categorized skills with percentage levels
- 🏆 **Certificates Management** - Professional certifications with images
- 🎓 **Education Management** - Academic timeline management
- 📁 **File Upload System** - Secure image and document uploads
- ✅ **Form Validation** - Client and server-side validation
- 🎨 **SweetAlert Notifications** - Beautiful success/error messages
- 📋 **Data Tables** - Sortable, searchable data grids

### 🏗️ **Technical Excellence**
- 🏛️ **Clean Architecture** - Separation of concerns, maintainable code
- 🔄 **Repository Pattern** - Abstraction over data access
- 🔗 **Unit of Work** - Transaction management and consistency
- 💉 **Dependency Injection** - Loosely coupled components
- 📝 **Entity Framework Core** - Code-first migrations, LINQ queries
- 🔐 **Security** - HTTPS, HSTS, secure cookies, password hashing
- 📊 **Logging** - Serilog with file and console logging
- ⚡ **Performance** - Response compression, memory caching, retry policies
- 🎯 **Error Handling** - Global exception handling, custom error pages
- 🌍 **SEO Ready** - Meta tags, Open Graph, structured data
- 🔄 **Database Seeding** - Automatic sample data on first run
- 📦 **Migration Ready** - EF Core migrations for schema changes

---

## 🛠 **Technology Stack**

| Category | Technology |
|----------|-----------|
| **Framework** | ASP.NET Core MVC 10.0 |
| **ORM** | Entity Framework Core 10.0 |
| **Database** | SQL Server / LocalDB |
| **Authentication** | ASP.NET Core Identity |
| **Frontend** | Bootstrap 5.3, HTML5, CSS3, JavaScript |
| **Icons** | Bootstrap Icons |
| **Animations** | AOS.js (Animate On Scroll) |
| **Typing Effect** | Typed.js |
| **Notifications** | SweetAlert2 |
| **Logging** | Serilog |
| **Design Pattern** | Repository + Unit of Work |

---

## 📋 **Prerequisites**

Before running this project, ensure you have:

1. **.NET 10 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/10.0)
   ```bash
   dotnet --version  # Should show 10.x.x
   ```

2. **SQL Server LocalDB** (Included with Visual Studio) OR **SQL Server**
   ```bash
   sqllocaldb info  # Verify LocalDB installation
   ```

3. **IDE** (Choose one):
   - Visual Studio 2022 (Community or higher)
   - Visual Studio Code with C# extension
   - JetBrains Rider

4. **Git** (Optional, for cloning)

---

## 🚀 **Quick Start (3 Steps)**

### **Step 1: Clone or Download**
```bash
# Clone repository
git clone <your-repo-url>
cd yousssef

# OR download ZIP and extract
```

### **Step 2: Restore Dependencies**
```bash
dotnet restore
```

### **Step 3: Run**
```bash
dotnet run
```

**That's it!** 🎉 The application will:
- ✅ Automatically create the database
- ✅ Run all migrations
- ✅ Seed admin user and sample data
- ✅ Start the web server

---

## 🌐 **Access the Application**

### **Public Portfolio**
- **HTTP**: http://localhost:5098
- **HTTPS**: https://localhost:7223

### **Admin Panel** 🔐
- **URL**: http://localhost:5098/Admin/Dashboard
- **Credentials**: See `SETUP_GUIDE.md` for initial setup

> ⚠️ **SECURITY**: Default credentials are set during first database seeding. Change the admin password immediately after first login!

---

## 📁 **Project Structure**

```
yousssef/
├── 📂 Areas/
│   └── Admin/                    # Admin panel area
│       ├── Controllers/          # Admin controllers
│       │   ├── DashboardController.cs
│       │   ├── ProfileController.cs
│       │   ├── ProjectsController.cs
│       │   ├── SkillsController.cs
│       │   ├── CertificatesController.cs
│       │   └── EducationController.cs
│       └── Views/                # Admin views
│           ├── Shared/
│           ├── Dashboard/
│           ├── Profile/
│           ├── Projects/
│           ├── Skills/
│           ├── Certificates/
│           └── Education/
│
├── 📂 Controllers/               # Public controllers
│   ├── HomeController.cs
│   └── AccountController.cs
│
├── 📂 Data/                      # Database context & configuration
│   ├── ApplicationDbContext.cs
│   ├── DbSeeder.cs
│   └── Migrations/
│
├── 📂 Models/                    # Domain models
│   ├── Profile.cs
│   ├── Project.cs
│   ├── ProjectImage.cs
│   ├── Skill.cs
│   ├── Certificate.cs
│   ├── Education.cs
│   ├── ApplicationUser.cs
│   └── ErrorViewModel.cs
│
├── 📂 ViewModels/                # View models
│   ├── HomeViewModel.cs
│   ├── DashboardViewModel.cs
│   ├── ProfileViewModel.cs
│   ├── ProjectViewModel.cs
│   └── LoginViewModel.cs
│
├── 📂 Repositories/              # Data access layer
│   ├── Interfaces/
│   │   ├── IRepository.cs
│   │   ├── IUnitOfWork.cs
│   │   ├── IProfileRepository.cs
│   │   ├── IProjectRepository.cs
│   │   ├── ISkillRepository.cs
│   │   ├── ICertificateRepository.cs
│   │   └── IEducationRepository.cs
│   └── Implementations/
│       ├── Repository.cs
│       ├── UnitOfWork.cs
│       ├── ProfileRepository.cs
│       ├── ProjectRepository.cs
│       ├── SkillRepository.cs
│       ├── CertificateRepository.cs
│       └── EducationRepository.cs
│
├── 📂 Services/                  # Application services
│   ├── Interfaces/
│   │   └── IFileUploadService.cs
│   └── Implementations/
│       └── FileUploadService.cs
│
├── 📂 Views/                     # Public views
│   ├── Home/
│   │   ├── Index.cshtml
│   │   ├── NotFound.cshtml
│   │   └── Error.cshtml
│   ├── Account/
│   │   ├── Login.cshtml
│   │   └── AccessDenied.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── Error.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
│
├── 📂 wwwroot/                   # Static files
│   ├── css/
│   │   ├── site.css              # Public site styles
│   │   ├── admin.css             # Admin panel styles
│   │   └── login.css             # Login page styles
│   ├── js/
│   │   ├── site.js               # Public site JavaScript
│   │   └── admin.js              # Admin panel JavaScript
│   ├── images/                   # Static images
│   ├── uploads/                  # User-uploaded files
│   │   ├── profiles/
│   │   ├── projects/
│   │   ├── certificates/
│   │   └── cv/
│   └── lib/                      # Third-party libraries
│
├── 📂 Properties/
│   └── launchSettings.json       # Development settings
│
├── 📂 logs/                      # Application logs
│
├── 📄 appsettings.json           # Configuration (all environments)
├── 📄 appsettings.Development.json
├── 📄 appsettings.Production.json
├── 📄 Program.cs                 # Application entry point
├── 📄 yousssef.csproj            # Project file
├── 📄 README.md                  # This file
├── 📄 SETUP_GUIDE.md             # Detailed setup instructions
├── 📄 DEPLOYMENT_GUIDE.md        # Production deployment guide
├── 📄 FEATURES.md                # Feature documentation
└── 📄 PROJECT_SUMMARY.md         # Project summary
```

---

## 🗄️ **Database Configuration**

### **Default Connection (LocalDB)**
The project uses SQL Server LocalDB by default (no setup required):

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PortfolioDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

### **Custom SQL Server**
To use a different SQL Server instance, update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=PortfolioDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=true"
  }
}
```

### **Database Migrations**
The app automatically handles migrations on startup. Manual commands:

```bash
# Create new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Reset database (delete and recreate)
dotnet ef database drop -f
dotnet run
```

---

## 🔐 **Admin Access**

The application creates a default admin account on first run during database seeding.

> ⚠️ **SECURITY CRITICAL**: 
> - Default credentials are set in `Data/DbSeeder.cs`
> - **Change the admin password immediately** after first login
> - Never use default credentials in production
> - Consider setting up custom credentials before deployment

**For initial setup instructions, see:** [SETUP_GUIDE.md](SETUP_GUIDE.md)

---

## 📝 **Seeded Sample Data**

The application seeds the following sample data on first run:

✅ **Admin User** - Fully configured admin account  
✅ **Sample Profile** - Personal information, bio, social links  
✅ **10 Sample Skills** - Backend, Frontend, Database, Cloud, DevOps  
✅ **3 Sample Projects** - E-Commerce, Task Management, Weather API  
✅ **1 Education Entry** - University degree information  
✅ **2 Certificates** - Microsoft Azure, AWS certifications  

---

## 🎨 **Customization**

### **Change Admin Password**
1. Login to admin panel: `/Admin/Dashboard`
2. Navigate to Profile → Change Password
3. Or edit `Data/DbSeeder.cs` before first run

### **Update Portfolio Content**
1. **Via Admin Panel** (Recommended): Login and edit through UI
2. **Via Code**: Edit seed data in `Data/DbSeeder.cs`

### **Change Theme Colors**
- **Public Site**: Edit `wwwroot/css/site.css`
- **Admin Panel**: Edit `wwwroot/css/admin.css`

### **Add New Features**
1. Create model in `Models/`
2. Add DbSet to `ApplicationDbContext.cs`
3. Create migration: `dotnet ef migrations add FeatureName`
4. Update `DbSeeder.cs` for initial data
5. Create repository in `Repositories/`
6. Create controller and views

---

## 🔧 **Development Commands**

```bash
# Restore dependencies
dotnet restore

# Build project
dotnet build

# Run in development mode
dotnet run --environment Development

# Run in production mode
dotnet run --environment Production

# Watch mode (auto-reload)
dotnet watch run

# Run tests
dotnet test

# Publish for deployment
dotnet publish -c Release -o ./publish

# Clean build artifacts
dotnet clean
```

---

## 📦 **Deployment**

This application can be deployed to:

- ✅ **Azure App Service** - Recommended for .NET apps
- ✅ **IIS** - Windows Server
- ✅ **Docker** - Containerized deployment
- ✅ **DigitalOcean / Linode** - Linux VPS
- ✅ **AWS Elastic Beanstalk** - Amazon cloud
- ✅ **Heroku** - Quick deployment

See **[DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md)** for step-by-step instructions.

---

## 🐛 **Troubleshooting**

### **Issue: Database connection failed**
```bash
# Ensure LocalDB is running
sqllocaldb start mssqllocaldb
```

### **Issue: Port already in use**
Edit `Properties/launchSettings.json` and change the port numbers.

### **Issue: Migration errors**
```bash
# Delete database and recreate
dotnet ef database drop -f
dotnet run
```

### **Issue: Admin login not working**
Check `logs/portfolio-[date].txt` for error details and verify database seeding completed.

---

## 📊 **Performance Optimizations**

✅ **Response Compression** - Gzip/Brotli enabled  
✅ **Memory Caching** - Frequently accessed data cached  
✅ **Database Retry Policy** - Automatic retry on transient failures  
✅ **Static File Caching** - Browser caching for CSS/JS/Images  
✅ **Async/Await** - All database operations async  
✅ **Lazy Loading Disabled** - Explicit eager loading for performance  
✅ **Connection Pooling** - SQL connection pooling enabled  

---

## 🔒 **Security Features**

✅ **HTTPS Enforcement** - Automatic redirect to HTTPS  
✅ **HSTS** - HTTP Strict Transport Security enabled  
✅ **Identity** - ASP.NET Core Identity with password hashing  
✅ **Role-based Authorization** - Admin-only access control  
✅ **Secure Cookies** - HttpOnly, Secure, SameSite cookies  
✅ **CSRF Protection** - Anti-forgery tokens on forms  
✅ **SQL Injection Protection** - Parameterized queries via EF Core  
✅ **XSS Protection** - Razor encoding by default  
✅ **Input Validation** - Data annotations + model validation  
✅ **Logging** - Comprehensive error and audit logging  

---

## 📚 **Documentation**

- 📖 **[SETUP_GUIDE.md](SETUP_GUIDE.md)** - Detailed setup and configuration
- 🚀 **[DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md)** - Production deployment
- ✨ **[FEATURES.md](FEATURES.md)** - Complete feature list
- 📋 **[PROJECT_SUMMARY.md](PROJECT_SUMMARY.md)** - Project overview
- ✅ **[SETUP_CHECKLIST.md](SETUP_CHECKLIST.md)** - Pre-deployment checklist

---

## 🤝 **Contributing**

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## 📄 **License**

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 🙏 **Acknowledgments**

- **ASP.NET Core Team** - For the amazing framework
- **Bootstrap Team** - For the responsive framework
- **Serilog Contributors** - For excellent logging
- **Community** - For inspiration and support

---

## 📞 **Support**

If you encounter any issues:

1. Check the **[SETUP_GUIDE.md](SETUP_GUIDE.md)**
2. Review logs in `logs/` folder
3. Ensure all prerequisites are installed
4. Try resetting the database
5. Open an issue on GitHub

---

## 🎉 **Ready to Launch!**

Your professional portfolio is now ready to showcase your work to the world!

### **Next Steps:**
1. ✅ Run `dotnet run` and verify everything works
2. 🎨 Customize content via Admin Panel
3. 📸 Upload your profile picture and project images
4. 📝 Update About section with your bio
5. 🚀 Deploy to production (see DEPLOYMENT_GUIDE.md)

### **Quick Links:**
- 🌐 **Portfolio**: http://localhost:5098
- 🔐 **Admin Panel**: http://localhost:5098/Admin/Dashboard
- 📖 **Setup Guide**: See SETUP_GUIDE.md for admin credentials

---

<div align="center">

**Built with ❤️ using ASP.NET Core 10 MVC**

⭐ Star this repo if you found it helpful!

</div>
│   └── DbSeeder.cs           # Database seeding
├── Models/                   # Domain models
├── ViewModels/              # View models for forms
├── Repositories/
│   ├── Interfaces/
│   └── Implementations/     # Repository pattern implementation
├── Services/
│   ├── Interfaces/
│   └── Implementations/     # File upload service
├── Views/                   # Main application views
├── wwwroot/
│   ├── css/                # Custom stylesheets
│   ├── js/                 # JavaScript files
│   ├── images/             # Static images
│   └── uploads/            # User uploaded files
├── appsettings.json
└── Program.cs
```

## 🎯 Usage Guide

### Accessing Admin Panel

1. Navigate to the home page
2. Click "Admin" link in the footer or go to `/Account/Login`
3. Login with the default credentials
4. You'll be redirected to the Admin Dashboard

### Managing Content

#### Profile
1. Go to Admin → Profile
2. Fill in your information
3. Upload profile image and CV
4. Add social media links
5. Click "Save Changes"

#### Projects
1. Go to Admin → Projects
2. Click "Add New Project"
3. Fill in project details
4. Upload project images (multiple allowed)
5. Add technologies (comma-separated)
6. Save the project

#### Skills
1. Go to Admin → Skills
2. Click "Add New Skill"
3. Enter skill name, category, and percentage
4. Set display order
5. Save

#### Certificates
1. Go to Admin → Certificates
2. Click "Add New Certificate"
3. Fill in certificate details
4. Upload certificate image
5. Add verification URL (optional)
6. Save

#### Education
1. Go to Admin → Education
2. Click "Add New Education"
3. Enter university, degree, GPA
4. Set start and end years
5. Add description
6. Save

## 🎨 Customization

### Changing Colors/Theme

Edit `wwwroot/css/site.css` and modify the CSS variables:

```css
:root {
    --primary-gradient: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    --secondary-gradient: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
    /* Add more customizations */
}
```

### Adding New Sections

1. Create model in `Models/`
2. Add DbSet to `ApplicationDbContext.cs`
3. Create repository interface and implementation
4. Update `UnitOfWork.cs`
5. Create controller and views
6. Run migration: `dotnet ef migrations add AddNewSection`
7. Update database: `dotnet ef database update`

## 🔒 Security

- **Password Requirements**: 8+ characters, uppercase, lowercase, digit, special character
- **Account Lockout**: 5 failed attempts, 15-minute lockout
- **Role-Based Access**: Admin-only access to management features
- **Anti-Forgery Tokens**: All forms protected
- **Input Validation**: Server-side and client-side validation
- **File Upload Validation**: Type and size restrictions

## 📊 Database Schema

The application uses the following main tables:

- `AspNetUsers` - User accounts (Identity)
- `AspNetRoles` - User roles
- `Profiles` - Profile information
- `Projects` - Portfolio projects
- `ProjectImages` - Project images (one-to-many)
- `Skills` - Technical skills
- `Certificates` - Professional certificates
- `Educations` - Academic background

## 🐛 Troubleshooting

### Database Connection Issues

If you encounter database connection issues:

1. Ensure SQL Server LocalDB is installed
2. Check connection string in `appsettings.json`
3. Delete existing database and migrations, then recreate:
   ```bash
   dotnet ef database drop
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

### Migration Issues

If Entity Framework migrations fail:

```bash
# Remove migrations folder
Remove-Item -Recurse Migrations

# Create fresh migration
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Port Already in Use

If ports 5000/5001 are in use, modify `Properties/launchSettings.json`:

```json
"applicationUrl": "https://localhost:7001;http://localhost:7000"
```

## 📝 Sample Data

The application comes with pre-seeded sample data including:
- Sample profile
- 3 example projects
- 10 skills across different categories
- 2 certificates
- 1 education record

You can modify or remove this in `Data/DbSeeder.cs`.

## 🚀 Deployment

### Publishing for Production

```bash
dotnet publish -c Release -o ./publish
```

### Azure Deployment

1. Create Azure Web App
2. Configure connection string in Azure Portal
3. Deploy using Visual Studio or Azure CLI
4. Update appsettings for production

### IIS Deployment

1. Publish the application
2. Install ASP.NET Core Hosting Bundle on IIS server
3. Create IIS application
4. Configure connection string
5. Set appropriate permissions for uploads folder

## 📄 License

This project is open source and available for personal and commercial use.

## 👨‍💻 Author

Built with ❤️ using ASP.NET Core MVC

## 🙏 Acknowledgments

- Bootstrap team for the amazing UI framework
- AOS.js for smooth animations
- Typed.js for typing effects
- SweetAlert2 for beautiful alerts
- ASP.NET Core team for the robust framework

## 📞 Support

For issues and questions:
1. Check the troubleshooting section
2. Review the code comments
3. Check ASP.NET Core documentation

---

**🌟 If you found this helpful, please star the repository!**
