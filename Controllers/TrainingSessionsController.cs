using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;

[Authorize]
public class TrainingSessionsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public TrainingSessionsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: TrainingSessions
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        var sessions = await _context.TrainingSessions
            .Where(s => s.UserId == userId)
            .ToListAsync();

        return View(sessions);
    }

    // GET: TrainingSessions/Details
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var userId = _userManager.GetUserId(User);

        var session = await _context.TrainingSessions
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (session == null)
            return NotFound();

        return View(session);
    }

    // GET: TrainingSessions/Create
    public IActionResult Create()
    {
        var model = new TrainingSessions
        {
            StartDateTime = DateTime.Now,
            EndDateTime = DateTime.Now.AddHours(1)
        };

        return View(model);
    }

    // POST: TrainingSessions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TrainingSessions session)
    {
        var userId = _userManager.GetUserId(User);
        session.UserId = userId!; 

        
        ModelState.Remove("User");
        ModelState.Remove("ExerciseEntries");

        if (ModelState.IsValid)
        {
            _context.Add(session);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Pomyślnie dodano sesję treningową!";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = "Nie udało się dodać sesji treningowej.";
        return View(session);
    }

    // GET: TrainingSessions/Edit
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var userId = _userManager.GetUserId(User);

        var session = await _context.TrainingSessions
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (session == null)
            return NotFound();

        return View(session);
    }

    // POST: TrainingSessions/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TrainingSessions session)
    {
        var userId = _userManager.GetUserId(User);

        if (id != session.Id)
            return NotFound();

        var original = await _context.TrainingSessions
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (original == null)
            return NotFound();

        session.UserId = userId;

        ModelState.Remove("User");
        ModelState.Remove("ExerciseEntries");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(session);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TrainingSessionExists(session.Id))
                    return NotFound();
                else
                    throw;
            }

            TempData["Success"] = "Pomyślnie zaktualizowano sesję treningową!";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = "Nie udało się zaktualizować sesji treningowej.";
        return View(session);
    }

    // GET: TrainingSessions/Delete
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var userId = _userManager.GetUserId(User);

        var session = await _context.TrainingSessions
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (session == null)
            return NotFound();

        return View(session);
    }

    // POST: TrainingSessions/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = _userManager.GetUserId(User);

        var session = await _context.TrainingSessions
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (session != null)
        {
            _context.TrainingSessions.Remove(session);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Pomyślnie usunięto sesję treningową!";
        }
        else
        {
            TempData["Error"] = "Nie udało się usunąć sesji treningowej.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool TrainingSessionExists(int id)
    {
        return _context.TrainingSessions.Any(e => e.Id == id);
    }
}
