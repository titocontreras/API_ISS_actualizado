using API_BPO.Application.Common;
using API_BPO.Application.DTOs.Inconcert;
using API_BPO.Application.Interfaces.Repositories;
using API_BPO.Application.Interfaces.Services;
using API_BPO.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace API_BPO.Application.Services;

public sealed class InconcertService(
    IInconcertRepository repository,
    ITokenService tokenService,
    ILogger<InconcertService> logger) : IInconcertService
{
    public async Task<ServiceResult<InconcertLoginResponse>> LoginAsync(InconcertLoginRequest request, CancellationToken ct = default)
    {
        try
        {
            var usuario = await repository.LoginAsync(request.Usuario, request.Clave, ct);
            if (usuario is null)
                return ServiceResult<InconcertLoginResponse>.Failure("Credenciales incorrectas.");

            var token = tokenService.GenerateToken(usuario.IdUsuario.ToString(), "Inconcert", 120);
            return ServiceResult<InconcertLoginResponse>.Success(
                new InconcertLoginResponse(token, usuario.Usuario ?? string.Empty, usuario.Perfil ?? string.Empty));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error en Login Inconcert para {Usuario}", request.Usuario);
            return ServiceResult<InconcertLoginResponse>.Failure("Error interno al procesar el login.");
        }
    }

    public async Task<ServiceResult> InsertarOrdenAsync(InconcertInsertarOrdenRequest request, CancellationToken ct = default)
    {
        try
        {
            var result = await repository.InsertarOrdenAsync(request, ct);
            return result > 0
                ? ServiceResult.Success("Orden insertada correctamente.")
                : ServiceResult.Failure("No se pudo insertar la orden.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al insertar orden Inconcert {NumeroOrden}", request.NumeroOrden);
            return ServiceResult.Failure("Error interno al insertar la orden.");
        }
    }

    public async Task<ServiceResult<InconcertOrderEntity>> ConsultarOrdenAsync(string numeroOrden, CancellationToken ct = default)
    {
        try
        {
            var orden = await repository.ConsultarOrdenAsync(numeroOrden, ct);
            return orden is not null
                ? ServiceResult<InconcertOrderEntity>.Success(orden)
                : ServiceResult<InconcertOrderEntity>.Failure("Orden no encontrada.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al consultar orden {NumeroOrden}", numeroOrden);
            return ServiceResult<InconcertOrderEntity>.Failure("Error al consultar la orden.");
        }
    }

    public async Task<ServiceResult<IEnumerable<object>>> ObtenerUbigeoAsync(string departamento, CancellationToken ct = default)
    {
        try
        {
            var ubigeo = await repository.ObtenerUbigeoAsync(departamento, ct);
            return ServiceResult<IEnumerable<object>>.Success(ubigeo);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al obtener ubigeo para {Departamento}", departamento);
            return ServiceResult<IEnumerable<object>>.Failure("Error al obtener ubigeo.");
        }
    }
}
