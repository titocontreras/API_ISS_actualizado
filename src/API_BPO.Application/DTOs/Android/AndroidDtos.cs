using API_BPO.Domain.Common;
using API_BPO.Domain.Entities;

namespace API_BPO.Application.DTOs.Android;

public sealed record LoginAndroidRequest(string Usuario, string Clave, string? Imei, string? Version);

public sealed record LoginAndroidResponse
{
    public string? Token { get; init; }
    public UsuarioEntity? Usuario { get; init; }
}

public sealed record ListarCitasRequest(string IdTecnico, string Fecha, string? Estado);

public sealed record InsertarEstadoRequest(
    int IdCita,
    int IdEstado,
    string? Observacion,
    string? FotoBase64,
    string? Imei,
    string? NumeroSerie,
    string? NombreEquipo
);

public sealed record RegistrarImeiRequest(
    string CodigoOrden,
    string Imei,
    string NumeroSerie,
    string TipoRegistro,    // PILOTO | CLARO
    string IdTecnico
);

public sealed record VerificacionBiometricaRequest(
    string Dni,
    string FingerprintBase64,
    string IdTecnico
);
