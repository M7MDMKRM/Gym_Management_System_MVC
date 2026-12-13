using GymManagementG04.Services.Interfaces;
using GymManagementG04.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Gym.Services.Interfaces;
using MVC_Gym.ViewModels.Members;

namespace GymManagementG04.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }

        // GET BaseUrl/Member/Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        // GET BaseUrl/Member/Details/1
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        // GET BaseUrl/Member/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "A Member with this email or phone number exist Or Member is Not Old Enough");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Create Successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo))
                return NotFound();

            var file = _attachmentService.GetFile(photo, "MembersPictures");
            if (file is null)
                return NotFound();

            return File(file.Value.FileStream, file.Value.ContentType);
        }
    }
}