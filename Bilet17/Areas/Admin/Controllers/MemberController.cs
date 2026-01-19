using Bilet17.Areas.Admin.ViewModels.Members;
using Bilet17.DAL;
using Bilet17.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bilet17.Utilites.Extensions;
using Bilet17.Areas.Admin.ViewModels.Positions;
using Microsoft.AspNetCore.Authorization;

namespace Bilet17.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin,Moderator")]
    public class MemberController : Controller
    {

        private readonly AppDbContext _appDbContext;
        private readonly IWebHostEnvironment _env;

        public MemberController(AppDbContext appDbContext, IWebHostEnvironment env = null)
        {
            _appDbContext = appDbContext;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Member> members = await _appDbContext.Members.Include(m=> m.Position).ToListAsync();

            return View(members);
        }

        public async Task<IActionResult> Create()
        {
            List<Position> positions = await _appDbContext.Positions.ToListAsync();

            CreateMemberVM creatememberVM = new CreateMemberVM()
            {
                Positions= positions,
            };

            return View (creatememberVM);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberVM createMemberVM)
        {
            if (!ModelState.IsValid)
            {
                createMemberVM.Positions= await _appDbContext.Positions.ToListAsync();
                return View(createMemberVM);
            }

            Member member = new Member()
            {
                FullName=createMemberVM.FullName,
                Description=createMemberVM.Description,
                PositionId=createMemberVM.PositionId,
                Image= await createMemberVM.Image.CreateFile(_env.WebRootPath, "images"),
            };


            await _appDbContext.Members.AddAsync(member);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id < 0)
            {
                return BadRequest();
            }

            var member = await _appDbContext.Members.FirstOrDefaultAsync(x => x.Id == id);

            if (member == null)
            {
                return NotFound();
            }

            UpdateMemberVM updatePositionVM = new UpdateMemberVM()
            {
                FullName = member.FullName,
                Description = member.Description,
                PositionId=member.PositionId,
                Positions=await _appDbContext.Positions.ToListAsync(),
            };

            return View(updatePositionVM);

        }


        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateMemberVM updateMemberVM)
        {
            if (!ModelState.IsValid)
            {
                updateMemberVM.Positions = await _appDbContext.Positions.ToListAsync();
                return View();
            }

            Member? member = await _appDbContext.Members.FirstOrDefaultAsync(m => m.Id == id);
            if (member == null)
            {
                return NotFound();
            }


            member.FullName = updateMemberVM.FullName;
            member.PositionId = updateMemberVM.PositionId;
            if (updateMemberVM.Image != null)
            {
                member.Image = await updateMemberVM.Image.CreateFile(_env.WebRootPath, "images");
            }
            await _appDbContext.SaveChangesAsync();


            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var member = await _appDbContext.Members.FirstOrDefaultAsync(x => x.Id == id);

            if (member == null)
            {
                return NotFound();
            }


            _appDbContext.Remove(member);

            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }


    }
}
