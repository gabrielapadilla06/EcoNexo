
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoNexoWeb.Models;
using EcoNexoWeb.Data;

public class PreguntasController : Controller
{
    private readonly ApplicationDbContext _context;

    public PreguntasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PREGUNTATRIVIAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.PreguntasTrivia.ToListAsync());
    }

    // GET: PREGUNTATRIVIAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var preguntatrivia = await _context.PreguntasTrivia
            .FirstOrDefaultAsync(m => m.Id == id);
        if (preguntatrivia == null)
        {
            return NotFound();
        }

        return View(preguntatrivia);
    }

    // GET: PREGUNTATRIVIAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PREGUNTATRIVIAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,ExpedicionId,Expedicion,Enunciado,OpcionA,OpcionB,OpcionC,OpcionD,RespuestaCorrecta,Explicacion")] PreguntaTrivia preguntatrivia)
    {
        if (ModelState.IsValid)
        {
            _context.Add(preguntatrivia);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(preguntatrivia);
    }

    // GET: PREGUNTATRIVIAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var preguntatrivia = await _context.PreguntasTrivia.FindAsync(id);
        if (preguntatrivia == null)
        {
            return NotFound();
        }
        return View(preguntatrivia);
    }

    // POST: PREGUNTATRIVIAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,ExpedicionId,Expedicion,Enunciado,OpcionA,OpcionB,OpcionC,OpcionD,RespuestaCorrecta,Explicacion")] PreguntaTrivia preguntatrivia)
    {
        if (id != preguntatrivia.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(preguntatrivia);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PreguntaTriviaExists(preguntatrivia.Id))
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
        return View(preguntatrivia);
    }

    // GET: PREGUNTATRIVIAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var preguntatrivia = await _context.PreguntasTrivia
            .FirstOrDefaultAsync(m => m.Id == id);
        if (preguntatrivia == null)
        {
            return NotFound();
        }

        return View(preguntatrivia);
    }

    // POST: PREGUNTATRIVIAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var preguntatrivia = await _context.PreguntasTrivia.FindAsync(id);
        if (preguntatrivia != null)
        {
            _context.PreguntasTrivia.Remove(preguntatrivia);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PreguntaTriviaExists(int? id)
    {
        return _context.PreguntasTrivia.Any(e => e.Id == id);
    }
}
