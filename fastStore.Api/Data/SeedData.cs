using System.Text.Json;
using fastStore.Api.Models;

namespace fastStore.Api.Data;

public static class SeedData
{
    private class ProductoJson
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
    }

    public static void Inicializar(AppDbContext context)
    {
        if (context.Productos.Any())
            return;

        var ruta = Path.Combine(AppContext.BaseDirectory, "DataSeed", "productos.json");
        if (!File.Exists(ruta))
            return;

        var json = File.ReadAllText(ruta);
        var productosJson = JsonSerializer.Deserialize<List<ProductoJson>>(json) ?? new();

        // Crear categorías únicas por nombre
        var categoriasPorNombre = productosJson
            .Select(p => p.CategoriaNombre)
            .Distinct()
            .ToList();

        var categorias = categoriasPorNombre
            .Select(nombre => new Categoria { Nombre = nombre })
            .ToList();

        context.Categorias.AddRange(categorias);
        context.SaveChanges();

        // Mapa nombre -> id
        var mapaCategorias = context.Categorias
            .ToDictionary(c => c.Nombre, c => c.Id);

        var productos = productosJson.Select(p => new Producto
        {
            Nombre = p.Nombre,
            Precio = p.Precio,
            StockActual = p.StockActual,
            StockMinimo = p.StockMinimo,
            CategoriaId = mapaCategorias[p.CategoriaNombre]
        }).ToList();

        context.Productos.AddRange(productos);
        context.SaveChanges();
    }
}