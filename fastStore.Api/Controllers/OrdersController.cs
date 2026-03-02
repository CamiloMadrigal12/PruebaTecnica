using Microsoft.AspNetCore.Mvc;
using fastStore.Api.Data;
using fastStore.Api.DTOs;
using fastStore.Api.Models;

namespace fastStore.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CrearOrden([FromBody] CreateOrderDto dto)
    {
        if (dto.Cantidad <= 0)
            return BadRequest(new { mensaje = "La cantidad debe ser mayor a 0." });

        var productoExiste = await _context.Productos.FindAsync(dto.ProductoId);
        if (productoExiste == null)
            return NotFound(new { mensaje = "El producto no existe." });

        productoExiste.StockActual += dto.Cantidad;

        var nuevaOrden = new OrdenReposicion
        {
            ProductoId = dto.ProductoId,
            Cantidad = dto.Cantidad,
            FechaSolicitud = DateTime.UtcNow,
            Estado = "Completada"
        };

        _context.OrdenesReposicion.Add(nuevaOrden);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            nuevaOrden.Id,
            nuevaOrden.ProductoId,
            nuevaOrden.Cantidad,
            nuevaOrden.Estado,
            nuevaOrden.FechaSolicitud
        });
    }
}