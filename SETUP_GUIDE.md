# 🚀 ASP.NET Core MVC Portfolio - Complete Setup Guide

## 📋 Prerequisites

Before running this project, ensure you have:

1. **.NET 10 SDK** installed
   ```bash
   dotnet --version
   ```

2. **SQL Server LocalDB** or **SQL Server** installed
   - LocalDB comes with Visual Studio
   - Verify: `sqllocaldb info`

3. **Git** (if cloning from repository)

---

## 🔧 Quick Start (3 Simple Steps)

### **Step 1: Clone or Download**
```bash
git clone <repository-url>
cd yousssef
```

### **Step 2: Restore Dependencies**
```bash
dotnet restore
```

### **Step 3: Run the Application**
```bash
dotnet run
```

**That's it!** 🎉 The application will:
- ✅ Automatically create the database
- ✅ Run all migrations
- ✅ Seed initial data (Admin user + sample portfolio data)
- ✅ Start the web server

---

## 🌐 Access the Application

### **Public Portfolio**
- **HTTP**: http://localhost:5098
- **HTTPS**: https://localhost:7223

### **Admin Panel**
- **URL**: http://localhost:5098/Admin/Dashboard

---

## 🔐 Admin Account Setup

The application automatically creates an admin account on first database seeding:

- **Email**: `admin@portfolio.com`
- **Default Password**: Set in `Data/DbSeeder.cs`

### ⚠️ **CRITICAL SECURITY STEPS:**

1. **Immediately after first login**, change the admin password:
   - Login → Profile → Change Password

2. **Before production deployment**, update the default credentials in `Data/DbSeeder.cs`:
   ```csharp
   var adminEmail = "your-secure-email@domain.com";
   var result = await userManager.CreateAsync(adminUser, "YourSecurePassword@123");
   ```

3. **Never commit real passwords** to version control

4. **Use environment variables** for production credentials

> 🔒 **Best Practice**: Delete or modify `DbSeeder.cs` after initial setup to prevent re-creation of default accounts.

---

## 📦 Database Configuration

### **Default Connection (LocalDB)**
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PortfolioDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

### **Custom SQL Server**
Edit `appsettings.json` and update the connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=PortfolioDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=true"
  }
}
```

---

## 🗄️ Database Migrations

The application automatically handles migrations on startup. If you need to run them manually:

### **Create New Migration**
```bash
dotnet ef migrations add MigrationName
```

### **Update Database**
```bash
dotnet ef database update
```

### **Remove Last Migration**
```bash
dotnet ef migrations remove
```

### **Reset Database** (Delete and recreate)
```bash
dotnet ef database drop -f
dotnet run
```

---

## 🏗️ Project Structure

```
yousssef/
├── Areas/
│   └── Admin/              # Admin panel controllers & views
│       ├── Controllers/    # Dashboard, Profile, Projects, Skills, etc.
│       └── Views/          # Admin UI
├── Controllers/            # Public controllers (Home, Account)
├── Data/                   # DbContext, DbSeeder, Migrations
├── Models/                 # Domain models (Profile, Project, Skill, etc.)
├── ViewModels/             # ViewModels for complex views
├── Repositories/           # Repository pattern implementation
│   ├── Interfaces/         # IRepository, IUnitOfWork
│   └── Implementations/    # Concrete implementations
├── Services/               # Application services (FileUpload, etc.)
│   ├── Interfaces/
│   └── Implementations/
├── Views/                  # Public views (Home, Account)
│   ├── Shared/             # Layouts, partials
│   └── Home/               # Index, Error, NotFound
├── wwwroot/                # Static files
│   ├── css/                # Stylesheets
│   ├── js/                 # JavaScript files
│   ├── images/             # Images
│   └── uploads/            # User-uploaded files
├── appsettings.json        # Main configuration
├── Program.cs              # Application entry point
└── README.md               # Project documentation
```

---

## 🎨 Features Included

### **Public Portfolio**
✅ Responsive design (Mobile, Tablet, Desktop)  
✅ Hero section with profile information  
✅ Projects showcase with filtering  
✅ Skills with animated progress bars  
✅ Certificates & Awards section  
✅ Education timeline  
✅ Social links (GitHub, LinkedIn, etc.)  
✅ Dark/Light mode toggle (optional)  
✅ Smooth scrolling & animations  
✅ SEO optimized  

### **Admin Panel** 🔐
✅ Secure login with Identity  
✅ Dashboard with statistics  
✅ Profile management (CRUD)  
✅ Projects management (CRUD + Image upload)  
✅ Skills management (CRUD)  
✅ Certificates management (CRUD)  
✅ Education management (CRUD)  
✅ Image upload system  
✅ Form validation  
✅ Toast notifications (SweetAlert)  

### **Technical Features**
✅ ASP.NET Core 10 MVC  
✅ Entity Framework Core 10  
✅ SQL Server / LocalDB  
✅ Repository Pattern + Unit of Work  
✅ Identity Authentication  
✅ Role-based Authorization  
✅ Serilog Logging  
✅ Data seeding  
✅ Migration support  
✅ Error handling (Development & Production)  
✅ Custom 404 page  
✅ HTTPS enforcement  
✅ Session management  
✅ Response compression  
✅ Memory caching  

---

## 🛠️ Development Workflow

### **1. Install Dependencies**
```bash
dotnet restore
```

### **2. Build Project**
```bash
dotnet build
```

### **3. Run in Development Mode**
```bash
dotnet run --environment Development
```

### **4. Run in Production Mode**
```bash
dotnet run --environment Production
```

### **5. Watch Mode** (Auto-reload)
```bash
dotnet watch run
```

### **6. Publish for Deployment**
```bash
dotnet publish -c Release -o ./publish
```

---

## 🐛 Troubleshooting

### **Issue: Database connection failed**
**Solution**: Ensure SQL Server LocalDB is running:
```bash
sqllocaldb start mssqllocaldb
```

### **Issue: Port already in use**
**Solution**: Change ports in `Properties/launchSettings.json`:
```json
"applicationUrl": "https://localhost:NEW_PORT;http://localhost:NEW_PORT"
```

### **Issue: Migration errors**
**Solution**: Delete database and restart:
```bash
dotnet ef database drop -f
dotnet run
```

### **Issue: Admin login not working**
**Solution**: Check logs in `logs/` folder and verify database seeding completed.

---

## 📝 Customization Guide

### **Change Admin Password**
1. Login to admin panel
2. Or update `Data/DbSeeder.cs` before first run:
```csharp
await userManager.CreateAsync(adminUser, "YourNewPassword@123");
```

### **Change Portfolio Content**
Edit the seed data in `Data/DbSeeder.cs` or use the Admin Panel.

### **Change Theme Colors**
Edit `wwwroot/css/site.css` and `wwwroot/css/admin.css`.

### **Add New Features**
1. Create models in `Models/`
2. Add DbSet to `ApplicationDbContext`
3. Create migration: `dotnet ef migrations add FeatureName`
4. Update `DbSeeder` for initial data
5. Create repositories in `Repositories/`
6. Create controllers and views

---

## 🔒 Security Best Practices

✅ **Change default admin password immediately**  
✅ **Use HTTPS in production**  
✅ **Never commit connection strings with passwords to Git**  
✅ **Use environment variables for sensitive data**  
✅ **Enable HSTS in production**  
✅ **Implement rate limiting for login attempts**  
✅ **Regularly update NuGet packages**  
✅ **Review and audit logs regularly**  

---

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Bootstrap 5 Documentation](https://getbootstrap.com/docs/5.3)
- [Serilog Documentation](https://serilog.net)

---

## 🤝 Support

If you encounter any issues:
1. Check the `logs/` folder for error details
2. Review this setup guide
3. Ensure all prerequisites are installed
4. Try deleting the database and restarting

---

## 📄 License

This project is licensed under the MIT License.

---

## 🎉 You're All Set!

Your portfolio is now running! Visit:
- **Portfolio**: http://localhost:5098
- **Admin Panel**: http://localhost:5098/Admin/Dashboard

Enjoy building your professional portfolio! 🚀
