using LabVault.Data;
using LabVault.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabVault.Controllers
{
    [Authorize]
    public class EquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // READ: Accessible to both Admin and User
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var items = await _context.EquipmentItems
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
            return View(items);
        }

        // READ DETAILS: Accessible to both Admin and User
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.EquipmentItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // CREATE: Admin only
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(EquipmentItem item)
        {
            if (!ModelState.IsValid)
                return View(item);

            item.CreatedAt = DateTime.UtcNow;
            _context.EquipmentItems.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: Admin only
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.EquipmentItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, EquipmentItem item)
        {
            if (id != item.Id) return BadRequest();
            if (!ModelState.IsValid) return View(item);

            var existing = await _context.EquipmentItems.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = item.Name;
            existing.Category = item.Category;
            existing.SerialNumber = item.SerialNumber;
            existing.Quantity = item.Quantity;
            existing.Condition = item.Condition;
            existing.IsAvailable = item.IsAvailable;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DELETE: Admin only
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.EquipmentItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.EquipmentItems.FindAsync(id);
            if (item != null)
            {
                _context.EquipmentItems.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // AJAX ENDPOINT 1: Quick Add without page refresh (Admin only)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuickAdd([FromBody] EquipmentItem item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Please fill in all required fields correctly." });
            }

            item.CreatedAt = DateTime.UtcNow;
            _context.EquipmentItems.Add(item);
            await _context.SaveChangesAsync();

            return Json(new
            {
                id = item.Id,
                name = item.Name,
                category = item.Category,
                serialNumber = item.SerialNumber,
                quantity = item.Quantity,
                condition = item.Condition,
                isAvailable = item.IsAvailable
            });
        }

        // AJAX ENDPOINT 2: Quick Delete without page refresh (Admin only)
        [HttpDelete]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuickDelete(int id)
        {
            var item = await _context.EquipmentItems.FindAsync(id);
            if (item == null)
                return NotFound(new { message = "Equipment item not found." });

            _context.EquipmentItems.Remove(item);
            await _context.SaveChangesAsync();
            return Json(new { success = true, id });
        }
    }
}
