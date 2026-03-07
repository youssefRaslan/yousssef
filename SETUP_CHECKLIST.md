# ✅ Portfolio Application - Setup Checklist

## Pre-Installation Requirements
- [ ] .NET 10 SDK installed
- [ ] Visual Studio 2022 (or VS Code with C# extension)
- [ ] SQL Server Express LocalDB (or SQL Server)
- [ ] Git (optional, for version control)

## Initial Setup Steps

### 1. Project Setup
- [ ] Open project in Visual Studio or VS Code
- [ ] Restore NuGet packages: `dotnet restore`
- [ ] Build project to verify: `dotnet build`

### 2. Database Configuration
- [ ] Review connection string in `appsettings.json`
- [ ] Create initial migration: `dotnet ef migrations add InitialCreate`
- [ ] Update database: `dotnet ef database update`
- [ ] Verify database created in SQL Server

### 3. Verify Folder Structure
- [ ] Check `wwwroot/uploads/profile` exists
- [ ] Check `wwwroot/uploads/projects` exists
- [ ] Check `wwwroot/uploads/certificates` exists
- [ ] Check `wwwroot/uploads/cv` exists
- [ ] Check `wwwroot/images` exists

### 4. First Run
- [ ] Run application: `dotnet run` or press F5
- [ ] Application opens in browser
- [ ] Home page loads successfully
- [ ] Navigation works
- [ ] Animations are working

### 5. Admin Panel Verification
- [ ] Navigate to `/Account/Login`
- [ ] Login with username: `admin` and password: `Admin@123456`
- [ ] Admin dashboard loads
- [ ] Sidebar navigation works
- [ ] All menu items accessible

### 6. Test Each Module

#### Profile
- [ ] Navigate to Profile section
- [ ] View existing profile
- [ ] Click Edit Profile
- [ ] Update profile information
- [ ] Upload profile image (test with a JPG/PNG)
- [ ] Upload CV (test with a PDF)
- [ ] Save changes
- [ ] Verify changes appear on frontend

#### Projects
- [ ] Navigate to Projects section
- [ ] View existing sample projects
- [ ] Click "Add New Project"
- [ ] Fill in project details
- [ ] Upload multiple project images
- [ ] Add technologies (comma-separated)
- [ ] Save project
- [ ] Edit an existing project
- [ ] Delete a project (with SweetAlert confirmation)
- [ ] Verify filtering works on frontend

#### Skills
- [ ] Navigate to Skills section
- [ ] View existing skills
- [ ] Add new skill
- [ ] Set skill percentage (0-100)
- [ ] Choose category
- [ ] Save skill
- [ ] Edit skill
- [ ] Delete skill
- [ ] Verify animated progress bars on frontend

#### Certificates
- [ ] Navigate to Certificates section
- [ ] View existing certificates
- [ ] Add new certificate
- [ ] Upload certificate image
- [ ] Add verification URL
- [ ] Save certificate
- [ ] Edit certificate
- [ ] Delete certificate
- [ ] Verify display on frontend

#### Education
- [ ] Navigate to Education section
- [ ] View existing education records
- [ ] Add new education
- [ ] Fill in all fields
- [ ] Set start and end year
- [ ] Save education
- [ ] Edit education
- [ ] Delete education
- [ ] Verify timeline display on frontend

### 7. Frontend Features Testing

#### Home Page
- [ ] Hero section displays correctly
- [ ] Profile image appears (or placeholder)
- [ ] Typed.js animation works
- [ ] Social links are clickable
- [ ] CV download button works (if uploaded)

#### Navigation
- [ ] Smooth scrolling to sections works
- [ ] Active nav link highlights on scroll
- [ ] Navbar becomes solid on scroll
- [ ] Mobile menu works (test on small screen)

#### About Section
- [ ] Statistics counters animate on scroll
- [ ] Profile information displays
- [ ] Location and email show

#### Projects Section
- [ ] All projects display in grid
- [ ] Filter buttons work
- [ ] Filtering animations work
- [ ] Project cards hover effects work
- [ ] GitHub/Demo links work
- [ ] Technologies display correctly

#### Skills Section
- [ ] Skills grouped by category
- [ ] Progress bars animate on scroll
- [ ] Percentages display correctly
- [ ] Hover effects work

#### Certificates Section
- [ ] Certificates display in grid
- [ ] Images load correctly (or icons show)
- [ ] Flip animations work (if applicable)
- [ ] Verify buttons work

#### Education Section
- [ ] Timeline displays correctly
- [ ] Education items show in reverse chronological order
- [ ] Icons appear in timeline
- [ ] Content displays properly

#### Contact Section
- [ ] Section has gradient background
- [ ] Email link works
- [ ] Icons display

#### Theme Toggle
- [ ] Click theme toggle button
- [ ] Theme changes from light to dark (or vice versa)
- [ ] Theme persists on page reload
- [ ] All sections look good in both themes

### 8. Responsive Testing
- [ ] Test on desktop (1920px)
- [ ] Test on laptop (1366px)
- [ ] Test on tablet (768px)
- [ ] Test on mobile (375px)
- [ ] All images scale properly
- [ ] Text is readable on all devices
- [ ] Navigation collapses on mobile
- [ ] Admin panel sidebar works on mobile

### 9. Performance Testing
- [ ] Page loads within 3 seconds
- [ ] Images are optimized
- [ ] No console errors
- [ ] Animations are smooth
- [ ] No layout shifts

### 10. Security Testing
- [ ] Cannot access admin pages without login
- [ ] Logout works
- [ ] Session persists with "Remember Me"
- [ ] Invalid login shows error
- [ ] Account locks after 5 failed attempts
- [ ] Password requirements enforced
- [ ] Anti-forgery tokens present in forms

### 11. Error Handling
- [ ] Navigate to non-existent page (404)
- [ ] Custom 404 page displays
- [ ] Try to access admin without permission
- [ ] Access denied page shows
- [ ] Submit form with invalid data
- [ ] Validation messages display

### 12. File Upload Testing
- [ ] Upload valid image file
- [ ] Try to upload invalid file type (should fail)
- [ ] Upload large file (should handle gracefully)
- [ ] Uploaded files appear in wwwroot/uploads
- [ ] Files are named uniquely (GUID prefix)
- [ ] Deleting record also deletes associated files

### 13. Data Validation
- [ ] Submit empty required fields
- [ ] Validation errors display
- [ ] Client-side validation works
- [ ] Server-side validation works
- [ ] Email format validation
- [ ] URL format validation
- [ ] Percentage range validation (0-100)
- [ ] Year validation

### 14. Logging
- [ ] Check logs folder created
- [ ] Log files being created
- [ ] Errors are logged
- [ ] Log rotation works (new file per day)

### 15. Sample Data
- [ ] Sample profile exists
- [ ] Sample projects exist
- [ ] Sample skills exist
- [ ] Sample certificates exist
- [ ] Sample education exists
- [ ] All sample data displays correctly

## Production Deployment Checklist

### Before Deployment
- [ ] Change admin password
- [ ] Update connection string for production
- [ ] Set environment to Production
- [ ] Enable HTTPS
- [ ] Configure logging for production
- [ ] Test on staging environment
- [ ] Backup database
- [ ] Document any custom configurations

### Deployment
- [ ] Publish application: `dotnet publish -c Release`
- [ ] Upload to server
- [ ] Configure IIS/Azure/Linux host
- [ ] Update connection strings
- [ ] Run migrations on production DB
- [ ] Set file upload permissions
- [ ] Configure HTTPS certificate
- [ ] Test application on production URL

### Post-Deployment
- [ ] Verify application loads
- [ ] Test all features
- [ ] Check logs for errors
- [ ] Monitor performance
- [ ] Set up backups
- [ ] Document deployment process

## Customization Checklist

### Branding
- [ ] Update portfolio title
- [ ] Change color scheme in CSS
- [ ] Add logo image
- [ ] Update meta tags
- [ ] Add favicon
- [ ] Update footer text

### Content
- [ ] Replace sample profile with real data
- [ ] Add real projects
- [ ] Add real skills
- [ ] Add real certificates
- [ ] Add real education
- [ ] Upload real images

### Optional Enhancements
- [ ] Add Google Analytics
- [ ] Add contact form
- [ ] Integrate email service
- [ ] Add multi-language support
- [ ] Add blog section
- [ ] Add testimonials
- [ ] Integrate social media feeds
- [ ] Add search functionality

## Troubleshooting Checklist

If something doesn't work:

### Database Issues
- [ ] Check connection string
- [ ] Verify SQL Server is running
- [ ] Check migration status: `dotnet ef migrations list`
- [ ] Try dropping and recreating DB
- [ ] Check logs for DB errors

### Build Issues
- [ ] Clean solution: `dotnet clean`
- [ ] Restore packages: `dotnet restore`
- [ ] Rebuild: `dotnet build`
- [ ] Check for NuGet package errors
- [ ] Update packages if needed

### Runtime Issues
- [ ] Check browser console for errors
- [ ] Check server logs
- [ ] Verify all files are present
- [ ] Check file permissions
- [ ] Clear browser cache

### UI Issues
- [ ] Check CSS files are loading
- [ ] Check JavaScript files are loading
- [ ] Verify CDN links are accessible
- [ ] Check for console errors
- [ ] Test in different browser

## Support Resources

- [ ] README.md - Full documentation
- [ ] QUICKSTART.md - Quick commands
- [ ] PROJECT_SUMMARY.md - Project overview
- [ ] Code comments - In-line documentation
- [ ] ASP.NET Core Docs - https://docs.microsoft.com/aspnet/core
- [ ] Entity Framework Docs - https://docs.microsoft.com/ef/core
- [ ] Bootstrap Docs - https://getbootstrap.com/docs

---

## ✅ Setup Complete!

Once you've checked off all the items in the "Initial Setup Steps" and "Test Each Module" sections, your portfolio application is ready to use!

**Admin Credentials:**
- Username: `admin`
- Password: `Admin@123456`

**Next Steps:**
1. Customize the content with your information
2. Update the styling to match your branding
3. Deploy to your hosting provider
4. Share your amazing portfolio! 🚀

---

**Note:** Keep this checklist for future reference and when setting up on a new machine or server.
