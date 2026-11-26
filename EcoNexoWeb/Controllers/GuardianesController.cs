
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoNexoWeb.Models;
using EcoNexoWeb.Data;

public class GuardianesController : Controller
{
    private readonly ApplicationDbContext _context;

    public GuardianesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: GUARDIANS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Guardianes.ToListAsync());
    }

    // GET: GUARDIANS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var guardian = await _context.Guardianes
            .FirstOrDefaultAsync(m => m.Id == id);
        if (guardian == null)
        {
            return NotFound();
        }

        return View(guardian);
    }

    // GET: GUARDIANS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: GUARDIANS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Alias,Avatar,Semillas,Nivel,Activo,UsuarioId")] Guardian guardian)
    {
        if (ModelState.IsValid)
        {
            _context.Add(guardian);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(guardian);
    }

    // GET: GUARDIANS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var guardian = await _context.Guardianes.FindAsync(id);
        if (guardian == null)
        {
            return NotFound();
        }
        return View(guardian);
    }

    // POST: GUARDIANS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Alias,Avatar,Semillas,Nivel,Activo,UsuarioId")] Guardian guardian)
    {
        if (id != guardian.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(guardian);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GuardianExists(guardian.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(guardian);
    }

    // GET: GUARDIANS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var guardian = await _context.Guardianes
            .FirstOrDefaultAsync(m => m.Id == id);
        if (guardian == null)
        {
            return NotFound();
        }

        return View(guardian);
    }

    // POST: GUARDIANS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var guardian = await _context.Guardianes.FindAsync(id);
        if (guardian != null)
        {
            _context.Guardianes.Remove(guardian);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool GuardianExists(int? id)
    {
        return _context.Guardianes.Any(e => e.Id == id);
    }
}
