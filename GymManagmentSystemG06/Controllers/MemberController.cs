using GymManagmentSystemG06.Services.Interfaces;
using GymManagmentSystemG06.ViewModel.Member;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystemG06.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService=memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found !";
                return RedirectToAction("Index");
            }

            return View(result);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createMember);

            var result = await _memberService.CreateMemberAsync(createMember, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError(string.Empty, "Email Or Phone Already Exists !");
            return View(createMember);
        }


    }
}
