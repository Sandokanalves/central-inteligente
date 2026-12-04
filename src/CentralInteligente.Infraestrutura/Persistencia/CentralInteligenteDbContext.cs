using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Dominio.Chamados;
using CentralInteligente.Dominio.Empresas;
using Microsoft.EntityFrameworkCore;

namespace CentralInteligente.Infraestrutura.Persistencia;

public sealed class CentralInteligenteDbContext(
    DbContextOptions<CentralInteligenteDbContext> options,
    IContextoTenant contextoTenant) : DbContext(options), IUnidadeDeTrabalho
{
    private readonly IContextoTenant _contextoTenant = contextoTenant;
    private Guid? EmpresaAtualId => _contextoTenant.EmpresaId;

    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Chamado> Chamados => Set<Chamado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CentralInteligenteDbContext).Assembly);
        
        //Filtro Global Multi-Tenant (Fail-Closed): sem EmpresaId válido, retorna 0 chamados.
         modelBuilder.Entity<Chamado>()
            .HasQueryFilter(c => c.EmpresaId == EmpresaAtualId);
    }
     
    public Task<int> SalvarAlteracoesAsync(CancellationToken cancellationToken = default) =>
        SaveChangesAsync(cancellationToken);
}