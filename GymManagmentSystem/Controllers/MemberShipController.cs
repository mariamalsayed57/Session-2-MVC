using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _membershipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _membershipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetMembershipsAsync(ct);
            return View(memberships);
        }
    }
}
