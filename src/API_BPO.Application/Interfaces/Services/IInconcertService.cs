using API_BPO.Application.Common;
using API_BPO.Application.DTOs.Inconcert;
using API_BPO.Domain.Entities;

namespace API_BPO.Application.Interfaces.Services;

public interface IInconcertService
{
    Task<ServiceResult<InconcertLoginResponse>> LoginAsync(InconcertLoginRequest request, CancellationToken ct = default);
    Task<ServiceResult> InsertarOrdenAsync(InconcertInsertarOrdenRequest request, CancellationToken ct = default);
    Task<ServiceResult<InconcertOrderEntity>> ConsultarOrdenAsync(string numeroOrden, CancellationToken ct = default);
    Task<ServiceResult<IEnumerable<object>>> ObtenerUbigeoAsync(string departamento, CancellationToken ct = default);
}
