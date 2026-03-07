using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using yousssef.Models;
using yousssef.Repositories.Interfaces;
using yousssef.Services.Interfaces;
using yousssef.ViewModels;

namespace yousssef.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProfileController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            IUnitOfWork unitOfWork,
            IFileUploadService fileUploadService,
            ILogger<ProfileController> logger)
        {
            _unitOfWork = unitOfWork;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var profile = await _unitOfWork.Profiles.GetProfileWithDetailsAsync();
            return View(profile);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var profile = await _unitOfWork.Profiles.GetProfileWithDetailsAsync();

            if (profile == null)
            {
                return View(new ProfileViewModel());
            }

            var viewModel = new ProfileViewModel
            {
                Id = profile.Id,
                FullName = profile.FullName,
                Username = profile.Username,
                Bio = profile.Bio,
                Location = profile.Location,
                Email = profile.Email,
                ExistingProfileImage = profile.ProfileImage,
                ExistingCVPath = profile.CVPath,
                FacebookUrl = profile.FacebookUrl,
                GitHubUrl = profile.GitHubUrl,
                LinkedInUrl = profile.LinkedInUrl,
                TikTokUrl = profile.TikTokUrl
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var profile = await _unitOfWork.Profiles.GetProfileWithDetailsAsync();
                bool isNew = profile == null;

                if (isNew)
                {
                    profile = new Profile();
                }

                profile.FullName = model.FullName;
                profile.Username = model.Username;
                profile.Bio = model.Bio;
                profile.Location = model.Location;
                profile.Email = model.Email;
                profile.FacebookUrl = model.FacebookUrl;
                profile.GitHubUrl = model.GitHubUrl;
                profile.LinkedInUrl = model.LinkedInUrl;
                profile.TikTokUrl = model.TikTokUrl;

                // Handle Profile Image Upload
                if (model.ProfileImageFile != null)
                {
                    if (!string.IsNullOrEmpty(profile.ProfileImage))
                    {
                        _fileUploadService.DeleteFile(profile.ProfileImage);
                    }
                    profile.ProfileImage = await _fileUploadService.UploadImageAsync(model.ProfileImageFile, "profile");
                }

                // Handle CV Upload
                if (model.CVFile != null)
                {
                    if (!string.IsNullOrEmpty(profile.CVPath))
                    {
                        _fileUploadService.DeleteFile(profile.CVPath);
                    }
                    profile.CVPath = await _fileUploadService.UploadFileAsync(model.CVFile, "cv");
                }

                if (isNew)
                {
                    await _unitOfWork.Profiles.AddAsync(profile);
                }
                else
                {
                    profile.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.Profiles.Update(profile);
                }

                await _unitOfWork.SaveAsync();

                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile");
                TempData["Error"] = "An error occurred while updating the profile.";
                return View(model);
            }
        }
    }
}
