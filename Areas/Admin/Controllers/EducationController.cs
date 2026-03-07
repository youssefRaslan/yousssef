using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using yousssef.Models;
using yousssef.Repositories.Interfaces;

namespace yousssef.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EducationController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EducationController> _logger;

        public EducationController(IUnitOfWork unitOfWork, ILogger<EducationController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var educations = await _unitOfWork.Educations.GetEducationsOrderedAsync();
            return View(educations);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Education model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _unitOfWork.Educations.AddAsync(model);
                await _unitOfWork.SaveAsync();

                TempData["Success"] = "Education record created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating education record");
                TempData["Error"] = "An error occurred while creating the education record.";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var education = await _unitOfWork.Educations.GetByIdAsync(id);
            
            if (education == null)
            {
                return NotFound();
            }

            return View(education);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Education model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var education = await _unitOfWork.Educations.GetByIdAsync(model.Id);
                
                if (education == null)
                {
                    return NotFound();
                }

                education.UniversityName = model.UniversityName;
                education.Degree = model.Degree;
                education.GPA = model.GPA;
                education.StartYear = model.StartYear;
                education.EndYear = model.EndYear;
                education.Description = model.Description;
                education.DisplayOrder = model.DisplayOrder;

                _unitOfWork.Educations.Update(education);
                await _unitOfWork.SaveAsync();

                TempData["Success"] = "Education record updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating education record");
                TempData["Error"] = "An error occurred while updating the education record.";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var education = await _unitOfWork.Educations.GetByIdAsync(id);
                
                if (education == null)
                {
                    return Json(new { success = false, message = "Education record not found." });
                }

                _unitOfWork.Educations.Delete(education);
                await _unitOfWork.SaveAsync();

                return Json(new { success = true, message = "Education record deleted successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting education record");
                return Json(new { success = false, message = "An error occurred while deleting the education record." });
            }
        }
    }
}
