
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoNexoWeb.Models;
using EcoNexoWeb.Data;

public class DesafiosController : Controller
{
    private readonly ApplicationDbContext _context;

    public DesafiosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: DESAFIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Desafios.ToListAsync());
    }

    // GET: DESAFIOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var desafio = await _context.Desafios
            .FirstOrDefaultAsync(m => m.Id == id);
        if (desafio == null)
        {
            return NotFound();
        }

        return View(desafio);
    }

    // GET: DESAFIOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DESAFIOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,ExpedicionId,Expedicion,Escenario,Explicacion,EsRetoDiario,Opciones")] Desafio desafio)
    {
        if (ModelState.IsValid)
        {
            _context.Add(desafio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(desafio);
    }

    // GET: DESAFIOS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var desafio = await _context.Desafios.FindAsync(id);
        if (desafio == null)
        {
            return NotFound();
        }
        return View(desafio);
    }

    // POST: DESAFIOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,ExpedicionId,Expedicion,Escenario,Explicacion,EsRetoDiario,Opciones")] Desafio desafio)
    {
        if (id != desafio.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(desafio);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DesafioExists(desafio.Id))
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
        return View(desafio);
    }

    // GET: DESAFIOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var desafio = await _context.Desafios
            .FirstOrDefaultAsync(m => m.Id == id);
        if (desafio == null)
        {
            return NotFound();
        }

        return View(desafio);
    }

    // POST: DESAFIOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var desafio = await _context.Desafios.FindAsync(id);
        if (desafio != null)
        {
            _context.Desafios.Remove(desafio);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DesafioExists(int? id)
    {
        return _context.Desafios.Any(e => e.Id == id);
    }
}
