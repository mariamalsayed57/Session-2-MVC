using GymManagmentSystem.Contexts;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        //private IPlanRepository _planRepository = new PlanRepository();

        private readonly IPlanRepository _planRepository;

        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index()
        {
            var Plans = await _planRepository.GetAllAsync();
            
            return View(Plans);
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
            var plan = await _planRepository.GetPlanByIdAsync(Id, ct);
            if(plan == null)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";
                return Redirect("/Plan/Index");
            }

           
            var hasActiceMemberShip =await _membershipRepository.AnyAsync(m => m.PlanID == Id && m.EndDate > DateTime.Now, ct);

            if (hasActiceMemberShip)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }
                    
                

            return View(plan);

        }
        #endregion
    }
}
