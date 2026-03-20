using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SkillNavigator.Data;
using SkillNavigator.Models;

namespace SkillNavigator.Controllers
{
    [Authorize]
    public class CareerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CareerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var careers = _context.CareerPaths.ToList();
            return View(careers);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(CareerPath career)
        {
            _context.CareerPaths.Add(career);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var career = await _context.CareerPaths.FindAsync(id);

            if (career == null)
            {
                return NotFound();
            }

            return View(career);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, CareerPath career)
        {
            if (id != career.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(career);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(career);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var career = await _context.CareerPaths.FindAsync(id);

            if (career == null)
            {
                return NotFound();
            }

            return View(career);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var career = await _context.CareerPaths.FindAsync(id);

            if (career != null)
            {
                _context.CareerPaths.Remove(career);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}