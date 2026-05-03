using API_BPO.API.Middleware;
using API_BPO.Application;
using API_BPO.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Events;
using System.Text;
using System.Threading.RateLimiting;

// ─── Bootstrap de Serilog (antes de construir el host) ─────────────────────────
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "API_BPO")
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/apibpo-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate:
            "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {TraceId} {Message:lj}{NewLine}{Exception}",
        shared: true)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    var configuration = builder.Configuration;
    var services = builder.Services;

    // ─── Capas de la aplicación ────────────────────────────────────────────
    services
        .AddApplication()
        .AddInfrastructure(configuration);

    // ─── Controllers + JSON ────────────────────────────────────────────────
    services.AddControllers()
        .AddJsonOptions(opt =>
        {
            opt.JsonSerializerOptions.PropertyNamingPolicy = null;
            opt.JsonSerializerOptions.DefaultIgnoreCondition =
                System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });

    // ─── Output Caching ────────────────────────────────────────────────────
    services.AddOutputCache(opt =>
    {
        opt.AddBasePolicy(b => b.Expire(TimeSpan.FromSeconds(30)));
        opt.AddPolicy("long", b => b.Expire(TimeSpan.FromMinutes(10)));
    });

    // ─── Response Compression ─────────────────────────────────────────────
    services.AddResponseCompression(opt => opt.EnableForHttps = true);

    // ─── Rate Limiting ─────────────────────────────────────────────────────
    services.AddRateLimiter(opt =>
    {
        opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        // Global: 500 req/seg deslizante por IP
        opt.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
            RateLimitPartition.GetSlidingWindowLimiter(
                partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                factory: _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = 500,
                    Window = TimeSpan.FromSeconds(1),
                    SegmentsPerWindow = 5,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 100
                }));

        // login: 10 intentos/minuto (anti brute-force)
        opt.AddSlidingWindowLimiter("login", o =>
        {
            o.PermitLimit = 10;
            o.Window = TimeSpan.FromMinutes(1);
            o.SegmentsPerWindow = 6;
            o.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            o.QueueLimit = 0;
        });

        // api: 200 req/seg para endpoints protegidos
        opt.AddSlidingWindowLimiter("api", o =>
        {
            o.PermitLimit = 200;
            o.Window = TimeSpan.FromSeconds(1);
            o.SegmentsPerWindow = 4;
            o.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            o.QueueLimit = 50;
        });
    });

    // ─── JWT ───────────────────────────────────────────────────────────────
    var jwtKey = configuration["Jwt:SecretKey"]
        ?? throw new InvalidOperationException("Jwt:SecretKey no configurado.");

    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(opt =>
        {
            opt.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ClockSkew = TimeSpan.Zero
            };
        });

    services.AddAuthorization();

    // ─── CORS ──────────────────────────────────────────────────────────────
    services.AddCors(opt =>
    {
        opt.AddPolicy("BpoPolicy", policy =>
        {
            var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
            if (origins.Length > 0)
                policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
            else
                policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        });
    });

    // ─── Health Checks ─────────────────────────────────────────────────────
    services.AddHealthChecks()
        .AddSqlServer(
            connectionString: configuration.GetConnectionString("BpoDB")!,
            name: "sql-server-bpo",
            tags: ["db", "sql"]);

    // ─── Swagger ───────────────────────────────────────────────────────────
    services.AddEndpointsApiExplorer();
    services.AddSwaggerGen(opt =>
    {
        opt.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "API BPO",
            Version = "v1",
            Description = "API REST migrada a .NET 10 — Alta disponibilidad",
            Contact = new OpenApiContact { Name = "Logixtal" }
        });
        opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Bearer {token}"
        });
        opt.AddSecurityRequirement(doc =>
        {
            if (doc.Components?.SecuritySchemes is null ||
                !doc.Components.SecuritySchemes.ContainsKey("Bearer"))
                return new OpenApiSecurityRequirement();

            return new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
            };
        });
    });

    // ─── In-Memory Cache ───────────────────────────────────────────────────
    services.AddMemoryCache(opt =>
    {
        opt.SizeLimit = 1024;
        opt.CompactionPercentage = 0.25;
    });

    // ─── HTTP Clients para integraciones externas ──────────────────────────
    services.AddHttpClient("biometrico", client =>
    {
        client.BaseAddress = new Uri(configuration["ExternalApis:Biometrico"] ?? "http://localhost");
        client.Timeout = TimeSpan.FromSeconds(30);
    });

    services.AddHttpClient("delivery", client =>
    {
        client.BaseAddress = new Uri(configuration["ExternalApis:Delivery"] ?? "http://localhost");
        client.Timeout = TimeSpan.FromSeconds(45);
    });

    // ─── Build ─────────────────────────────────────────────────────────────
    var app = builder.Build();

    app.UseResponseCompression();
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseMiddleware<RequestLoggingMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(opt =>
        {
            opt.SwaggerEndpoint("/swagger/v1/swagger.json", "API BPO v1");
            opt.RoutePrefix = "swagger";
        });
    }

    app.UseRateLimiter();
    app.UseOutputCache();
    app.UseCors("BpoPolicy");
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        ResponseWriter = async (ctx, report) =>
        {
            ctx.Response.ContentType = "application/json";
            var result = System.Text.Json.JsonSerializer.Serialize(new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(e => new
                {
                    name = e.Key,
                    status = e.Value.Status.ToString(),
                    duration = e.Value.Duration.TotalMilliseconds
                }),
                totalDuration = report.TotalDuration.TotalMilliseconds
            });
            await ctx.Response.WriteAsync(result);
        }
    });

    Log.Information("API BPO iniciando en entorno {Env}", app.Environment.EnvironmentName);
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación terminó inesperadamente.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
