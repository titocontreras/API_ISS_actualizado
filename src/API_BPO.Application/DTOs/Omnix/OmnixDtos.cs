namespace API_BPO.Application.DTOs.Omnix;

public sealed record OmnixLoginRequest(string Usuario, string Clave);

public sealed record OmnixLoginResponse(string Token, string Usuario, string Perfil);

public sealed record OmnixInsertarOrdenRequest
{
    public string? TipoOrden { get; init; }
    public string? CodigoOrden { get; init; }
    public string? NombreCliente { get; init; }
    public string? DireccionEntrega { get; init; }
    public string? Distrito { get; init; }
    public string? Departamento { get; init; }
    public string? Telefono { get; init; }
    public string? Dni { get; init; }
    public string? FechaEntrega { get; init; }
    public string? HoraEntrega { get; init; }
    public string? Almacen { get; init; }
    public List<OmnixItemDto> Detalle { get; init; } = [];
}

public sealed record OmnixItemDto(
    string? CodigoProducto,
    string? Descripcion,
    int Cantidad,
    string? Imei,
    string? NumeroSerie
);

public sealed record OmnixReprogramarRequest(
    string CodigoOrden,
    string FechaEntrega,
    string HoraEntrega,
    string Motivo
);

public sealed record OmnixCancelarRequest(string CodigoOrden, string Motivo);

public sealed record OmnixPickingRequest(
    string CodigoOrden,
    string IdTecnico,
    List<OmnixPickingItemDto> Items
);

public sealed record OmnixPickingItemDto(
    string CodigoProducto,
    string Imei,
    string NumeroSerie
);
