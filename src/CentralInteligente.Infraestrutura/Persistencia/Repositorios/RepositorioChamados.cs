using CentralInteligente.Aplicacao.Chamados;
using CentralInteligente.Dominio.Chamados;
using Microsoft.EntityFrameworkCore;

namespace CentralInteligente.Infraestrutura.Persistencia.Repositorios;

public sealed class RepositorioChamados(CentralInteligenteDbContext contexto) : IRepositorioChamados
{
    public async Task AdicionarAsync(Chamado chamado, CancellationToken cancellationToken = default) =>
        await contexto.Chamados.AddAsync(chamado, cancellationToken);

    // Sem AsNoTracking: os casos de uso alteram o estado e o EF Core gera o UPDATE.
    // O Filtro Global Multi-Tenant já garante o WHERE EmpresaId = @EmpresaAtualId.
    public Task<Chamado?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        contexto.Chamados.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Chamado>> ListarAsync(
        StatusChamado? status = null,
        CancellationToken cancellationToken = default)
    {
        var consulta = contexto.Chamados.AsNoTracking();

        if (status.HasValue)
            consulta = consulta.Where(c => c.Status == status.Value);

        return await consulta
            .OrderByDescending(c => c.CriadoEmUtc)
            .ToListAsync(cancellationToken);
    }
    public Task<Chamado?> ObterPorProtocoloAsync(string protocolo, CancellationToken cancellationToken = default)
    {
        var codigo = Protocolo.Criar(protocolo);
        return contexto.Chamados
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Protocolo == codigo, cancellationToken);
    }
}