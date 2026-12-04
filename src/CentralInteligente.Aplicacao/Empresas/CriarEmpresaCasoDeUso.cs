using CentralInteligente.Aplicacao.Comum;
using CentralInteligente.Dominio.Comum;
using CentralInteligente.Dominio.Empresas;

namespace CentralInteligente.Aplicacao.Empresas;

public sealed class CriarEmpresaCasoDeUso(
    IRepositorioEmpresas repositorio,
    IUnidadeDeTrabalho unidadeDeTrabalho)
{
    public async Task<EmpresaResposta> ExecutarAsync(
        CriarEmpresaRequisicao requisicao,
        CancellationToken cancellationToken = default)
    {
        var cnpj = Cnpj.Criar(requisicao.Cnpj);

        if (await repositorio.ExistePorCnpjAsync(cnpj, cancellationToken))
            throw new ExcecaoDeDominio("Já existe uma empresa cadastrada com este CNPJ.");

        var empresa = Empresa.Criar(
            requisicao.RazaoSocial,
            requisicao.NomeFantasia,
            cnpj);

        await repositorio.AdicionarAsync(empresa, cancellationToken);
        await unidadeDeTrabalho.SalvarAlteracoesAsync(cancellationToken);

        return EmpresaResposta.DeEntidade(empresa);
    }
}