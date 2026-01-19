using Bilet17.Areas.Admin.ViewModels.Positions;
using Bilet17.DAL;
using Bilet17.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet17.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Moderator")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public PositionController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IActionResult> Index()
        {
            List<Position> positions = await _appDbContext.Positions.ToListAsync();
            return View(positions);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreatePositionVM createPositionVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            Position position = new Position()
            {
                Name = createPositionVM.Name,
            };

            var dbposition = await _appDbContext.Positions.ToListAsync();

            if (await _appDbContext.Positions.AnyAsync(p => p.Name == createPositionVM.Name))
            {
                ModelState.AddModelError("Name", "Bu ad movcuddur");
                return View(createPositionVM);
            }

            await _appDbContext.AddAsync(position);

            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int? id)
        {
            if(id == null|| id<0)
            {
                return BadRequest();
            }

            var position = await _appDbContext.Positions.FirstOrDefaultAsync(x => x.Id == id);

            if (position == null)
            {
                return NotFound();
            }

            UpdatePositionVM updatePositionVM = new UpdatePositionVM() 
            { 
                Name=position.Name,
            };

            return View(updatePositionVM);

        }


        [HttpPost]
        public async Task<IActionResult> Update(int? id , UpdatePositionVM updatePositionVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var dbposition = await _appDbContext.Positions.FirstOrDefaultAsync(p=>p.Id== id);

            if(dbposition == null)
            {
                return NotFound();
            }

            if(await _appDbContext.Positions.AnyAsync(p => p.Name == updatePositionVM.Name  && p.Id == dbposition.Id))
            {
                ModelState.AddModelError("Name", "Bu ad movcuddur");
                return View(updatePositionVM);
            }

            dbposition.Name = updatePositionVM.Name;


            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Delete(int? id)
        {
            var position = await _appDbContext.Positions.FirstOrDefaultAsync(x => x.Id == id);

            if (position == null)
            {
                return NotFound();
            }
           

            _appDbContext.Remove(position);

            await _appDbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }



    }
}
