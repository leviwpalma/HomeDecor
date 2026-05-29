using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HomeDecor.Data;
using HomeDecor.Models;

namespace HomeDecor.Controllers
{
    public class StockController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string buscar)
        {
            ViewData["FiltroActual"] = buscar;
            var consulta = _context.STOCK.AsQueryable();

            if (!string.IsNullOrEmpty(buscar))
            {
                consulta = consulta.Where(s => s.Nombre_Producto.Contains(buscar) || s.SKU.Contains(buscar));
            }

            return View(await consulta.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var stock = await _context.STOCK.FirstOrDefaultAsync(m => m.ID == id);
            return stock == null ? NotFound() : View(stock);
        }

        public IActionResult Create()
        {
            ViewData["Categoria_ID"] = new SelectList(_context.CATEGORIA, "Categoria_ID", "Nombre_Categoria");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Nombre_Producto,SKU,Descripcion,Categoria_ID,Precio_Venta,Stock_Minimo,Stock_Maximo")] Stock stock)
        {
            if (ModelState.IsValid)
            {
                _context.Add(stock);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(stock);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var stock = await _context.STOCK.FindAsync(id);
            if (stock == null) return NotFound();
            ViewData["Categoria_ID"] = new SelectList(_context.CATEGORIA, "Categoria_ID", "Nombre_Categoria", stock.Categoria_ID);
            return View(stock);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Nombre_Producto,SKU,Descripcion,Categoria_ID,Precio_Venta,Stock_Minimo,Stock_Maximo")] Stock stock)
        {
            if (id != stock.ID) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(stock);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(stock);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var stock = await _context.STOCK.FirstOrDefaultAsync(m => m.ID == id);
            return stock == null ? NotFound() : View(stock);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stock = await _context.STOCK.FindAsync(id);
            if (stock != null) _context.STOCK.Remove(stock);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}