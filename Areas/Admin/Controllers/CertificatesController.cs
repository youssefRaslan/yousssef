using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using yousssef.Models;
using yousssef.Repositories.Interfaces;
using yousssef.Services.Interfaces;

namespace yousssef.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CertificatesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<CertificatesController> _logger;

        public CertificatesController(
            IUnitOfWork unitOfWork,
            IFileUploadService fileUploadService,
            ILogger<CertificatesController> logger)
        {
            _unitOfWork = unitOfWork;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var certificates = await _unitOfWork.Certificates.GetCertificatesOrderedAsync();
            return View(certificates);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Certificate model, IFormFile? certificateImage)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                if (certificateImage != null)
                {
                    model.CertificateImage = await _fileUploadService.UploadImageAsync(certificateImage, "certificates");
                }

                await _unitOfWork.Certificates.AddAsync(model);
                await _unitOfWork.SaveAsync();

                TempData["Success"] = "Certificate created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating certificate");
                TempData["Error"] = "An error occurred while creating the certificate.";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var certificate = await _unitOfWork.Certificates.GetByIdAsync(id);
            
            if (certificate == null)
            {
                return NotFound();
            }

            return View(certificate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Certificate model, IFormFile? certificateImage)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var certificate = await _unitOfWork.Certificates.GetByIdAsync(model.Id);
                
                if (certificate == null)
                {
                    return NotFound();
                }

                certificate.Title = model.Title;
                certificate.Issuer = model.Issuer;
                certificate.IssueDate = model.IssueDate;
                certificate.Description = model.Description;
                certificate.VerificationUrl = model.VerificationUrl;
                certificate.DisplayOrder = model.DisplayOrder;

                if (certificateImage != null)
                {
                    if (!string.IsNullOrEmpty(certificate.CertificateImage))
                    {
                        _fileUploadService.DeleteFile(certificate.CertificateImage);
                    }
                    certificate.CertificateImage = await _fileUploadService.UploadImageAsync(certificateImage, "certificates");
                }

                _unitOfWork.Certificates.Update(certificate);
                await _unitOfWork.SaveAsync();

                TempData["Success"] = "Certificate updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating certificate");
                TempData["Error"] = "An error occurred while updating the certificate.";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var certificate = await _unitOfWork.Certificates.GetByIdAsync(id);
                
                if (certificate == null)
                {
                    return Json(new { success = false, message = "Certificate not found." });
                }

                if (!string.IsNullOrEmpty(certificate.CertificateImage))
                {
                    _fileUploadService.DeleteFile(certificate.CertificateImage);
                }

                _unitOfWork.Certificates.Delete(certificate);
                await _unitOfWork.SaveAsync();

                return Json(new { success = true, message = "Certificate deleted successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting certificate");
                return Json(new { success = false, message = "An error occurred while deleting the certificate." });
            }
        }
    }
}
