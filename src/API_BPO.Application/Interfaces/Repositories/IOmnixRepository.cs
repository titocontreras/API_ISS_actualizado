using API_BPO.Application.DTOs.Omnix;
using API_BPO.Domain.Entities;

namespace API_BPO.Application.Interfaces.Repositories;

public interface IOmnixRepository
{
    Task<UsuarioEntity?> LoginAsync(string usuario, string claveHash, CancellationToken ct = default);
    Task<int> InsertarOrdenAsync(OmnixInsertarOrdenRequest request, CancellationToken ct = default);
    Task<int> ReprogramarOrdenAsync(OmnixReprogramarRequest request, CancellationToken ct = default);
    Task<int> CancelarOrdenAsync(OmnixCancelarRequest request, CancellationToken ct = default);
    Task<int> ConfirmarPickingAsync(OmnixPickingRequest request, CancellationToken ct = default);
}
