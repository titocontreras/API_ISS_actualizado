using API_BPO.Application.DTOs.Omnix;
using API_BPO.Application.Interfaces.Services;
using API_BPO.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace API_BPO.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public sealed class OmnixController(IOmnixService omnixService) : ControllerBase
{
    /// <summary>Login Omnix. Devuelve JWT válido por 24 horas.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(
        [FromBody] OmnixLoginRequest request,
        CancellationToken ct)
    {
        var result = await omnixService.LoginAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse<OmnixLoginResponse>.Ok(result.Data!))
            : Unauthorized(ApiResponse<object>.Fail(result.Message!));
    }

    /// <summary>Inserta una nueva orden de distribución (PILOTO / DDT).</summary>
    [HttpPost("orden")]
    public async Task<IActionResult> InsertarOrden(
        [FromBody] OmnixInsertarOrdenRequest request,
        CancellationToken ct)
    {
        var result = await omnixService.InsertarOrdenAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok(result.Message!))
            : BadRequest(ApiResponse.Fail(result.Message!));
    }

    /// <summary>Reprograma la fecha/hora de entrega de una orden.</summary>
    [HttpPut("orden/reprogramar")]
    public async Task<IActionResult> ReprogramarOrden(
        [FromBody] OmnixReprogramarRequest request,
        CancellationToken ct)
    {
        var result = await omnixService.ReprogramarOrdenAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok(result.Message!))
            : BadRequest(ApiResponse.Fail(result.Message!));
    }

    /// <summary>Cancela una orden existente.</summary>
    [HttpDelete("orden/cancelar")]
    public async Task<IActionResult> CancelarOrden(
        [FromBody] OmnixCancelarRequest request,
        CancellationToken ct)
    {
        var result = await omnixService.CancelarOrdenAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok(result.Message!))
            : BadRequest(ApiResponse.Fail(result.Message!));
    }

    /// <summary>Confirma el picking de equipos para una orden.</summary>
    [HttpPost("picking/confirmar")]
    public async Task<IActionResult> ConfirmarPicking(
        [FromBody] OmnixPickingRequest request,
        CancellationToken ct)
    {
        var result = await omnixService.ConfirmarPickingAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok(result.Message!))
            : BadRequest(ApiResponse.Fail(result.Message!));
    }
}
