using API_BPO.Application.DTOs.Android;
using API_BPO.Application.Interfaces.Repositories;
using API_BPO.Domain.Entities;
using API_BPO.Infrastructure.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace API_BPO.Infrastructure.Repositories;

public sealed class AndroidRepository(DbConnectionFactory connectionFactory) : IAndroidRepository
{
    public async Task<UsuarioEntity?> LoginAsync(string usuario, string claveHash, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@USUARIO", usuario);
        parameters.Add("@CLAVE", claveHash);

        return await conn.QueryFirstOrDefaultAsync<UsuarioEntity>(
            "USP_BIOMOVIL_LOGIN",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CitaEntity>> ListarCitasAsync(
        string idTecnico, string fecha, string? estado, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@ID_TECNICO", idTecnico);
        parameters.Add("@FECHA", fecha);
        parameters.Add("@ESTADO", estado);

        return await conn.QueryAsync<CitaEntity>(
            "USP_BIOMOVIL_LISTARCITAS",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> InsertarEstadoAsync(InsertarEstadoRequest request, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@ID_CITA", request.IdCita);
        parameters.Add("@ID_ESTADO", request.IdEstado);
        parameters.Add("@OBSERVACION", request.Observacion);
        parameters.Add("@FOTO", request.FotoBase64);
        parameters.Add("@IMEI", request.Imei);
        parameters.Add("@NRO_SERIE", request.NumeroSerie);
        parameters.Add("@NOMBRE_EQUIPO", request.NombreEquipo);

        return await conn.ExecuteAsync(
            "USP_BIOMOVIL_INSERTARESTADO",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> RegistrarImeiAsync(RegistrarImeiRequest request, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@CODIGO_ORDEN", request.CodigoOrden);
        parameters.Add("@IMEI", request.Imei);
        parameters.Add("@NRO_SERIE", request.NumeroSerie);
        parameters.Add("@TIPO_REGISTRO", request.TipoRegistro);
        parameters.Add("@ID_TECNICO", request.IdTecnico);

        var sp = request.TipoRegistro?.ToUpperInvariant() switch
        {
            "CLARO" => "USP_BIOMOVIL_REGISTRAR_IMEIS_CLARO",
            _ => "USP_BIOMOVIL_REGISTRAR_IMEIS_OMNIX_PILOTO"
        };

        return await conn.ExecuteAsync(sp, parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<bool> RecuperacionPasswordAsync(string correo, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@CORREO", correo);
        var result = await conn.ExecuteScalarAsync<int>(
            "USP_BIOMOVIL_RECUPERACION_PASSWORD",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
        return result > 0;
    }
}
