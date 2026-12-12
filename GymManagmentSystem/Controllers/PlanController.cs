using GymManagmentSystem.Interfaces;
using GymManagmentSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var planViewModel = await _planService.GetAllPlanAsync();

            return View(planViewModel);
        }

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int Id ,CancellationToken ct)
        {
            if(Id <= 0)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            
            var planResult = await _planService.GetPlanToUpdateAsync(Id);

            if(planResult == null)
            {
                TempData["ErrorMessage"] = "This Plan Can NOt Be Edited";
                return RedirectToAction(nameof(Index)); 
            }
            return View(planResult);

        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int Id, UpdatePlanViewModel updatedplan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedplan);
            }

            
            var updatePlanResult = await _planService.UpdatePlanAsync(Id, updatedplan, ct);

            if(updatePlanResult)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed To Updated");
                return View(updatedplan);
            }
                
        }
        #endregion

        [HttpPost]
        public async Task<IActionResult> ToggleStatusAsync([FromRoute] int Id)
        {
            var result = await _planService.ToggleStatusAsync(Id);

            if (result)
                TempData["ErrorMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed To Change  Plan Status";

            return RedirectToAction(nameof(Index));
        }
    }
}
