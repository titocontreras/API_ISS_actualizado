using API_BPO.Application.DTOs.Inconcert;
using API_BPO.Application.Interfaces.Repositories;
using API_BPO.Domain.Entities;
using API_BPO.Infrastructure.Data;
using Dapper;

namespace API_BPO.Infrastructure.Repositories;

public sealed class InconcertRepository(DbConnectionFactory connectionFactory) : IInconcertRepository
{
    public async Task<UsuarioEntity?> LoginAsync(string usuario, string claveHash, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@USUARIO", usuario);
        parameters.Add("@CLAVE", claveHash);

        return await conn.QueryFirstOrDefaultAsync<UsuarioEntity>(
            "USP_INCONCERT_LOGIN",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> InsertarOrdenAsync(InconcertInsertarOrdenRequest request, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@NUMERO_ORDEN", request.NumeroOrden);
        parameters.Add("@TIPO_ORDEN", request.TipoOrden);
        parameters.Add("@NOMBRE_CLIENTE", request.NombreCliente);
        parameters.Add("@DIRECCION", request.DireccionEntrega);
        parameters.Add("@UBIGEO", request.Ubigeo);
        parameters.Add("@DEPARTAMENTO", request.Departamento);
        parameters.Add("@PROVINCIA", request.Provincia);
        parameters.Add("@DISTRITO", request.Distrito);
        parameters.Add("@TELEFONO", request.Telefono);
        parameters.Add("@DNI", request.Dni);
        parameters.Add("@FECHA_ENTREGA", request.FechaEntrega);
        parameters.Add("@ALMACEN", request.Almacen);

        return await conn.ExecuteAsync(
            "USP_POSTAS_COURIER_INSERTAR_CON_DETALLE_WS",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<InconcertOrderEntity?> ConsultarOrdenAsync(string numeroOrden, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@NUMERO_ORDEN", numeroOrden);

        return await conn.QueryFirstOrDefaultAsync<InconcertOrderEntity>(
            "USP_INCONCERT_CONSULTAR_ORDEN",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<object>> ObtenerUbigeoAsync(string departamento, CancellationToken ct = default)
    {
        await using var conn = await connectionFactory.CreateBpoConnectionAsync(ct);
        var parameters = new DynamicParameters();
        parameters.Add("@DEPARTAMENTO", departamento);

        return await conn.QueryAsync<object>(
            "USP_INCONCERT_OBTENER_UBIGEO",
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);
    }
}
