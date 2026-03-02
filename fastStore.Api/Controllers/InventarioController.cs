using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using fastStore.Api.Data;

namespace fastStore.Api.Controllers;

[ApiController]
[Route("api/inventario")]

public class InventarioController : ControllerBase
{
    private readonly AppDbContext _context;

    public InventarioController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerInventario()
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .Select(p => new
            {
                p.Id,
                p.Nombre,
                p.Precio,
                p.StockActual,
                p.StockMinimo,
                categoria = p.Categoria!.Nombre
            })
            .ToListAsync();

        return Ok(productos);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> ObtenerStockBajo()
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.StockActual < p.StockMinimo)
            .Select(p => new
            {
                p.Id,
                p.Nombre,
                p.Precio,
                p.StockActual,
                p.StockMinimo,
                categoria = p.Categoria!.Nombre
            })
            .ToListAsync();

        return Ok(productos);
    }
}