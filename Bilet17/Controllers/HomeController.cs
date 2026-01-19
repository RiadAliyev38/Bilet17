
using Bilet17.DAL;
using Bilet17.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet17.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public HomeController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IActionResult> Index()
        {
            List<Member> members = await _appDbContext.Members.Include(m=>m.Position).ToListAsync();
            return View(members);
        }

        
    }
}
