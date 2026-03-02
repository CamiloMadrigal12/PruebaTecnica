namespace fastStore.Api.Models;

public class OrdenReposicion
{
    public int Id {get;set;}
    public int ProductoId {get;set;}
    public Producto? Producto {get;set;}
    public DateTime FechaSolicitud {get;set;} = DateTime.UtcNow;
    public int Cantidad {get;set;}
    public string Estado  {get;set;} = "Pendiente";
}