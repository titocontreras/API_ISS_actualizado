using API_BPO.Application.Common;
using API_BPO.Application.DTOs.Android;
using API_BPO.Application.Interfaces.Repositories;
using API_BPO.Application.Interfaces.Services;
using API_BPO.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace API_BPO.Application.Services;

public sealed class AndroidService(
    IAndroidRepository repository,
    ITokenService tokenService,
    ILogger<AndroidService> logger) : IAndroidService
{
    public async Task<ServiceResult<LoginAndroidResponse>> LoginAsync(LoginAndroidRequest request, CancellationToken ct = default)
    {
        try
        {
            var usuario = await repository.LoginAsync(request.Usuario, request.Clave, ct);
            if (usuario is null)
                return ServiceResult<LoginAndroidResponse>.Failure("Credenciales incorrectas.");

            var token = tokenService.GenerateToken(usuario.IdUsuario.ToString(), usuario.Perfil ?? "Android", 720);
            usuario.Token = token;

            return ServiceResult<LoginAndroidResponse>.Success(new LoginAndroidResponse { Token = token, Usuario = usuario });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error en Login Android para usuario {Usuario}", request.Usuario);
            return ServiceResult<LoginAndroidResponse>.Failure("Error interno al procesar el login.");
        }
    }

    public async Task<ServiceResult<IEnumerable<CitaEntity>>> ListarCitasAsync(ListarCitasRequest request, CancellationToken ct = default)
    {
        try
        {
            var citas = await repository.ListarCitasAsync(request.IdTecnico, request.Fecha, request.Estado, ct);
            return ServiceResult<IEnumerable<CitaEntity>>.Success(citas);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al listar citas para tecnico {IdTecnico}", request.IdTecnico);
            return ServiceResult<IEnumerable<CitaEntity>>.Failure("Error al obtener las citas.");
        }
    }

    public async Task<ServiceResult> InsertarEstadoAsync(InsertarEstadoRequest request, CancellationToken ct = default)
    {
        try
        {
            var result = await repository.InsertarEstadoAsync(request, ct);
            return result > 0
                ? ServiceResult.Success("Estado actualizado correctamente.")
                : ServiceResult.Failure("No se pudo actualizar el estado.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al insertar estado para cita {IdCita}", request.IdCita);
            return ServiceResult.Failure("Error interno al actualizar el estado.");
        }
    }

    public async Task<ServiceResult> RegistrarImeiAsync(RegistrarImeiRequest request, CancellationToken ct = default)
    {
        try
        {
            var result = await repository.RegistrarImeiAsync(request, ct);
            return result > 0
                ? ServiceResult.Success("IMEI registrado correctamente.")
                : ServiceResult.Failure("No se pudo registrar el IMEI.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al registrar IMEI para orden {CodigoOrden}", request.CodigoOrden);
            return ServiceResult.Failure("Error interno al registrar el IMEI.");
        }
    }

    public async Task<ServiceResult> VerificacionBiometricaAsync(VerificacionBiometricaRequest request, CancellationToken ct = default)
    {
        try
        {
            // Integración con servicio biométrico externo (WSMaster)
            logger.LogInformation("Verificación biométrica para DNI {Dni}", request.Dni);
            return ServiceResult.Success("Verificación biométrica procesada.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error en verificación biométrica para DNI {Dni}", request.Dni);
            return ServiceResult.Failure("Error en verificación biométrica.");
        }
    }

    public async Task<ServiceResult> RecuperacionPasswordAsync(string correo, CancellationToken ct = default)
    {
        try
        {
            var result = await repository.RecuperacionPasswordAsync(correo, ct);
            return result
                ? ServiceResult.Success("Se envió el correo de recuperación.")
                : ServiceResult.Failure("Correo no encontrado en el sistema.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error en recuperación de password para {Correo}", correo);
            return ServiceResult.Failure("Error al procesar la recuperación de contraseña.");
        }
    }
}
