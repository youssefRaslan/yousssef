# 🔒 Security Best Practices Guide

## ⚠️ **Critical Security Warnings**

Your portfolio application includes authentication and admin functionality. Follow these security best practices to protect your application.

---

## 🎯 **Immediate Actions After Setup**

### **1. Change Default Admin Password**

The application creates a default admin account during first database seeding. **IMMEDIATELY change this password** after first login:

1. Navigate to: http://localhost:5098/Account/Login
2. Login with the admin credentials
3. Go to: Admin → Profile → Change Password
4. Set a strong, unique password

---

### **2. Update DbSeeder.cs Before Production**

**Before deploying to production**, modify `Data/DbSeeder.cs` to use secure credentials:

```csharp
// ❌ DON'T USE IN PRODUCTION:
var adminEmail = "admin@portfolio.com";
var result = await userManager.CreateAsync(adminUser, "Admin@123456");

// ✅ DO USE IN PRODUCTION:
var adminEmail = "your-secure-email@yourdomain.com";
var result = await userManager.CreateAsync(adminUser, "YourVerySecurePassword@2024!");
```

---

### **3. Never Commit Sensitive Data to Git**

Add sensitive files to `.gitignore`:

```gitignore
# Sensitive configuration
appsettings.Production.json
appsettings.Staging.json

# User secrets
*.user

# Connection strings with passwords
*ConnectionStrings*

# Email credentials
*EmailSettings*

# Cloudinary credentials
*CloudinarySettings*
```

---

## 🔐 **Password Security**

### **Strong Password Requirements:**

Your application enforces these password rules:
- ✅ Minimum 8 characters
- ✅ At least 1 uppercase letter
- ✅ At least 1 lowercase letter
- ✅ At least 1 digit
- ✅ At least 1 special character

### **Recommended Practices:**
- Use a password manager (LastPass, 1Password, Bitwarden)
- Use unique passwords for each service
- Enable Two-Factor Authentication (2FA) when possible
- Rotate passwords regularly (every 90 days)

---

## 🛡️ **Production Deployment Security**

### **1. Use Environment Variables for Secrets**

**Never hardcode credentials in `appsettings.json` for production!**

#### **Azure App Service:**
```bash
az webapp config appsettings set --name YourApp --resource-group YourRG \
  --settings AdminEmail="admin@yourdomain.com" \
             AdminPassword="SecurePassword@2024"
```

#### **Docker:**
```yaml
environment:
  - AdminEmail=admin@yourdomain.com
  - AdminPassword=SecurePassword@2024
  - ConnectionStrings__DefaultConnection=...
```

#### **IIS:**
Set environment variables in Application Pool → Advanced Settings.

---

### **2. Enable HTTPS Only**

Your application already enforces HTTPS in production. Ensure your hosting platform has a valid SSL certificate:

- **Azure**: Free managed certificates available
- **Let's Encrypt**: Free SSL certificates
- **Cloudflare**: Free SSL + CDN

---

### **3. Update Connection Strings**

**Development (appsettings.json):**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PortfolioDB;..."
}
```

**Production (Environment Variables):**
```bash
export ConnectionStrings__DefaultConnection="Server=production-server;Database=PortfolioDB;User Id=dbuser;Password=SecureDbPassword@2024;Encrypt=True;TrustServerCertificate=False"
```

---

### **4. Cloudinary Security**

Your Cloudinary credentials should **never** be in `appsettings.json` for production:

#### **Use User Secrets (Local Dev):**
```bash
dotnet user-secrets init
dotnet user-secrets set "CloudinarySettings:CloudName" "your-cloud"
dotnet user-secrets set "CloudinarySettings:ApiKey" "your-key"
dotnet user-secrets set "CloudinarySettings:ApiSecret" "your-secret"
```

#### **Use Environment Variables (Production):**
```bash
export CloudinarySettings__CloudName="your-cloud"
export CloudinarySettings__ApiKey="your-key"
export CloudinarySettings__ApiSecret="your-secret"
```

---

### **5. Email Service Security**

**Gmail with App Password:**
1. Enable 2-Step Verification
2. Generate App Password at: https://myaccount.google.com/apppasswords
3. Store in User Secrets or Environment Variables:

```bash
dotnet user-secrets set "EmailSettings:SmtpUsername" "your-email@gmail.com"
dotnet user-secrets set "EmailSettings:SmtpPassword" "your-app-password"
```

**Never commit email passwords to Git!**

---

## 🚨 **Security Checklist Before Production**

- [ ] ✅ Changed default admin password
- [ ] ✅ Updated admin email in `DbSeeder.cs`
- [ ] ✅ Moved all secrets to environment variables
- [ ] ✅ Enabled HTTPS with valid SSL certificate
- [ ] ✅ Updated connection strings with secure credentials
- [ ] ✅ Set strong database passwords
- [ ] ✅ Configured firewall rules (database access)
- [ ] ✅ Enabled application logging (Serilog)
- [ ] ✅ Set up error monitoring (e.g., Sentry, Application Insights)
- [ ] ✅ Disabled detailed error pages in production
- [ ] ✅ Configured CORS properly (if using APIs)
- [ ] ✅ Set up regular database backups
- [ ] ✅ Enabled rate limiting (if needed)
- [ ] ✅ Reviewed and minimized exposed endpoints
- [ ] ✅ Tested authentication and authorization flows
- [ ] ✅ Set up security headers (HSTS, X-Frame-Options, etc.)

---

## 🔍 **Regular Security Audits**

### **Monthly:**
- Review application logs for suspicious activity
- Update NuGet packages: `dotnet outdated`
- Check for security vulnerabilities: `dotnet list package --vulnerable`

### **Quarterly:**
- Rotate passwords and API keys
- Review user access and permissions
- Test backup and recovery procedures

### **Annually:**
- Full security audit
- Penetration testing (if budget allows)
- Review and update security policies

---

## 📊 **Monitoring & Logging**

### **Enable Application Insights (Azure):**
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### **Review Logs Regularly:**
Check `logs/portfolio-[date].txt` for:
- Failed login attempts
- Unauthorized access attempts
- Error patterns
- Suspicious activity

---

## 🛡️ **Additional Security Measures**

### **1. Add Rate Limiting:**

Install package:
```bash
dotnet add package AspNetCoreRateLimit
```

Configure in `Program.cs`:
```csharp
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(options =>
{
    options.GeneralRules = new List<RateLimitRule>
    {
        new RateLimitRule
        {
            Endpoint = "*",
            Limit = 1000,
            Period = "1h"
        }
    };
});
```

---

### **2. Add Two-Factor Authentication (2FA):**

```csharp
// In Program.cs
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
    options.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();
```

---

### **3. Add Security Headers:**

Install:
```bash
dotnet add package NWebsec.AspNetCore.Middleware
```

Configure:
```csharp
app.UseXContentTypeOptions();
app.UseReferrerPolicy(opts => opts.NoReferrer());
app.UseXXssProtection(opts => opts.EnabledWithBlockMode());
app.UseXfo(opts => opts.Deny());
```

---

## 🚨 **What to Do If Compromised**

If you suspect a security breach:

1. **Immediately**:
   - Change all passwords (admin, database, email, Cloudinary)
   - Rotate all API keys
   - Review access logs

2. **Investigate**:
   - Check logs for unauthorized access
   - Review recent database changes
   - Identify entry point

3. **Remediate**:
   - Patch vulnerabilities
   - Update packages
   - Strengthen security measures

4. **Prevent**:
   - Implement additional monitoring
   - Add more security layers
   - Educate team on security best practices

---

## 📚 **Resources**

- **OWASP Top 10**: https://owasp.org/www-project-top-ten/
- **ASP.NET Core Security**: https://docs.microsoft.com/aspnet/core/security/
- **Azure Security Best Practices**: https://docs.microsoft.com/azure/security/
- **Let's Encrypt**: https://letsencrypt.org/
- **Security Headers**: https://securityheaders.com/

---

## 💡 **Quick Security Tips**

1. **Keep dependencies updated**: `dotnet outdated`
2. **Use secrets management**: Azure Key Vault, User Secrets
3. **Enable logging**: Monitor suspicious activity
4. **Regular backups**: Automate database backups
5. **Security reviews**: Regular code and infrastructure audits
6. **Principle of least privilege**: Minimal necessary permissions
7. **Input validation**: Validate all user input (already implemented)
8. **Output encoding**: Prevent XSS (Razor does this by default)

---

## ✅ **Your Application's Current Security Features**

✅ **ASP.NET Core Identity** - Secure authentication  
✅ **Password Hashing** - Passwords never stored in plain text  
✅ **HTTPS Enforcement** - All traffic encrypted  
✅ **HSTS** - HTTP Strict Transport Security enabled  
✅ **Anti-Forgery Tokens** - CSRF protection on forms  
✅ **SQL Injection Protection** - EF Core parameterized queries  
✅ **XSS Protection** - Razor automatic encoding  
✅ **Secure Cookies** - HttpOnly, Secure, SameSite  
✅ **Role-based Authorization** - Admin-only access control  
✅ **Input Validation** - Data annotations on all models  
✅ **Logging** - Comprehensive error and audit logging  

---

## 🎓 **Security Training**

Recommended for all team members:
- OWASP Security Awareness Training
- Secure Coding Practices
- Phishing Awareness
- Password Management Best Practices

---

## 📞 **Security Incident Response**

If you discover a security vulnerability:
1. Do NOT disclose publicly
2. Document the issue
3. Contact the development team
4. Follow responsible disclosure practices

---

**Remember: Security is not a one-time setup, it's an ongoing process!**

Stay vigilant, stay updated, stay secure! 🔒
