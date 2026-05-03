using API_BPO.Application.DTOs.Inconcert;
using API_BPO.Application.Interfaces.Services;
using API_BPO.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace API_BPO.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public sealed class InconcertController(IInconcertService inconcertService) : ControllerBase
{
    /// <summary>Login Inconcert. Devuelve JWT válido por 2 horas.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(
        [FromBody] InconcertLoginRequest request,
        CancellationToken ct)
    {
        var result = await inconcertService.LoginAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse<InconcertLoginResponse>.Ok(result.Data!))
            : Unauthorized(ApiResponse<object>.Fail(result.Message!));
    }

    /// <summary>Inserta una nueva orden de entrega courier.</summary>
    [HttpPost("orden")]
    public async Task<IActionResult> InsertarOrden(
        [FromBody] InconcertInsertarOrdenRequest request,
        CancellationToken ct)
    {
        var result = await inconcertService.InsertarOrdenAsync(request, ct);
        return result.IsSuccess
            ? Ok(ApiResponse.Ok(result.Message!))
            : BadRequest(ApiResponse.Fail(result.Message!));
    }

    /// <summary>Consulta el estado de una orden por número.</summary>
    [HttpGet("orden/{numeroOrden}")]
    public async Task<IActionResult> ConsultarOrden(
        string numeroOrden,
        CancellationToken ct)
    {
        var result = await inconcertService.ConsultarOrdenAsync(numeroOrden, ct);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Data!))
            : NotFound(ApiResponse<object>.Fail(result.Message!));
    }

    /// <summary>Obtiene la lista de distritos/ubigeo por departamento. Resultado cacheado 10 minutos.</summary>
    [HttpGet("ubigeo/{departamento}")]
    [OutputCache(Duration = 600, VaryByRouteValueNames = ["departamento"])]
    public async Task<IActionResult> ObtenerUbigeo(
        string departamento,
        CancellationToken ct)
    {
        var result = await inconcertService.ObtenerUbigeoAsync(departamento, ct);
        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Data!))
            : BadRequest(ApiResponse<object>.Fail(result.Message!));
    }
}
