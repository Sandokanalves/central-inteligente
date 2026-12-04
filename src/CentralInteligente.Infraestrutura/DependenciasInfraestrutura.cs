using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Infraestrutura.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CentralInteligente.Infraestrutura;

public static class DependenciasInfraestrutura
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection servicos,
        string connectionString)
    {
        servicos.AddScoped<IContextoTenant, ContextoTenantPadrao>();

        servicos.AddDbContext<CentralInteligenteDbContext>(opcoes =>
            opcoes.UseNpgsql(connectionString));


        servicos.AddScoped<IUnidadeDeTrabalho>(sp =>
    sp.GetRequiredService<CentralInteligenteDbContext>());

servicos.AddScoped<IRepositorioEmpresas, RepositorioEmpresas>();

        return servicos;
    }
}