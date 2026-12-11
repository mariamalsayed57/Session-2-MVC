using GymManagmentSystem.Services.Classes;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> IndexAsync(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details([FromRoute]int id, CancellationToken ct)
        {
            var members = await _memberService.GetMemberDetailsAsync(id, ct);

            if(members is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(members);
        }

        #region Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateMemberViewModel model , CancellationToken ct = default) 
        {
            if(!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Create Member";
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit
        public async Task<IActionResult> Edit(int Id ,CancellationToken ct=default)
        {
            var member = await _memberService.GetMemberForEditAsync(Id,ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id , UpdateMemberViewModel model , CancellationToken ct = default)
        {
            if(!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(Id, model, ct);

            if (result)
                TempData["SuccessMessage"] = "Member updated successfully";
            else
                TempData["ErrorMessage"] = "Failed to update Member";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
