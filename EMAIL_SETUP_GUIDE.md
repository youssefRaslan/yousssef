# 📧 Email Configuration Guide

## ✉️ Contact Form Email Setup

Your portfolio now includes a **fully functional contact form** that sends emails directly to: **youssefraslan00000@gmail.com**

---

## 🚀 **Quick Setup (Gmail)**

### **Option 1: Gmail with App Password (Recommended)**

1. **Enable 2-Step Verification** on your Gmail account:
   - Go to: https://myaccount.google.com/security
   - Enable "2-Step Verification"

2. **Generate App Password**:
   - Go to: https://myaccount.google.com/apppasswords
   - Select App: "Mail"
   - Select Device: "Other" (enter "Portfolio Website")
   - Click "Generate"
   - **Copy the 16-character password**

3. **Update `appsettings.json`**:
   ```json
   "EmailSettings": {
     "RecipientEmail": "youssefraslan00000@gmail.com",
     "SmtpHost": "smtp.gmail.com",
     "SmtpPort": "587",
     "SmtpUsername": "youssefraslan00000@gmail.com",
     "SmtpPassword": "YOUR_APP_PASSWORD_HERE",
     "FromEmail": "youssefraslan00000@gmail.com",
     "FromName": "Portfolio Contact Form"
   }
   ```

4. **Done!** Your contact form will now send emails.

---

### **Option 2: Development Mode (No Email)**

If you **don't want to configure SMTP** right now:
- Leave `SmtpUsername` and `SmtpPassword` empty in `appsettings.json`
- The form will still work, but emails will only be **logged** to the console
- Perfect for testing!

---

## 🔒 **Security Best Practices**

### **For Production Deployment:**

1. **NEVER commit passwords to Git!**
   
   Instead, use **User Secrets** (local development):
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "EmailSettings:SmtpUsername" "youssefraslan00000@gmail.com"
   dotnet user-secrets set "EmailSettings:SmtpPassword" "your-app-password"
   ```

2. **For Production**, use **Environment Variables**:
   - Azure App Service: Configure in Application Settings
   - IIS: Set in web.config or server environment
   - Docker: Pass via `-e` flag or docker-compose

---

## 📧 **Alternative Email Services**

### **SendGrid (Free 100 emails/day)**

1. Sign up at: https://sendgrid.com
2. Get your API Key
3. Update `appsettings.json`:
   ```json
   "EmailSettings": {
     "SmtpHost": "smtp.sendgrid.net",
     "SmtpPort": "587",
     "SmtpUsername": "apikey",
     "SmtpPassword": "YOUR_SENDGRID_API_KEY"
   }
   ```

### **Mailgun (Free 100 emails/day)**

1. Sign up at: https://mailgun.com
2. Get SMTP credentials
3. Update `appsettings.json` accordingly

### **AWS SES (Amazon Simple Email Service)**

1. Sign up for AWS
2. Verify your email domain
3. Get SMTP credentials
4. Update configuration

---

## 🧪 **Testing the Contact Form**

### **Test Locally:**

1. Run your application:
   ```bash
   dotnet run
   ```

2. Navigate to: http://localhost:5098

3. Scroll to the **Contact section** at the bottom

4. Fill out the form:
   - **Name**: Test User
   - **Email**: test@example.com
   - **Subject**: Testing Contact Form
   - **Message**: This is a test message

5. Click **"Send Message"**

6. Check your email at **youssefraslan00000@gmail.com**

---

## 📬 **What Visitors See**

### **Form Fields:**
- ✅ Full Name (required)
- ✅ Email Address (required)
- ✅ Phone Number (optional)
- ✅ Subject (required)
- ✅ Message (required, 10-2000 characters)

### **Success Message:**
```
✓ Thank you! Your message has been sent successfully. I'll get back to you soon!
```

### **Error Message (if SMTP not configured):**
```
⚠ Sorry, there was an error sending your message. Please try again or email me directly.
```

---

## 💌 **Email Format You'll Receive**

When someone submits the contact form, you'll receive an email like this:

```
Subject: Portfolio Contact: [Their Subject]

📧 New Contact Form Submission
━━━━━━━━━━━━━━━━━━━━━━━━━━━

📝 Name: John Doe
✉️ Email: john@example.com
📞 Phone: +1234567890
📌 Subject: Project Inquiry

Message:
Hi, I'd like to discuss a potential project...

━━━━━━━━━━━━━━━━━━━━━━━━━━━
This email was sent from your portfolio contact form
at 2024-03-04 10:30:00 UTC
```

---

## 🔧 **Troubleshooting**

### **Issue: Emails not sending**
**Solution:**
1. Check `logs/portfolio-[date].txt` for errors
2. Verify SMTP credentials are correct
3. Ensure Gmail "Less secure app access" is enabled (or use App Password)
4. Check firewall isn't blocking port 587

### **Issue: "Invalid credentials" error**
**Solution:**
- Use **App Password**, not your regular Gmail password
- Ensure 2-Step Verification is enabled

### **Issue: Form submits but no email received**
**Solution:**
- Check spam/junk folder
- Verify `RecipientEmail` in appsettings.json
- Check application logs

---

## 📊 **Features Included**

✅ **Form Validation** - Client and server-side  
✅ **Beautiful UI** - Glassmorphism design, responsive  
✅ **Loading State** - Shows spinner while sending  
✅ **Success/Error Messages** - User-friendly feedback  
✅ **Email Formatting** - HTML formatted emails  
✅ **Anti-Forgery Token** - CSRF protection  
✅ **Logging** - All submissions logged  
✅ **Direct Email Link** - Fallback option provided  

---

## 🎯 **Next Steps**

1. ✅ **Configure SMTP** (see Option 1 above)
2. ✅ **Test the form** locally
3. ✅ **Customize email template** (optional)
4. ✅ **Deploy to production**

---

## 📝 **Customization**

### **Change Recipient Email:**
Edit `appsettings.json`:
```json
"RecipientEmail": "your-new-email@example.com"
```

### **Modify Email Template:**
Edit `Services/Implementations/EmailService.cs` → `SendContactEmailAsync()` method

### **Add More Fields:**
1. Add to `ViewModels/ContactViewModel.cs`
2. Update the form in `Views/Home/Index.cshtml`
3. Update email template in `EmailService.cs`

---

## ✨ **You're All Set!**

Your portfolio now has a professional contact form that will help potential clients and employers reach you easily!

**Test it now:** http://localhost:5098 (scroll to bottom)

---

**Questions?** Check the logs in `logs/` folder or see the main README.md
