using CentralInteligente.Dominio.Empresas;

namespace CentralInteligente.Aplicacao.Empresas;

public interface IRepositorioEmpresas
{
    Task AdicionarAsync ( Empresa empresa, CancellationToken cancellationToken = default);
    Task<bool> ExistePorCnpjAsync(Cnpj cnpj, CancellationToken cancellationToken = default);
    Task<Empresa?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Empresa>> ListarAsync(CancellationToken cancellationToken = default);
}