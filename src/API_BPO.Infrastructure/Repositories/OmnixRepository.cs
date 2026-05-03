using API_BPO.Application.DTOs.Omnix;
using API_BPO.Application.Interfaces.Repositories;
using API_BPO.Domain.Entities;
using API_BPO.Infrastructure.Data;
using Dapper;

namespace API_BPO.Infrastructure.Repositories;

public sealed class OmnixRepository(DbConnectionFactory connectionFactory) : IOmnixRepository
{
    public async Task<UsuarioEntity?> LoginAsync(string usuario, string claveHash, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@USUARIO", usuario);
        parameters.Add("@CLAVE", claveHash);

        return await conn.QueryFirstOrDefaultAsync<UsuarioEntity>(
            "USP_OMNIX_LOGIN",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> InsertarOrdenAsync(OmnixInsertarOrdenRequest request, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@TIPO_ORDEN", request.TipoOrden);
        parameters.Add("@CODIGO_ORDEN", request.CodigoOrden);
        parameters.Add("@NOMBRE_CLIENTE", request.NombreCliente);
        parameters.Add("@DIRECCION", request.DireccionEntrega);
        parameters.Add("@DISTRITO", request.Distrito);
        parameters.Add("@DEPARTAMENTO", request.Departamento);
        parameters.Add("@TELEFONO", request.Telefono);
        parameters.Add("@DNI", request.Dni);
        parameters.Add("@FECHA_ENTREGA", request.FechaEntrega);
        parameters.Add("@HORA_ENTREGA", request.HoraEntrega);
        parameters.Add("@ALMACEN", request.Almacen);

        return await conn.ExecuteAsync(
            "USP_ALMACEN_INSERT_DISTRIBUCION_OMNIX_PILOTO",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> ReprogramarOrdenAsync(OmnixReprogramarRequest request, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@CODIGO_ORDEN", request.CodigoOrden);
        parameters.Add("@FECHA_ENTREGA", request.FechaEntrega);
        parameters.Add("@HORA_ENTREGA", request.HoraEntrega);
        parameters.Add("@MOTIVO", request.Motivo);

        return await conn.ExecuteAsync(
            "USP_OMNIX_REPROGRAMAR_ORDEN",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> CancelarOrdenAsync(OmnixCancelarRequest request, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@CODIGO_ORDEN", request.CodigoOrden);
        parameters.Add("@MOTIVO", request.Motivo);

        return await conn.ExecuteAsync(
            "USP_OMNIX_CANCELAR_ORDEN",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> ConfirmarPickingAsync(OmnixPickingRequest request, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@CODIGO_ORDEN", request.CodigoOrden);
        parameters.Add("@ID_TECNICO", request.IdTecnico);

        return await conn.ExecuteAsync(
            "USP_ALMACEN_CONFIRMAR_PICKING_OMNIX",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }
}
