using API_BPO.Application.DTOs.Android;
using API_BPO.Application.Interfaces.Services;
using API_BPO.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace API_BPO.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AndroidController(IAndroidService androidService) : ControllerBase
{
    // ─── Autenticación ──────────────────────────────────────────────────────

    /// <summary>Login para la app Android móvil. Devuelve JWT válido por 12 horas.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginAndroidRequest request,
        CancellationToken ct)
    {
        var result = await androidService.LoginAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse<LoginAndroidResponse>.Ok(result.Data!))
            : Unauthorized(ApiResponse<object>.Fail(result.Message!));
    }

    /// <summary>Recuperación de contraseña por correo electrónico.</summary>
    [HttpPost("recuperacion-password")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> RecuperacionPassword(
        [FromQuery] string correo,
        CancellationToken ct)
    {
        var result = await androidService.RecuperacionPasswordAsync(correo, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok(result.Message!))
            : BadRequest(ApiResponse.Fail(result.Message!));
    }

    // ─── Citas ──────────────────────────────────────────────────────────────

    /// <summary>Lista las citas de un técnico por fecha.</summary>
    [HttpGet("citas")]
    [Authorize]
    public async Task<IActionResult> ListarCitas(
        [FromQuery] string idTecnico,
        [FromQuery] string fecha,
        [FromQuery] string? estado,
        CancellationToken ct)
    {
        var request = new ListarCitasRequest(idTecnico, fecha, estado);
        var result = await androidService.ListarCitasAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Data!))
            : BadRequest(ApiResponse<object>.Fail(result.Message!));
    }

    /// <summary>Inserta o actualiza el estado de una cita.</summary>
    [HttpPost("citas/estado")]
    [Authorize]
    public async Task<IActionResult> InsertarEstado(
        [FromBody] InsertarEstadoRequest request,
        CancellationToken ct)
    {
        var result = await androidService.InsertarEstadoAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok(result.Message!))
            : BadRequest(ApiResponse.Fail(result.Message!));
    }

    // ─── IMEIs ──────────────────────────────────────────────────────────────

    /// <summary>Registra un IMEI para una orden (tipo PILOTO o CLARO).</summary>
    [HttpPost("imei/registrar")]
    [Authorize]
    public async Task<IActionResult> RegistrarImei(
        [FromBody] RegistrarImeiRequest request,
        CancellationToken ct)
    {
        var result = await androidService.RegistrarImeiAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok(result.Message!))
            : BadRequest(ApiResponse.Fail(result.Message!));
    }

    // ─── Biometría ──────────────────────────────────────────────────────────

    /// <summary>Verificación biométrica de huella dactilar.</summary>
    [HttpPost("biometria/verificar")]
    [Authorize]
    public async Task<IActionResult> VerificacionBiometrica(
        [FromBody] VerificacionBiometricaRequest request,
        CancellationToken ct)
    {
        var result = await androidService.VerificacionBiometricaAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok(result.Message!))
            : BadRequest(ApiResponse.Fail(result.Message!));
    }
}
