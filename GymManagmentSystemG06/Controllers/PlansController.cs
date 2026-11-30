using GymManagmentSystemG06.Contexts;
using GymManagmentSystemG06.Entities;
using GymManagmentSystemG06.Repositories.Classes;
using GymManagmentSystemG06.Repositories.Interfaces;
using GymManagmentSystemG06.Services.Interfaces;
using GymManagmentSystemG06.ViewModel.Plan;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystemG06.Controllers
{
    // CLR
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        public PlansController(
            IPlanService planService
            ) // ASK From CLR To Inject Object From Type IPlanRepository
        {
            _planService=planService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _planService.GetAllPlansAsync(ct);

            return View(result); // HTML Page
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            // Logic
            var result = await _planService.GetPlanToUpdateAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Can't Edit This Plan";
                return RedirectToAction("Index");
            }

            return View(result);
        }


        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, EditPlanViewModel plan, CancellationToken ct = default)
        {

            // Server Side Validation
            if (!ModelState.IsValid) return View(plan);


            var result = await _planService.UpdatePlanAsync(id, plan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError(string.Empty, "Edit Plan Failed !!");
            return View(plan);
        }



        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            // Logic
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Toggle Status Success";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Toggle Status Failed";
            }

            return RedirectToAction("Index");
        }


    }
}
