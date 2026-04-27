using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class ExerciseEntriesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public ExerciseEntriesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: ExerciseEntries
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        var entries = await _context.ExerciseEntries
            .Include(e => e.ExerciseType)
            .Include(e => e.TrainingSession)
            .Where(e => e.TrainingSession.UserId == userId)
            .ToListAsync();

        return View(entries);
    }

    // GET: ExerciseEntries/Details
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var userId = _userManager.GetUserId(User);

        var entry = await _context.ExerciseEntries
            .Include(e => e.ExerciseType)
            .Include(e => e.TrainingSession)
            .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);

        if (entry == null)
            return NotFound();

        return View(entry);
    }

    // GET: ExerciseEntries/Create
    public async Task<IActionResult> Create()
    {
        var userId = _userManager.GetUserId(User);

        var sessions = await _context.TrainingSessions
            .Where(s => s.UserId == userId)
            .ToListAsync();

        ViewData["TrainingSessionId"] = new SelectList(
            sessions.Select(s => new { s.Id, Label = s.StartDateTime.ToString("g") }),
            "Id",
            "Label"
        );

        var exerciseTypes = await _context.ExerciseTypes.ToListAsync();
        ViewData["ExerciseTypeId"] = new SelectList(exerciseTypes, "Id", "Name");

        return View();
    }

    // POST: ExerciseEntries/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] ExerciseEntries entry)
    {
        var userId = _userManager.GetUserId(User);

        var session = await _context.TrainingSessions
            .FirstOrDefaultAsync(s => s.Id == entry.TrainingSessionId && s.UserId == userId);

        if (session == null)
            return Forbid();

        if (ModelState.IsValid)
        {
            _context.Add(entry);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Pomyślnie dodano ćwiczenie!";
            return RedirectToAction(nameof(Index));
        }
        TempData["Error"] = "Nie udało się dodać ćwiczenia.";

        var sessions = await _context.TrainingSessions
            .Where(s => s.UserId == userId)
            .ToListAsync();

        ViewData["TrainingSessionId"] = new SelectList(
            sessions.Select(s => new { s.Id, Label = s.StartDateTime.ToString("g") }),
            "Id",
            "Label",
            entry.TrainingSessionId
        );

        var exerciseTypes = await _context.ExerciseTypes.ToListAsync();
        ViewData["ExerciseTypeId"] = new SelectList(exerciseTypes, "Id", "Name", entry.ExerciseTypeId);

        return View(entry);
    }

    // GET: ExerciseEntries/Edit
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var userId = _userManager.GetUserId(User);

        var entry = await _context.ExerciseEntries
            .Include(e => e.TrainingSession)
            .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);

        if (entry == null)
            return NotFound();

        var sessions = await _context.TrainingSessions
            .Where(s => s.UserId == userId)
            .ToListAsync();

        ViewData["TrainingSessionId"] = new SelectList(
            sessions.Select(s => new { s.Id, Label = s.StartDateTime.ToString("g") }),
            "Id",
            "Label",
            entry.TrainingSessionId
        );

        var exerciseTypes = await _context.ExerciseTypes.ToListAsync();
        ViewData["ExerciseTypeId"] = new SelectList(exerciseTypes, "Id", "Name", entry.ExerciseTypeId);

        return View(entry);
    }

    // POST: ExerciseEntries/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] ExerciseEntries entry)
    {
        var userId = _userManager.GetUserId(User);

        var original = await _context.ExerciseEntries
            .Include(e => e.TrainingSession)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);

        if (original == null)
            return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(entry);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Pomyślnie zaktualizowano ćwiczenie!";
            return RedirectToAction(nameof(Index));
        }
        TempData["Error"] = "Nie udało się zaktualizować ćwiczenia.";

        return View(entry);
    }

    // GET: ExerciseEntries/Delete
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var userId = _userManager.GetUserId(User);

        var entry = await _context.ExerciseEntries
            .Include(e => e.ExerciseType)
            .Include(e => e.TrainingSession)
            .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);

        if (entry == null)
            return NotFound();

        return View(entry);
    }

    // POST: ExerciseEntries/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = _userManager.GetUserId(User);

        var entry = await _context.ExerciseEntries
            .Include(e => e.TrainingSession)
            .FirstOrDefaultAsync(e => e.Id == id && e.TrainingSession.UserId == userId);

        if (entry != null)
        {
            _context.ExerciseEntries.Remove(entry);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Pomyślnie usunięto ćwiczenie!";
        }
        else
        {
            TempData["Error"] = "Nie udało się usunąć ćwiczenia.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ExerciseEntryExists(int id)
    {
        return _context.ExerciseEntries.Any(e => e.Id == id);
    }
}

