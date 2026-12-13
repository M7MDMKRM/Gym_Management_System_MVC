using Microsoft.AspNetCore.Mvc;
using MVC_Gym.Services.Interfaces;
using MVC_Gym.ViewModels.Plans;

namespace MVC_Gym.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanServices _planService;

        public PlanController(IPlanServices planService)
        {
            _planService = planService;
        }

        public IActionResult IndexTest()
        {
            return View();
        }

        // GET BaseUrl/Plan/Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans);
        }

        // GET BaseUrl/Plan/Edit/1
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await _planService.GetPlanToUpdateAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Can't edit this plan";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        // POST BaseUrl/Plan/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatedViewmodel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Failed to update this plan");
                return View(updatedPlan);
            }

            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan status changed";
            else
                TempData["ErrorMessage"] = "Failed to change plan";

            return RedirectToAction(nameof(Index));
        }
    }
}