using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Infraestrutura.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CentralInteligente.Infraestrutura.Persistencia.Repositorios;
using CentralInteligente.Aplicacao.Empresas;
using CentralInteligente.Aplicacao.Autenticacao;
using CentralInteligente.Aplicacao.Chamados;
using CentralInteligente.Infraestrutura.Seguranca;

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
        sp.GetRequiredService<CentralInteligenteDbContext>())    ;

        servicos.AddSingleton<IServicoHashSenha, ServicoHashSenhaPbkdf2>(    );
        servicos.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
        
        servicos.AddScoped<IRepositorioChamados, RepositorioChamados>();
        
        
    servicos.AddScoped<IRepositorioEmpresas, RepositorioEmpresas>();

            return servicos;
    }
}