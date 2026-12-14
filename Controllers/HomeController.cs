using LabVault.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabVault.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalItems = await _context.EquipmentItems.CountAsync();
            ViewBag.AvailableItems = await _context.EquipmentItems.CountAsync(e => e.IsAvailable);
            ViewBag.CategoriesCount = await _context.EquipmentItems
                .Select(e => e.Category)
                .Distinct()
                .CountAsync();

            return View();
        }
    }
}
