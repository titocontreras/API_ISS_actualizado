using API_BPO.Application.DTOs.Inconcert;
using API_BPO.Domain.Entities;

namespace API_BPO.Application.Interfaces.Repositories;

public interface IInconcertRepository
{
    Task<UsuarioEntity?> LoginAsync(string usuario, string claveHash, CancellationToken ct = default);
    Task<int> InsertarOrdenAsync(InconcertInsertarOrdenRequest request, CancellationToken ct = default);
    Task<InconcertOrderEntity?> ConsultarOrdenAsync(string numeroOrden, CancellationToken ct = default);
    Task<IEnumerable<object>> ObtenerUbigeoAsync(string departamento, CancellationToken ct = default);
}
