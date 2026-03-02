using Microsoft.EntityFrameworkCore;
using fastStore.Api.Models;

namespace fastStore.Api.Data;

public class AppDbContext : DbContext

{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
    {

    }
    public DbSet<Categoria> Categorias {get;set;}
    public DbSet<Producto> Productos {get;set;}
    public DbSet<OrdenReposicion> OrdenesReposicion {get;set;}
}