# 🚀 Deployment Guide - ASP.NET Core Portfolio

## 📦 Deployment Options

This guide covers multiple deployment scenarios for your ASP.NET Core Portfolio application.

---

## 1️⃣ Deploy to Azure App Service

### **Prerequisites**
- Azure account
- Azure CLI installed

### **Step 1: Publish the Application**
```bash
dotnet publish -c Release -o ./publish
```

### **Step 2: Create Azure Resources**
```bash
# Login to Azure
az login

# Create resource group
az group create --name PortfolioRG --location eastus

# Create App Service Plan
az appservice plan create --name PortfolioPlan --resource-group PortfolioRG --sku B1 --is-linux

# Create Web App
az webapp create --name YourPortfolioApp --resource-group PortfolioRG --plan PortfolioPlan --runtime "DOTNETCORE:10.0"

# Create SQL Database
az sql server create --name yourportfoliosql --resource-group PortfolioRG --location eastus --admin-user sqladmin --admin-password YourSecurePassword@123

az sql db create --name PortfolioDB --server yourportfoliosql --resource-group PortfolioRG --service-objective S0
```

### **Step 3: Configure Connection String**
```bash
az webapp config connection-string set --name YourPortfolioApp --resource-group PortfolioRG --settings DefaultConnection="Server=tcp:yourportfoliosql.database.windows.net,1433;Database=PortfolioDB;User ID=sqladmin;Password=YourSecurePassword@123;Encrypt=True;TrustServerCertificate=False;" --connection-string-type SQLAzure
```

### **Step 4: Deploy**
```bash
az webapp up --name YourPortfolioApp --resource-group PortfolioRG --publish-folder ./publish
```

---

## 2️⃣ Deploy to IIS (Windows Server)

### **Prerequisites**
- Windows Server with IIS installed
- .NET 10 Hosting Bundle installed

### **Step 1: Publish Application**
```bash
dotnet publish -c Release -o C:\Publish\Portfolio
```

### **Step 2: Configure IIS**
1. Open IIS Manager
2. Create new Application Pool:
   - Name: `PortfolioAppPool`
   - .NET CLR Version: `No Managed Code`
   - Managed Pipeline Mode: `Integrated`

3. Create new Website:
   - Site Name: `Portfolio`
   - Physical Path: `C:\Publish\Portfolio`
   - Application Pool: `PortfolioAppPool`
   - Binding: HTTP, Port 80 (or HTTPS 443)

### **Step 3: Configure SQL Server**
Update `appsettings.json` with production connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=PortfolioDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=true"
  }
}
```

### **Step 4: Set Environment Variable**
In IIS Manager → Application Pool → Advanced Settings:
- Set `Environment Variables`: `ASPNETCORE_ENVIRONMENT=Production`

---

## 3️⃣ Deploy with Docker

### **Step 1: Create Dockerfile**
Create `Dockerfile` in project root:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["yousssef.csproj", "./"]
RUN dotnet restore "yousssef.csproj"
COPY . .
RUN dotnet build "yousssef.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "yousssef.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "yousssef.dll"]
```

### **Step 2: Create docker-compose.yml**
```yaml
version: '3.8'

services:
  web:
    build: .
    ports:
      - "5000:80"
      - "5001:443"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=db;Database=PortfolioDB;User=sa;Password=YourStrong@Password;TrustServerCertificate=true
    depends_on:
      - db

  db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Password
    ports:
      - "1433:1433"
    volumes:
      - sql-data:/var/opt/mssql

volumes:
  sql-data:
```

### **Step 3: Build and Run**
```bash
docker-compose up -d
```

---

## 4️⃣ Deploy to DigitalOcean / Linode

### **Using Droplet with Ubuntu**

### **Step 1: Setup Server**
```bash
# SSH into server
ssh root@your-server-ip

# Update system
apt update && apt upgrade -y

# Install .NET 10 SDK
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --version latest

# Install Nginx
apt install nginx -y

# Install SQL Server (or use managed database)
```

### **Step 2: Upload Application**
```bash
# On local machine
scp -r ./publish root@your-server-ip:/var/www/portfolio
```

### **Step 3: Configure Nginx**
Create `/etc/nginx/sites-available/portfolio`:
```nginx
server {
    listen 80;
    server_name yourdomain.com;
    
    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

Enable site:
```bash
ln -s /etc/nginx/sites-available/portfolio /etc/nginx/sites-enabled/
nginx -t
systemctl restart nginx
```

### **Step 4: Create Systemd Service**
Create `/etc/systemd/system/portfolio.service`:
```ini
[Unit]
Description=ASP.NET Core Portfolio Application

[Service]
WorkingDirectory=/var/www/portfolio
ExecStart=/root/.dotnet/dotnet /var/www/portfolio/yousssef.dll
Restart=always
RestartSec=10
SyslogIdentifier=portfolio
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production

[Install]
WantedBy=multi-user.target
```

Enable and start:
```bash
systemctl enable portfolio
systemctl start portfolio
systemctl status portfolio
```

---

## 5️⃣ Deploy to Heroku

### **Step 1: Install Heroku CLI**
```bash
heroku login
```

### **Step 2: Create Heroku App**
```bash
heroku create your-portfolio-app
```

### **Step 3: Add Buildpack**
```bash
heroku buildpacks:set https://github.com/jincod/dotnetcore-buildpack
```

### **Step 4: Add PostgreSQL** (Alternative to SQL Server)
```bash
heroku addons:create heroku-postgresql:mini
```

### **Step 5: Deploy**
```bash
git push heroku main
```

---

## 🔒 Production Security Checklist

Before deploying to production:

- [ ] **Change default admin password**
- [ ] **Use strong connection strings**
- [ ] **Enable HTTPS/SSL certificate**
- [ ] **Set `ASPNETCORE_ENVIRONMENT=Production`**
- [ ] **Remove sensitive data from appsettings.json**
- [ ] **Use environment variables for secrets**
- [ ] **Enable logging and monitoring**
- [ ] **Configure firewall rules**
- [ ] **Setup automatic backups**
- [ ] **Enable HSTS**
- [ ] **Disable detailed error pages**
- [ ] **Configure CORS properly**
- [ ] **Update all NuGet packages**

---

## 🎯 Post-Deployment Testing

1. **Test Homepage**: Visit your domain
2. **Test Admin Login**: /Admin/Dashboard
3. **Test CRUD Operations**: Create/Edit/Delete items
4. **Test Image Uploads**: Upload profile/project images
5. **Check Logs**: Review application logs
6. **Monitor Performance**: Check response times
7. **Test on Mobile**: Ensure responsive design works
8. **Check SSL**: Verify HTTPS certificate

---

## 📊 Monitoring & Logging

### **View Logs in Azure**
```bash
az webapp log tail --name YourPortfolioApp --resource-group PortfolioRG
```

### **View Logs in Linux Server**
```bash
journalctl -u portfolio -f
```

### **View Application Logs**
Check `logs/` directory in application folder.

---

## 🔄 Continuous Deployment (CI/CD)

### **GitHub Actions Example**

Create `.github/workflows/deploy.yml`:

```yaml
name: Deploy to Azure

on:
  push:
    branches: [ main ]

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest
    steps:
    - uses: actions/checkout@v2
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v1
      with:
        dotnet-version: '10.0.x'
    
    - name: Build
      run: dotnet build --configuration Release
    
    - name: Publish
      run: dotnet publish -c Release -o ./publish
    
    - name: Deploy to Azure
      uses: azure/webapps-deploy@v2
      with:
        app-name: 'YourPortfolioApp'
        publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
        package: ./publish
```

---

## 💡 Tips

1. **Always test in staging environment first**
2. **Use managed databases for production (Azure SQL, AWS RDS)**
3. **Enable CDN for static files**
4. **Configure auto-scaling for high traffic**
5. **Setup health checks and monitoring**
6. **Use Redis for session/cache in multi-server setup**

---

## 🆘 Troubleshooting

### **Issue: 500 Internal Server Error**
- Check logs in `logs/` folder
- Verify connection string
- Ensure database is accessible
- Check environment variables

### **Issue: Database connection failed**
- Verify SQL Server is running
- Check firewall rules
- Verify connection string format
- Test connection from server

### **Issue: Static files not loading**
- Verify `wwwroot` folder is deployed
- Check file permissions
- Ensure `UseStaticFiles()` is called in Program.cs

---

## 📚 Additional Resources

- [Azure App Service Docs](https://docs.microsoft.com/azure/app-service/)
- [Docker Documentation](https://docs.docker.com/)
- [Nginx Documentation](https://nginx.org/en/docs/)
- [Let's Encrypt SSL](https://letsencrypt.org/)

---

**Your portfolio is now ready for production! 🚀**
