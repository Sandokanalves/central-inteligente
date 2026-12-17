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

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<TratadorExcecoesGlobal>();
builder.Services.AddProblemDetails();

var connectionString = builder.Configuration.GetConnectionString("Padrao")
    ?? throw new InvalidOperationException("Connection string 'Padrao' não configurada.");

var redisConnectionString = builder.Configuration.GetConnectionString("Redis")
    ?? throw new InvalidOperationException("Connection string 'Redis' não configurada.");

var rabbitMqConnectionString =  builder.Configuration.GetConnectionString("RabbitMq")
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

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Ordem obrigatória: 1º Autenticação (quem é), 2º Autorização (o que pode fazer)
app.UseAuthentication();
app.UseAuthorization();

app.MapEndpointsEmpresas();
app.MapEndpointsAuth();
app.MapEndpointsChamados();

app.Run();
public partial class Program;