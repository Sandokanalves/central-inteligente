using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Infraestrutura.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CentralInteligente.Infraestrutura.Persistencia.Repositorios;
using CentralInteligente.Aplicacao.Empresas;
using CentralInteligente.Aplicacao.Autenticacao;
using CentralInteligente.Aplicacao.Chamados;
using CentralInteligente.Infraestrutura.Seguranca;
using CentralInteligente.Infraestrutura.Cache;

namespace CentralInteligente.Infraestrutura;

public static class DependenciasInfraestrutura
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection servicos,
        string connectionString, string redisConnectionString)
    {
        servicos.AddScoped<IContextoTenant, ContextoTenantPadrao>();

        servicos.AddDbContext<CentralInteligenteDbContext>(opcoes =>
            opcoes.UseNpgsql(connectionString));


        servicos.AddScoped<IUnidadeDeTrabalho>(sp =>
        sp.GetRequiredService<CentralInteligenteDbContext>())    ;

        servicos.AddSingleton<IServicoHashSenha, ServicoHashSenhaPbkdf2>(    );
        servicos.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
        
        servicos.AddScoped<IRepositorioChamados, RepositorioChamados>();
        
        servicos.AddStackExchangeRedisCache(opcoes =>
        {
            opcoes.Configuration = redisConnectionString;
            opcoes.InstanceName = "central-inteligente:";
        });
        servicos.AddSingleton<IServicoCache, ServicoCacheRedis>();
        
        servicos.AddScoped<IRepositorioEmpresas, RepositorioEmpresas>();

            return servicos;
    }
}