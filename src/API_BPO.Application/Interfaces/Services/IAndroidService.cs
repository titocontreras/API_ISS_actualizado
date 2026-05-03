using API_BPO.Application.Common;
using API_BPO.Application.DTOs.Android;
using API_BPO.Domain.Entities;

namespace API_BPO.Application.Interfaces.Services;

public interface IAndroidService
{
    Task<ServiceResult<LoginAndroidResponse>> LoginAsync(LoginAndroidRequest request, CancellationToken ct = default);
    Task<ServiceResult<IEnumerable<CitaEntity>>> ListarCitasAsync(ListarCitasRequest request, CancellationToken ct = default);
    Task<ServiceResult> InsertarEstadoAsync(InsertarEstadoRequest request, CancellationToken ct = default);
    Task<ServiceResult> RegistrarImeiAsync(RegistrarImeiRequest request, CancellationToken ct = default);
    Task<ServiceResult> VerificacionBiometricaAsync(VerificacionBiometricaRequest request, CancellationToken ct = default);
    Task<ServiceResult> RecuperacionPasswordAsync(string correo, CancellationToken ct = default);
}
