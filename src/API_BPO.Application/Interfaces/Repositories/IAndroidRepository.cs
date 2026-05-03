using API_BPO.Application.Common;
using API_BPO.Application.DTOs.Android;
using API_BPO.Domain.Entities;

namespace API_BPO.Application.Interfaces.Repositories;

public interface IAndroidRepository
{
    Task<UsuarioEntity?> LoginAsync(string usuario, string claveHash, CancellationToken ct = default);
    Task<IEnumerable<CitaEntity>> ListarCitasAsync(string idTecnico, string fecha, string? estado, CancellationToken ct = default);
    Task<int> InsertarEstadoAsync(InsertarEstadoRequest request, CancellationToken ct = default);
    Task<int> RegistrarImeiAsync(RegistrarImeiRequest request, CancellationToken ct = default);
    Task<bool> RecuperacionPasswordAsync(string correo, CancellationToken ct = default);
}
