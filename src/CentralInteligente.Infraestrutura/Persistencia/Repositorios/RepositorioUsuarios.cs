using CentralInteligente.Aplicacao.Autenticacao;
using CentralInteligente.Dominio.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace CentralInteligente.Infraestrutura.Persistencia.Repositorios;

public sealed class RepositorioUsuarios(CentralInteligenteDbContext contexto) : IRepositorioUsuarios
{
    public async Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default) =>
        await contexto.Usuarios.AddAsync(usuario, cancellationToken);

    public Task<bool> ExistePorEmailAsync(Email email, CancellationToken cancellationToken = default) =>
        contexto.Usuarios
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Email == email, cancellationToken);

    public Task<Usuario?> ObterPorEmailParaLoginAsync(Email email, CancellationToken cancellationToken = default) =>
        contexto.Usuarios
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
}