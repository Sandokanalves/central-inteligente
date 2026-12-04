using CentralInteligente.Aplicacao.Empresas;
using CentralInteligente.Dominio.Empresas;
using Microsoft.EntityFrameworkCore;

namespace CentralInteligente.Infraestrutura.Persistencia.Repositorios;

public sealed class RepositorioEmpresas(CentralInteligenteDbContext contexto) : IRepositorioEmpresas
{
    public async Task AdicionarAsync(Empresa empresa, CancellationToken cancellationToken = default) =>
        await contexto.Empresas.AddAsync(empresa, cancellationToken);

    public Task<bool> ExistePorCnpjAsync(Cnpj cnpj, CancellationToken cancellationToken = default) =>
        contexto.Empresas.AnyAsync(e => e.Cnpj == cnpj, cancellationToken);

    public Task<Empresa?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        contexto.Empresas.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Empresa>> ListarAsync(CancellationToken cancellationToken = default) =>
        await contexto.Empresas
            .AsNoTracking()
            .OrderBy(e => e.NomeFantasia)
            .ToListAsync(cancellationToken);
}