using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace API_BPO.Infrastructure.Data;

/// <summary>
/// Fábrica de conexiones SQL con pooling habilitado.
/// Microsoft.Data.SqlClient maneja el pool automáticamente;
/// esta clase centraliza la cadena de conexión y expone
/// la creación de conexiones listas para ser usadas con Dapper.
/// </summary>
public sealed class DbConnectionFactory(IConfiguration configuration)
{
    private readonly string _defaultConnectionString =
        configuration.GetConnectionString("BpoDB")
        ?? throw new InvalidOperationException("Connection string 'BpoDB' not found.");

    private readonly string _whatsappConnectionString =
        configuration.GetConnectionString("WhatsAppDB")
        ?? string.Empty;

    /// <summary>Abre una conexión al DB principal (BPO_DESA).</summary>
    public SqlConnection CreateBpoConnection()
    {
        var conn = new SqlConnection(_defaultConnectionString);
        conn.Open();
        return conn;
    }

    /// <summary>Abre una conexión al DB de WhatsApp.</summary>
    public SqlConnection CreateWhatsAppConnection()
    {
        var conn = new SqlConnection(_whatsappConnectionString);
        conn.Open();
        return conn;
    }

    /// <summary>Abre una conexión asíncrona al DB principal.</summary>
    public async Task<SqlConnection> CreateBpoConnectionAsync(CancellationToken ct = default)
    {
        var conn = new SqlConnection(_defaultConnectionString);
        await conn.OpenAsync(ct);
        return conn;
    }
}
