using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillNavigator.Data;
using SkillNavigator.Models;
using System.Security.Claims;

namespace SkillNavigator.Controllers
{
    public class RoadmapController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoadmapController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Roadmap?careerId=1
        public async Task<IActionResult> Index(int careerId)
        {
            var career = await _context.CareerPaths
                .FirstOrDefaultAsync(c => c.Id == careerId);

            if (career == null)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var steps = await _context.RoadmapSteps
                .Where(r => r.CareerPathId == careerId)
                .ToListAsync();

            var progressRecords = await _context.UserProgress
                .Where(p => p.UserId == userId)
                .ToListAsync();

            int completed = 0;

            foreach (var step in steps)
            {
                var progress = progressRecords
                    .FirstOrDefault(p => p.RoadmapStepId == step.Id && p.IsCompleted);

                if (progress != null)
                    completed++;
            }

            int totalSteps = steps.Count;
            int progressPercent = totalSteps == 0 ? 0 : (completed * 100) / totalSteps;

            ViewBag.Progress = progressPercent;
            ViewBag.CareerName = career.CareerName;
            ViewBag.CareerId = careerId;
            ViewBag.CompletedSteps = progressRecords;

            return View(steps);
        }

        // GET: Roadmap/Create
        public IActionResult Create(int careerId)
        {
            ViewBag.CareerId = careerId;
            return View();
        }

        // POST: Roadmap/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StepName,CareerPathId")] RoadmapStep roadmapStep)
        {
            if (ModelState.IsValid)
            {
                _context.Add(roadmapStep);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { careerId = roadmapStep.CareerPathId });
            }

            return View(roadmapStep);
        }

        // GET: Roadmap/Edit
        public async Task<IActionResult> Edit(int id)
        {
            var roadmapStep = await _context.RoadmapSteps.FindAsync(id);

            if (roadmapStep == null)
                return NotFound();

            return View(roadmapStep);
        }

        // POST: Roadmap/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RoadmapStep roadmapStep)
        {
            if (id != roadmapStep.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(roadmapStep);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { careerId = roadmapStep.CareerPathId });
            }

            return View(roadmapStep);
        }

        // GET: Roadmap/Delete
        public async Task<IActionResult> Delete(int id)
        {
            var roadmapStep = await _context.RoadmapSteps
                .FirstOrDefaultAsync(m => m.Id == id);

            if (roadmapStep == null)
                return NotFound();

            return View(roadmapStep);
        }

        // POST: Roadmap/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var roadmapStep = await _context.RoadmapSteps.FindAsync(id);

            if (roadmapStep != null)
            {
                int careerId = roadmapStep.CareerPathId;

                _context.RoadmapSteps.Remove(roadmapStep);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { careerId = careerId });
            }

            return RedirectToAction("Index", "Career");
        }

        private bool RoadmapStepExists(int id)
        {
            return _context.RoadmapSteps.Any(e => e.Id == id);
        }

        // Toggle step completion
        [HttpPost]
        public async Task<IActionResult> ToggleComplete(int stepId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var progress = await _context.UserProgress
                .FirstOrDefaultAsync(p => p.UserId == userId && p.RoadmapStepId == stepId);

            if (progress == null)
            {
                progress = new UserProgress
                {
                    UserId = userId,
                    RoadmapStepId = stepId,
                    IsCompleted = true
                };

                _context.UserProgress.Add(progress);
            }
            else
            {
                progress.IsCompleted = !progress.IsCompleted;
            }

            await _context.SaveChangesAsync();

            var step = await _context.RoadmapSteps.FindAsync(stepId);

            if (step == null)
                return NotFound();

            return RedirectToAction(nameof(Index), new { careerId = step.CareerPathId });
        }
    }
}