using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.TraineerViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class TraineerController : Controller
    {
        private readonly ITraineerService _trainerService;

        public TraineerController(ITraineerService traineerService)
        {
            _trainerService = traineerService;
        }
        public async Task<IActionResult> IndexAsync()
        {
            var trainers = await _trainerService.GetAllTrainerAsync();
            return View(trainers);
        }

        [HttpGet]
        public IActionResult Create(CancellationToken ct)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTraineerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.CreateTrainerAsync(model, ct);

            if (result)
                TempData["SuccessMessage"] = "Trainer created successfully";
            else
                TempData["ErrorMessage"] = "Failed to create trainer";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        // POST: /Trainer/Delete/5  → المسح الفعلي
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Trainer deleted successfully";
            else
                TempData["ErrorMessage"] = "This trainer has sessions on record and can't be deleted";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Traineer/Edit/5
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerForEditAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        // POST: /Traineer/Edit/5
        [HttpPost]
        
        public async Task<IActionResult> Edit(int id, UpdateTraineerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.UpdateTrainerAsync(id, model, ct);

            if (result)
                TempData["SuccessMessage"] = "Trainer updated successfully";
            else
                TempData["ErrorMessage"] = "Failed to update trainer";

            return RedirectToAction(nameof(Index));
        }
    }
}
