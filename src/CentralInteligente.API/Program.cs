using CentralInteligente.API.Endpoints;
using CentralInteligente.API.Middlewares;
using CentralInteligente.Aplicacao.Empresas;
using CentralInteligente.Infraestrutura;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<TratadorExcecoesGlobal>();
builder.Services.AddProblemDetails();

var connectionString = builder.Configuration.GetConnectionString("Padrao")
    ?? throw new InvalidOperationException("Connection string 'Padrao' não configurada.");

builder.Services.AdicionarInfraestrutura(connectionString);
builder.Services.AddScoped<CriarEmpresaCasoDeUso>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapEndpointsEmpresas();

app.Run();