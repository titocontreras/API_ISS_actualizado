namespace API_BPO.Domain.Entities;

public sealed class InconcertOrderEntity
{
    public string? NumeroOrden { get; set; }
    public string? TipoOrden { get; set; }
    public string? NombreCliente { get; set; }
    public string? DireccionEntrega { get; set; }
    public string? Ubigeo { get; set; }
    public string? Departamento { get; set; }
    public string? Provincia { get; set; }
    public string? Distrito { get; set; }
    public string? Telefono { get; set; }
    public string? Dni { get; set; }
    public string? FechaEntrega { get; set; }
    public string? Almacen { get; set; }
    public string? EstadoOrden { get; set; }
    public List<InconcertOrderItemEntity> Detalle { get; set; } = [];
}

public sealed class InconcertOrderItemEntity
{
    public string? CodigoProducto { get; set; }
    public string? Descripcion { get; set; }
    public int Cantidad { get; set; }
    public string? Imei { get; set; }
}
