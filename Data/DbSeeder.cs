using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using yousssef.Models;

namespace yousssef.Data
{
    public static class DbSeeder
    {
        public static async Task SeedDataAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Seed Roles
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Seed Admin User
            var adminEmail = "admin@portfolio.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "youssef",
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Youssef Raslan"
                };

                var result = await userManager.CreateAsync(adminUser, "LoooL134@");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Seed Sample Profile (if none exists)
            if (!context.Profiles.Any())
            {
                var profile = new Profile
                {
                    FullName = "Youssef Raslan",
                    Username = "@youssefraslan",
                    Bio = "Full-Stack Developer | ASP.NET Core Expert | Cloud Enthusiast\n\nPassionate about building scalable web applications and solving complex problems. I specialize in .NET technologies, cloud architecture, and modern web development.",
                    Location = "Egypt",
                    Email = "youssefraslan00000@gmail.com",
                    GitHubUrl = "https://github.com/yourusername",
                    LinkedInUrl = "https://linkedin.com/in/yourusername",
                    CreatedAt = DateTime.UtcNow
                };
                context.Profiles.Add(profile);
            }

            // Seed Sample Skills
            if (!context.Skills.Any())
            {
                var skills = new List<Skill>
                {
                    new Skill { Name = "C# / .NET Core", Percentage = 95, Category = "Backend", DisplayOrder = 1 },
                    new Skill { Name = "ASP.NET Core MVC", Percentage = 90, Category = "Backend", DisplayOrder = 2 },
                    new Skill { Name = "Entity Framework Core", Percentage = 88, Category = "Backend", DisplayOrder = 3 },
                    new Skill { Name = "SQL Server", Percentage = 85, Category = "Database", DisplayOrder = 4 },
                    new Skill { Name = "JavaScript/TypeScript", Percentage = 87, Category = "Frontend", DisplayOrder = 5 },
                    new Skill { Name = "React", Percentage = 82, Category = "Frontend", DisplayOrder = 6 },
                    new Skill { Name = "HTML5/CSS3", Percentage = 93, Category = "Frontend", DisplayOrder = 7 },
                    new Skill { Name = "Bootstrap/Tailwind", Percentage = 90, Category = "Frontend", DisplayOrder = 8 },
                    new Skill { Name = "Azure", Percentage = 80, Category = "Cloud", DisplayOrder = 9 },
                    new Skill { Name = "Docker", Percentage = 75, Category = "DevOps", DisplayOrder = 10 }
                };
                context.Skills.AddRange(skills);
            }

            // Seed Sample Projects
            if (!context.Projects.Any())
            {
                var projects = new List<Project>
                {
                    new Project
                    {
                        Name = "E-Commerce Platform",
                        Description = "A full-featured e-commerce platform built with ASP.NET Core MVC, featuring product management, shopping cart, payment integration, and admin dashboard.",
                        Technologies = "ASP.NET Core, C#, Entity Framework, SQL Server, Bootstrap, jQuery",
                        Category = "Web Application",
                        DisplayOrder = 1
                    },
                    new Project
                    {
                        Name = "Task Management System",
                        Description = "A collaborative task management application with real-time updates, team collaboration features, and project tracking capabilities.",
                        Technologies = "ASP.NET Core, SignalR, React, SQL Server, Azure",
                        Category = "Web Application",
                        DisplayOrder = 2
                    },
                    new Project
                    {
                        Name = "Weather Dashboard API",
                        Description = "RESTful API service providing weather data with caching, rate limiting, and comprehensive documentation.",
                        Technologies = "ASP.NET Core Web API, Redis, Swagger, Docker",
                        Category = "API",
                        DisplayOrder = 3
                    }
                };
                context.Projects.AddRange(projects);
            }

            // Seed Sample Education
            if (!context.Educations.Any())
            {
                var educations = new List<Education>
                {
                    new Education
                    {
                        UniversityName = "Stanford University",
                        Degree = "Bachelor of Science in Computer Science",
                        GPA = "3.8",
                        StartYear = 2016,
                        EndYear = 2020,
                        Description = "Focused on Software Engineering, Algorithms, and Machine Learning.",
                        DisplayOrder = 1
                    }
                };
                context.Educations.AddRange(educations);
            }

            // Seed Sample Certificates
            if (!context.Certificates.Any())
            {
                var certificates = new List<Certificate>
                {
                    new Certificate
                    {
                        Title = "Microsoft Certified: Azure Developer Associate",
                        Issuer = "Microsoft",
                        IssueDate = new DateTime(2023, 6, 15),
                        Description = "Demonstrates expertise in designing, building, testing, and maintaining cloud applications and services on Microsoft Azure.",
                        DisplayOrder = 1
                    },
                    new Certificate
                    {
                        Title = "AWS Certified Solutions Architect",
                        Issuer = "Amazon Web Services",
                        IssueDate = new DateTime(2023, 3, 10),
                        Description = "Validates expertise in designing distributed systems on AWS.",
                        DisplayOrder = 2
                    }
                };
                context.Certificates.AddRange(certificates);
            }

            await context.SaveChangesAsync();
        }
    }
}
