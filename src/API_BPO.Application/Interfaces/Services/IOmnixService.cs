using API_BPO.Application.Common;
using API_BPO.Application.DTOs.Omnix;

namespace API_BPO.Application.Interfaces.Services;

public interface IOmnixService
{
    Task<ServiceResult<OmnixLoginResponse>> LoginAsync(OmnixLoginRequest request, CancellationToken ct = default);
    Task<ServiceResult> InsertarOrdenAsync(OmnixInsertarOrdenRequest request, CancellationToken ct = default);
    Task<ServiceResult> ReprogramarOrdenAsync(OmnixReprogramarRequest request, CancellationToken ct = default);
    Task<ServiceResult> CancelarOrdenAsync(OmnixCancelarRequest request, CancellationToken ct = default);
    Task<ServiceResult> ConfirmarPickingAsync(OmnixPickingRequest request, CancellationToken ct = default);
}
