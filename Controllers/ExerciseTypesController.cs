using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;

[Authorize] // domyślnie wymaga logowania
public class ExerciseTypesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExerciseTypesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ExerciseTypes
    [AllowAnonymous] 
    public async Task<IActionResult> Index()
    {
        return View(await _context.ExerciseTypes.ToListAsync());
    }

    // GET: ExerciseTypes/Details
    [AllowAnonymous] 
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var exerciseType = await _context.ExerciseTypes
            .FirstOrDefaultAsync(m => m.Id == id);

        if (exerciseType == null)
            return NotFound();

        return View(exerciseType);
    }

    // GET: ExerciseTypes/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: ExerciseTypes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Name")] ExerciseTypes exerciseType)
    {
        if (ModelState.IsValid)
        {
            _context.Add(exerciseType);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Pomyślnie dodano typ ćwiczenia!";
            return RedirectToAction(nameof(Index));
        }
        TempData["Error"] = "Nie udało się dodać typu ćwiczenia.";
        return View(exerciseType);
    }

    // GET: ExerciseTypes/Edit
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var exerciseType = await _context.ExerciseTypes.FindAsync(id);
        if (exerciseType == null)
            return NotFound();

        return View(exerciseType);
    }

    // POST: ExerciseTypes/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] ExerciseTypes exerciseType)
    {
        if (id != exerciseType.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(exerciseType);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ExerciseTypeExists(exerciseType.Id))
                    return NotFound();
                else
                    throw;
            }
            TempData["Success"] = "Pomyślnie zaktualizowano ćwiczenie!";
            return RedirectToAction(nameof(Index));
        }
        TempData["Error"] = "Nie udało się zaktualizować typu ćwiczenia.";
        return View(exerciseType);
    }

    // GET: ExerciseTypes/Delete
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var exerciseType = await _context.ExerciseTypes
            .FirstOrDefaultAsync(m => m.Id == id);

        if (exerciseType == null)
            return NotFound();

        return View(exerciseType);
    }

    // POST: ExerciseTypes/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var exerciseType = await _context.ExerciseTypes.FindAsync(id);
        if (exerciseType != null)
        {
            _context.ExerciseTypes.Remove(exerciseType);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Pomyślnie usunięto typ ćwiczenia!";
        }
        else
        {
            TempData["Error"] = "Nie udało się usunąć typu ćwiczenia.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ExerciseTypeExists(int id)
    {
        return _context.ExerciseTypes.Any(e => e.Id == id);
    }
}
