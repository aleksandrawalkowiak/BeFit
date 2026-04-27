using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;

[Authorize]
public class StatisticsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public StatisticsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var fourWeeksAgo = DateTime.UtcNow.AddDays(-28);

        var stats = await _context.ExerciseEntries
            .Include(e => e.ExerciseType)
            .Include(e => e.TrainingSession)
            .Where(e => e.TrainingSession.UserId == userId &&
                        e.TrainingSession.StartDateTime >= fourWeeksAgo)
            .GroupBy(e => e.ExerciseType.Name)
            .Select(g => new Statistics
            {
                ExerciseTypeName = g.Key,
                CountSessions = g.Count(),
                TotalReps = g.Sum(x => (x.Reps ?? 0) * x.Sets),
                AvgWeight = g.Average(x => x.Weight),
                MaxWeight = g.Max(x => x.Weight)
            })
            .ToListAsync();

        return View(stats);
    }
}

