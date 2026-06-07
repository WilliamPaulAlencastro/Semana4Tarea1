
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionDevoluciones.Data;

public class DevolucionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public DevolucionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: DEVOLUCIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Devoluciones.ToListAsync());
    }

    // GET: DEVOLUCIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var devolucion = await _context.Devoluciones
            .FirstOrDefaultAsync(m => m.Id == id);
        if (devolucion == null)
        {
            return NotFound();
        }

        return View(devolucion);
    }

    // GET: DEVOLUCIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DEVOLUCIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,PedidoId,FechaDevolucion,Motivo,Estado,Pedido")] Devolucion devolucion)
    {
        if (ModelState.IsValid)
        {
            _context.Add(devolucion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(devolucion);
    }

    // GET: DEVOLUCIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var devolucion = await _context.Devoluciones.FindAsync(id);
        if (devolucion == null)
        {
            return NotFound();
        }
        return View(devolucion);
    }

    // POST: DEVOLUCIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,PedidoId,FechaDevolucion,Motivo,Estado,Pedido")] Devolucion devolucion)
    {
        if (id != devolucion.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(devolucion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DevolucionExists(devolucion.Id))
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
        return View(devolucion);
    }

    // GET: DEVOLUCIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var devolucion = await _context.Devoluciones
            .FirstOrDefaultAsync(m => m.Id == id);
        if (devolucion == null)
        {
            return NotFound();
        }

        return View(devolucion);
    }

    // POST: DEVOLUCIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var devolucion = await _context.Devoluciones.FindAsync(id);
        if (devolucion != null)
        {
            _context.Devoluciones.Remove(devolucion);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DevolucionExists(int? id)
    {
        return _context.Devoluciones.Any(e => e.Id == id);
    }
}
