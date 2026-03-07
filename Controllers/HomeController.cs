using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using yousssef.Models;
using yousssef.Repositories.Interfaces;
using yousssef.Services.Interfaces;
using yousssef.ViewModels;

namespace yousssef.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IUnitOfWork unitOfWork, IEmailService emailService, ILogger<HomeController> logger)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var viewModel = new HomeViewModel
                {
                    Profile = await _unitOfWork.Profiles.GetProfileWithDetailsAsync(),
                    Projects = (await _unitOfWork.Projects.GetProjectsWithImagesAsync()).ToList(),
                    Skills = (await _unitOfWork.Skills.GetSkillsOrderedAsync()).ToList(),
                    Certificates = (await _unitOfWork.Certificates.GetCertificatesOrderedAsync()).ToList(),
                    Educations = (await _unitOfWork.Educations.GetEducationsOrderedAsync()).ToList(),
                    ProjectCategories = (await _unitOfWork.Projects.GetCategoriesAsync()).ToList(),
                    SkillCategories = (await _unitOfWork.Skills.GetCategoriesAsync()).ToList()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading portfolio data");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendContact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ContactError"] = "Please fill in all required fields correctly.";
                return RedirectToAction("Index", new { scrollTo = "contact" });
            }

            try
            {
                var success = await _emailService.SendContactEmailAsync(
                    model.Name,
                    model.Email,
                    model.Subject,
                    model.Message,
                    model.Phone
                );

                if (success)
                {
                    _logger.LogInformation("Contact form submitted successfully by {Email}", model.Email);
                    TempData["ContactSuccess"] = "Thank you! Your message has been sent successfully. I'll get back to you soon!";
                }
                else
                {
                    _logger.LogWarning("Failed to send contact email from {Email}", model.Email);
                    TempData["ContactError"] = "Sorry, there was an error sending your message. Please try again or email me directly.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing contact form from {Email}", model.Email);
                TempData["ContactError"] = "An unexpected error occurred. Please try again later.";
            }

            return RedirectToAction("Index", new { scrollTo = "contact" });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult NotFound()
        {
            return View();
        }
    }
}
