namespace API_BPO.Domain.Entities;

public sealed class OmnixOrderEntity
{
    public string? TipoOrden { get; set; }          // PILOTO | DDT
    public string? CodigoOrden { get; set; }
    public string? NombreCliente { get; set; }
    public string? DireccionEntrega { get; set; }
    public string? Distrito { get; set; }
    public string? Departamento { get; set; }
    public string? Telefono { get; set; }
    public string? Dni { get; set; }
    public string? FechaEntrega { get; set; }
    public string? HoraEntrega { get; set; }
    public string? Almacen { get; set; }
    public string? EstadoOrden { get; set; }
    public List<OmnixOrderItemEntity> Detalle { get; set; } = [];
}

public sealed class OmnixOrderItemEntity
{
    public string? CodigoProducto { get; set; }
    public string? DescripcionProducto { get; set; }
    public int Cantidad { get; set; }
    public string? Imei { get; set; }
    public string? NumeroSerie { get; set; }
}
