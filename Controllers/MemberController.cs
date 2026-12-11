using GYMSystem_Part05.Services.Interfaces;
using GYMSystem_Part05.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;

namespace GYMSystem_Part05.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            this._memberService = memberService;
        }

        #region Get All Members

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);

            return View(members);
        }

        #endregion

        #region Get Member Details

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsAsync(id, ct);

            if (memberDetails == null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                
                return RedirectToAction("Index");
            }

            return View(memberDetails);
        }

        #endregion

        #region Add New Member

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var isAdded = await _memberService.AddMemberAsync(model, ct);

            if (!isAdded)
            {
                ModelState.AddModelError(string.Empty, "Failed to add member.");
                return View(model);
            }
            else
                TempData["SuccessMessage"] = "Member added successfully.";

            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
