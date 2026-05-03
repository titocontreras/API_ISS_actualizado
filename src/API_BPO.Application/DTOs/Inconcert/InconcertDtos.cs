namespace API_BPO.Application.DTOs.Inconcert;

public sealed record InconcertLoginRequest(string Usuario, string Clave);

public sealed record InconcertLoginResponse(string Token, string Usuario, string Perfil);

public sealed record InconcertInsertarOrdenRequest
{
    public string? NumeroOrden { get; init; }
    public string? TipoOrden { get; init; }
    public string? NombreCliente { get; init; }
    public string? DireccionEntrega { get; init; }
    public string? Ubigeo { get; init; }
    public string? Departamento { get; init; }
    public string? Provincia { get; init; }
    public string? Distrito { get; init; }
    public string? Telefono { get; init; }
    public string? Dni { get; init; }
    public string? FechaEntrega { get; init; }
    public string? Almacen { get; init; }
    public List<InconcertItemDto> Detalle { get; init; } = [];
}

public sealed record InconcertItemDto(
    string? CodigoProducto,
    string? Descripcion,
    int Cantidad,
    string? Imei
);

public sealed record ConsultarOrdenRequest(string NumeroOrden);
