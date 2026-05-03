using API_BPO.Application.Common;
using API_BPO.Application.DTOs.Omnix;
using API_BPO.Application.Interfaces.Repositories;
using API_BPO.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace API_BPO.Application.Services;

public sealed class OmnixService(
    IOmnixRepository repository,
    ITokenService tokenService,
    ILogger<OmnixService> logger) : IOmnixService
{
    public async Task<ServiceResult<OmnixLoginResponse>> LoginAsync(OmnixLoginRequest request, CancellationToken ct = default)
    {
        try
        {
            var usuario = await repository.LoginAsync(request.Usuario, request.Clave, ct);
            if (usuario is null)
                return ServiceResult<OmnixLoginResponse>.Failure("Credenciales incorrectas.");

            var token = tokenService.GenerateToken(usuario.IdUsuario.ToString(), "Omnix", 1440);
            return ServiceResult<OmnixLoginResponse>.Success(
                new OmnixLoginResponse(token, usuario.Usuario ?? string.Empty, usuario.Perfil ?? string.Empty));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error en Login Omnix para {Usuario}", request.Usuario);
            return ServiceResult<OmnixLoginResponse>.Failure("Error interno al procesar el login.");
        }
    }

    public async Task<ServiceResult> InsertarOrdenAsync(OmnixInsertarOrdenRequest request, CancellationToken ct = default)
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
            logger.LogError(ex, "Error al insertar orden Omnix {CodigoOrden}", request.CodigoOrden);
            return ServiceResult.Failure("Error interno al insertar la orden.");
        }
    }

    public async Task<ServiceResult> ReprogramarOrdenAsync(OmnixReprogramarRequest request, CancellationToken ct = default)
    {
        try
        {
            var result = await repository.ReprogramarOrdenAsync(request, ct);
            return result > 0
                ? ServiceResult.Success("Orden reprogramada correctamente.")
                : ServiceResult.Failure("No se pudo reprogramar la orden.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al reprogramar orden {CodigoOrden}", request.CodigoOrden);
            return ServiceResult.Failure("Error interno al reprogramar la orden.");
        }
    }

    public async Task<ServiceResult> CancelarOrdenAsync(OmnixCancelarRequest request, CancellationToken ct = default)
    {
        try
        {
            var result = await repository.CancelarOrdenAsync(request, ct);
            return result > 0
                ? ServiceResult.Success("Orden cancelada correctamente.")
                : ServiceResult.Failure("No se pudo cancelar la orden.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cancelar orden {CodigoOrden}", request.CodigoOrden);
            return ServiceResult.Failure("Error interno al cancelar la orden.");
        }
    }

    public async Task<ServiceResult> ConfirmarPickingAsync(OmnixPickingRequest request, CancellationToken ct = default)
    {
        try
        {
            var result = await repository.ConfirmarPickingAsync(request, ct);
            return result > 0
                ? ServiceResult.Success("Picking confirmado correctamente.")
                : ServiceResult.Failure("No se pudo confirmar el picking.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al confirmar picking de orden {CodigoOrden}", request.CodigoOrden);
            return ServiceResult.Failure("Error interno al confirmar el picking.");
        }
    }
}
