using System.Text;
using CentralInteligente.API.Endpoints;
using CentralInteligente.API.Middlewares;
using CentralInteligente.API.Seguranca;
using CentralInteligente.Aplicacao.Autenticacao;
using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Aplicacao.Empresas;
using CentralInteligente.Infraestrutura;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using CentralInteligente.Aplicacao.Chamados;
using CentralInteligente.API.Workers;
using CentralInteligente.API.Saude;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using CentralInteligente.Aplicacao.Conhecimento;
using CentralInteligente.Aplicacao.IA;
using CentralInteligente.Infraestrutura.IA;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(opcoes =>
{
    opcoes.AddDocumentTransformer((documento, _, _) =>
    {
        documento.Info.Title = "Central Inteligente API";
        documento.Info.Version = "v1";
        documento.Info.Description = "SaaS Multi-Tenant de Atendimento com SLA, Redis, RabbitMQ, OpenTelemetry e Agente de IA (RAG + pgvector).";

        documento.Components ??= new OpenApiComponents();
        documento.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>(StringComparer.Ordinal);
        documento.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Cole aqui apenas o accessToken JWT obtido em POST /api/auth/login (sem a palavra Bearer)."
        };

        return Task.CompletedTask;
    });

    opcoes.AddOperationTransformer((operacao, contexto, _) =>
    {
        var exigeAuth = contexto.Description.ActionDescriptor.EndpointMetadata
            .OfType<IAuthorizeData>()
            .Any();

        if (exigeAuth)
        {
            operacao.Security ??= [];
            operacao.Security.Add(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference("Bearer", contexto.Document),
                    []
                }
            });
        }

        return Task.CompletedTask;
    });
});

builder.Services.AddExceptionHandler<TratadorExcecoesGlobal>();
builder.Services.AddProblemDetails();
// Faz o console exibir os dados do escopo (CorrelationId) em cada linha de log
builder.Logging.AddSimpleConsole(opcoes => opcoes.IncludeScopes = true);

// OpenTelemetry: Logs + Traces + Métricas via padrão aberto OTLP
const string nomeServico = "CentralInteligente.API";
var otlpEndpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];

builder.Logging.AddOpenTelemetry(opcoes =>
{
    opcoes.IncludeFormattedMessage = true;
    opcoes.IncludeScopes = true; // inclui o CorrelationId em todos os logs!
    if (!string.IsNullOrWhiteSpace(otlpEndpoint))
        opcoes.AddOtlpExporter(e => e.Endpoint = new Uri(otlpEndpoint));
});

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService(nomeServico))
    .WithTracing(tracing =>
    {
        tracing.AddAspNetCoreInstrumentation();
        if (!string.IsNullOrWhiteSpace(otlpEndpoint))
            tracing.AddOtlpExporter(e => e.Endpoint = new Uri(otlpEndpoint));
    })
    .WithMetrics(metrics =>
    {
        metrics.AddAspNetCoreInstrumentation();
        if (!string.IsNullOrWhiteSpace(otlpEndpoint))
            metrics.AddOtlpExporter(e => e.Endpoint = new Uri(otlpEndpoint));
    });

// Tags separam Liveness de Readiness
builder.Services.AddHealthChecks()
    .AddCheck("api", () => HealthCheckResult.Healthy("API no ar."), tags: ["live"])
    .AddCheck<PostgresHealthCheck>("postgresql", tags: ["ready"])
    .AddCheck<RedisHealthCheck>("redis", tags: ["ready"])
    .AddCheck<RabbitMqHealthCheck>("rabbitmq", tags: ["ready"]);

var connectionString = builder.Configuration.GetConnectionString("Padrao")
    ?? throw new InvalidOperationException("Connection string 'Padrao' não configurada.");

var redisConnectionString = builder.Configuration.GetConnectionString("Redis")
    ?? throw new InvalidOperationException("Connection string 'Redis' não configurada.");

var rabbitMqConnectionString = builder.Configuration.GetConnectionString("RabbitMq")
    ?? throw new InvalidOperationException("Connection string 'RabbitMq' não configurada.");

builder.Services.AdicionarInfraestrutura(connectionString, redisConnectionString, rabbitMqConnectionString);
builder.Services.AddHostedService<ConsumidorNotificacoesChamado>();

// Segurança e Multi-tenancy via HTTP/JWT
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IContextoTenant, ContextoTenantHttp>();
builder.Services.AddSingleton<IGeradorTokenJwt, GeradorTokenJwt>();

// Casos de uso
builder.Services.AddScoped<CriarEmpresaCasoDeUso>();
builder.Services.AddScoped<RegistrarUsuarioCasoDeUso>();
builder.Services.AddScoped<LoginCasoDeUso>();
builder.Services.AddScoped<AbrirChamadoCasoDeUso>();
builder.Services.AddScoped<AlterarStatusChamadoCasoDeUso>();
builder.Services.AddScoped<ListarChamadosCasoDeUso>();
builder.Services.AddScoped<CriarArtigoCasoDeUso>();
builder.Services.AddScoped<AgenteSuporteCasoDeUso>();

var provedorIa = builder.Configuration["IA:Provedor"];
var apiKeyIa = builder.Configuration["IA:ApiKey"];
var modeloIa = builder.Configuration["IA:Modelo"] ?? "gemini-3.5-flash-lite";

if (string.Equals(provedorIa, "Gemini", StringComparison.OrdinalIgnoreCase)
    && !string.IsNullOrWhiteSpace(apiKeyIa))
{
    builder.Services.AddHttpClient<ProvedorLlmGemini>();
    builder.Services.AddScoped<IProvedorLlm>(sp =>
        new ProvedorLlmGemini(
            sp.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(ProvedorLlmGemini)),
            apiKeyIa,
            modeloIa));

    builder.Services.AddHttpClient<ProvedorEmbeddingGemini>();
    builder.Services.AddScoped<IProvedorEmbedding>(sp =>
        new ProvedorEmbeddingGemini(
            sp.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(ProvedorEmbeddingGemini)),
            apiKeyIa));
}
else
{
    builder.Services.AddSingleton<IProvedorLlm, ProvedorLlmLocal>();
    builder.Services.AddSingleton<IProvedorEmbedding, ProvedorEmbeddingLocal>();
}
// Autenticação JWT Bearer
var chaveJwt = builder.Configuration["Jwt:ChaveSecreta"]
    ?? throw new InvalidOperationException("Jwt:ChaveSecreta não configurada.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Emissor"],
            ValidAudience = builder.Configuration["Jwt:Audiencia"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveJwt))
        };
    });

builder.Services.AddAuthorization();

// CORS configurável por ambiente (nunca AllowAnyOrigin em produção!)
var origensCors = builder.Configuration.GetSection("Cors:OrigensPermitidas").Get<string[]>() ?? [];
builder.Services.AddCors(opcoes =>
{
    opcoes.AddPolicy("PoliticaFrontEnd", politica =>
    {
        if (origensCors.Length > 0)
        {
            politica
                .WithOrigins(origensCors)
                .WithHeaders("Authorization", "Content-Type", "X-Correlation-Id")
                .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
                .WithExposedHeaders("X-Correlation-Id");
        }
    });
});

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(opcoes =>
    {
        opcoes.WithTitle("Central Inteligente — Documentação Interativa");
    });

}

app.UseHttpsRedirection();
app.UseCors("PoliticaFrontEnd");

// Ordem obrigatória: 1º Autenticação (quem é), 2º Autorização (o que pode fazer)
app.UseAuthentication();
app.UseAuthorization();

app.MapEndpointsEmpresas();
app.MapEndpointsAuth();
app.MapEndpointsChamados();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = registro => registro.Tags.Contains("live"),
    ResponseWriter = EscritorRespostaSaude.EscreverAsync
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = registro => registro.Tags.Contains("ready"),
    ResponseWriter = EscritorRespostaSaude.EscreverAsync
});
app.MapEndpointsConhecimentoIa();

app.Run();
public partial class Program;