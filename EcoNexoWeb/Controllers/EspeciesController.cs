
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoNexoWeb.Models;
using EcoNexoWeb.Data;

public class EspeciesController : Controller
{
    private readonly ApplicationDbContext _context;

    public EspeciesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ESPECIES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Especies.ToListAsync());
    }

    // GET: ESPECIES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var especie = await _context.Especies
            .FirstOrDefaultAsync(m => m.Id == id);
        if (especie == null)
        {
            return NotFound();
        }

        return View(especie);
    }

    // GET: ESPECIES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ESPECIES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,NombreCientifico,FotoUrl,Habitat,EstadoConservacion")] Especie especie)
    {
        if (ModelState.IsValid)
        {
            _context.Add(especie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(especie);
    }

    // GET: ESPECIES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var especie = await _context.Especies.FindAsync(id);
        if (especie == null)
        {
            return NotFound();
        }
        return View(especie);
    }

    // POST: ESPECIES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nombre,NombreCientifico,FotoUrl,Habitat,EstadoConservacion")] Especie especie)
    {
        if (id != especie.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(especie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EspecieExists(especie.Id))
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
        return View(especie);
    }

    // GET: ESPECIES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var especie = await _context.Especies
            .FirstOrDefaultAsync(m => m.Id == id);
        if (especie == null)
        {
            return NotFound();
        }

        return View(especie);
    }

    // POST: ESPECIES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var especie = await _context.Especies.FindAsync(id);
        if (especie != null)
        {
            _context.Especies.Remove(especie);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EspecieExists(int? id)
    {
        return _context.Especies.Any(e => e.Id == id);
    }
}
