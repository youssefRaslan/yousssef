# ⚡ QUICKSTART - Get Running in 60 Seconds

## 🚀 3 Commands to Success

```bash
# 1️⃣ Restore dependencies
dotnet restore

# 2️⃣ Run the application
dotnet run

# 3️⃣ Open browser
# Navigate to: http://localhost:5098
```

## 🎯 That's It!

The application will **automatically**:
- ✅ Create the database
- ✅ Run migrations
- ✅ Seed sample data
- ✅ Create admin user
- ✅ Start the server

**No manual database setup required!**

---

## 🔑 Access Points

### **Public Portfolio**
```
🌐 http://localhost:5098
🔒 https://localhost:7223
```

### **Admin Panel** 🔐
```
URL: http://localhost:5098/Admin/Dashboard
```

> 🔒 **Admin Credentials**: Created automatically on first run. See logs or check `Data/DbSeeder.cs` for details.

---

## 🎨 What You Get (Out of the Box)

### **Sample Data Included:**
- ✅ **Admin User** - Pre-configured and ready to login
- ✅ **Sample Profile** - Personal info, bio, social links
- ✅ **3 Portfolio Projects** - E-Commerce, Task Manager, Weather API
- ✅ **10 Technical Skills** - C#, ASP.NET, React, SQL, Azure, etc.
- ✅ **2 Professional Certificates** - Microsoft Azure, AWS
- ✅ **1 Education Entry** - University degree example

### **Features Ready to Use:**
- ✅ **Public Homepage** - Beautiful, responsive portfolio
- ✅ **Admin Dashboard** - Full management panel
- ✅ **CRUD Operations** - All sections (Profile, Projects, Skills, etc.)
- ✅ **Image Upload** - Profile pics, project images, certificates
- ✅ **Authentication** - Secure login with Identity
- ✅ **Authorization** - Role-based admin access
- ✅ **Responsive Design** - Mobile, tablet, desktop
- ✅ **Error Handling** - Custom error pages
- ✅ **Logging** - Serilog file logging

---

## 🔥 First Steps After Running

### **1. Visit Homepage** 🏠
```
http://localhost:5098
```
- ✨ See your portfolio in action
- 📱 Test responsive design (resize browser)
- 🎨 Check animations and effects
- 🔗 Verify social links

### **2. Login to Admin** 🔐
```
http://localhost:5098/Admin/Dashboard
```
- 📊 View dashboard statistics
- 👤 Explore admin panel
- 🎯 Test navigation

### **3. Customize Your Content** ✏️
- **Profile**: Update name, bio, profile picture, CV
- **Projects**: Add your real projects with images
- **Skills**: Update skills and percentage levels
- **Certificates**: Add your certifications
- **Education**: Update your academic background

### **4. Upload Your Images** 📸
- Profile picture
- Project screenshots (multiple per project)
- Certificate images
- Resume/CV document

---

## ⚙️ Configuration (Optional)

### **Change Database Connection**
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=PortfolioDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=true"
  }
}
```

### **Change Application Port**
Edit `Properties/launchSettings.json`:
```json
{
  "applicationUrl": "https://localhost:YOUR_HTTPS_PORT;http://localhost:YOUR_HTTP_PORT"
}
```

### **Change Admin Password**
Option 1: Login and change via admin panel  
Option 2: Edit `Data/DbSeeder.cs` before first run:
```csharp
await userManager.CreateAsync(adminUser, "YourNewPassword@123");
```

---

## 🛠️ Additional Commands

### **Watch Mode** (Auto-reload on file changes)
```bash
dotnet watch run
```

### **Build Only** (No run)
```bash
dotnet build
```

### **Production Build**
```bash
dotnet publish -c Release -o ./publish
```

### **Database Commands**

#### Reset Database (Start fresh)
```bash
dotnet ef database drop -f
dotnet run
```

#### Create New Migration (After model changes)
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

#### View Applied Migrations
```bash
dotnet ef migrations list
```

---

## 🐛 Troubleshooting

### **Problem: Port already in use**
**Solution**: Change port in `Properties/launchSettings.json`

### **Problem: Database connection error**
**Solution**: Ensure SQL Server LocalDB is running:
```bash
sqllocaldb start mssqllocaldb
sqllocaldb info
```

### **Problem: Can't login to admin**
**Solution**: Check logs at `logs/portfolio-[date].txt` for error details

### **Problem: Build errors**
**Solution**: Restore NuGet packages:
```bash
dotnet restore
dotnet clean
dotnet build
```

### **Problem: Migrations not working**
**Solution**: Delete database and recreate:
```bash
dotnet ef database drop -f
dotnet run
```

---

## 📊 Verify Everything Works

### ✅ **Checklist:**
- [ ] Homepage loads at http://localhost:5098
- [ ] All sections visible (Hero, Projects, Skills, Certificates, Education)
- [ ] Admin panel accessible at `/Admin/Dashboard`
- [ ] Can login with admin credentials
- [ ] Dashboard shows statistics
- [ ] Can view all admin sections (Profile, Projects, Skills, etc.)
- [ ] Sample data is present
- [ ] Images load correctly
- [ ] No console errors (F12 in browser)
- [ ] Check logs in `logs/` folder - no errors

---

## 📚 Next Steps

### **📖 Read Documentation**
- **Full Setup Guide**: [SETUP_GUIDE.md](SETUP_GUIDE.md)
- **Deployment Guide**: [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md)
- **Feature List**: [FEATURES.md](FEATURES.md)
- **Complete README**: [README.md](README.md)

### **🎨 Customize**
1. Update all placeholder content with your real data
2. Upload your actual profile picture
3. Add your real projects with screenshots
4. Update skills to match your expertise
5. Add your certifications
6. Update education history

### **🚀 Deploy**
When ready, deploy to:
- Azure App Service (Recommended)
- IIS on Windows Server
- Docker Container
- DigitalOcean / Linode VPS
- AWS Elastic Beanstalk

See [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md) for instructions.

---

## 🎉 You're All Set!

### **Your Portfolio is Running!** 🚀

```
🌐 Public Site:  http://localhost:5098
🔐 Admin Panel:  http://localhost:5098/Admin/Dashboard
```

> 🔒 **Security**: Admin credentials are set during database seeding. Check `Data/DbSeeder.cs` for details and **change the password immediately** after first login.

### **What's Next?**
1. ✏️ Customize content via Admin Panel
2. 📸 Upload your images
3. 🎨 Optionally customize CSS in `wwwroot/css/`
4. 🚀 Deploy to production when ready

---

## 💡 Pro Tips

1. **Use HTTPS**: Navigate to `https://localhost:7223` for secure connection
2. **Check Logs**: Monitor `logs/` folder for any issues
3. **Backup Data**: Export data before making major changes
4. **Test Responsive**: Use browser DevTools (F12) to test mobile view
5. **SEO**: Update meta tags in `Views/Shared/_Layout.cshtml`

---

## 🆘 Need Help?

1. **Check Logs**: `logs/portfolio-[date].txt`
2. **Review Guides**: All documentation is in the repository
3. **Common Issues**: See troubleshooting section above
4. **Database Issues**: Try resetting database (see commands above)

---

<div align="center">

## 🌟 **Success!** 🌟

**Your professional portfolio is now running!**

Built with ❤️ using **ASP.NET Core 10 MVC**

⚡ Start showcasing your work today! ⚡

</div>

---

**📝 Quick Reference:**

| Command | Purpose |
|---------|---------|
| `dotnet run` | Start application |
| `dotnet watch run` | Start with auto-reload |
| `dotnet build` | Build project |
| `dotnet publish -c Release` | Create production build |
| `dotnet ef database drop -f` | Reset database |
| `dotnet ef migrations add Name` | Create migration |

---

**🔗 Important URLs:**

| Page | URL |
|------|-----|
| Homepage | http://localhost:5098 |
| Admin Dashboard | http://localhost:5098/Admin/Dashboard |
| Admin Login | http://localhost:5098/Account/Login |
| Projects | http://localhost:5098#projects |
| Skills | http://localhost:5098#skills |

---

Enjoy your new portfolio! 🎊
