
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoNexoWeb.Models;
using EcoNexoWeb.Data;

public class ExpedicionesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExpedicionesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: EXPEDICIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Expediciones.ToListAsync());
    }

    // GET: EXPEDICIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var expedicion = await _context.Expediciones
            .FirstOrDefaultAsync(m => m.Id == id);
        if (expedicion == null)
        {
            return NotFound();
        }

        return View(expedicion);
    }

    // GET: EXPEDICIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EXPEDICIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombre,Region,Latitud,Longitud,Dificultad,Orden,Activo")] Expedicion expedicion)
    {
        if (ModelState.IsValid)
        {
            _context.Add(expedicion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(expedicion);
    }

    // GET: EXPEDICIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var expedicion = await _context.Expediciones.FindAsync(id);
        if (expedicion == null)
        {
            return NotFound();
        }
        return View(expedicion);
    }

    // POST: EXPEDICIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nombre,Region,Latitud,Longitud,Dificultad,Orden,Activo")] Expedicion expedicion)
    {
        if (id != expedicion.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(expedicion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ExpedicionExists(expedicion.Id))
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
        return View(expedicion);
    }

    // GET: EXPEDICIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var expedicion = await _context.Expediciones
            .FirstOrDefaultAsync(m => m.Id == id);
        if (expedicion == null)
        {
            return NotFound();
        }

        return View(expedicion);
    }

    // POST: EXPEDICIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var expedicion = await _context.Expediciones.FindAsync(id);
        if (expedicion != null)
        {
            _context.Expediciones.Remove(expedicion);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ExpedicionExists(int? id)
    {
        return _context.Expediciones.Any(e => e.Id == id);
    }
}
