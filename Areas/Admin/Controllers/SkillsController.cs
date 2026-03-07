using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using yousssef.Models;
using yousssef.Repositories.Interfaces;

namespace yousssef.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SkillsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SkillsController> _logger;

        public SkillsController(IUnitOfWork unitOfWork, ILogger<SkillsController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var skills = await _unitOfWork.Skills.GetSkillsOrderedAsync();
            return View(skills);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Skill model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _unitOfWork.Skills.AddAsync(model);
                await _unitOfWork.SaveAsync();

                TempData["Success"] = "Skill created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating skill");
                TempData["Error"] = "An error occurred while creating the skill.";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var skill = await _unitOfWork.Skills.GetByIdAsync(id);
            
            if (skill == null)
            {
                return NotFound();
            }

            return View(skill);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Skill model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var skill = await _unitOfWork.Skills.GetByIdAsync(model.Id);
                
                if (skill == null)
                {
                    return NotFound();
                }

                skill.Name = model.Name;
                skill.Percentage = model.Percentage;
                skill.Category = model.Category;
                skill.DisplayOrder = model.DisplayOrder;

                _unitOfWork.Skills.Update(skill);
                await _unitOfWork.SaveAsync();

                TempData["Success"] = "Skill updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating skill");
                TempData["Error"] = "An error occurred while updating the skill.";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var skill = await _unitOfWork.Skills.GetByIdAsync(id);
                
                if (skill == null)
                {
                    return Json(new { success = false, message = "Skill not found." });
                }

                _unitOfWork.Skills.Delete(skill);
                await _unitOfWork.SaveAsync();

                return Json(new { success = true, message = "Skill deleted successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting skill");
                return Json(new { success = false, message = "An error occurred while deleting the skill." });
            }
        }
    }
}
