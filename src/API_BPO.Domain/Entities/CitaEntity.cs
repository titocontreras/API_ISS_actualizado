namespace API_BPO.Domain.Entities;

public sealed class CitaEntity
{
    public int IdCita { get; set; }
    public string? NombreCliente { get; set; }
    public string? Direccion { get; set; }
    public string? Distrito { get; set; }
    public string? Telefono { get; set; }
    public string? Dni { get; set; }
    public string? FechaCita { get; set; }
    public string? HoraCita { get; set; }
    public string? EstadoCita { get; set; }
    public string? Tecnico { get; set; }
    public string? CodigoOrden { get; set; }
    public string? TipoServicio { get; set; }
    public string? Observacion { get; set; }
    public string? FotoUrl { get; set; }
    public string? Imei { get; set; }
    public string? NumeroSerie { get; set; }
    public string? NombreEquipo { get; set; }
    public int IdEstado { get; set; }
    public DateTime? FechaRegistro { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}
