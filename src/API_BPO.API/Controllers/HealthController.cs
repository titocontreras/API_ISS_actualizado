using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace API_BPO.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    /// <summary>Verificación rápida de vida del servicio.</summary>
    [HttpGet("ping")]
    public IActionResult Ping() => Ok(new { status = "alive", utc = DateTime.UtcNow });
}
