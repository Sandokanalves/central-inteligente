using CentralInteligente.Dominio.Empresas;

namespace CentralInteligente.Aplicacao.Empresas;

public sealed record CriarEmpresaRequisicao(
    string RazaoSocial,
    string NomeFantasia,
    string Cnpj);

public sealed record EmpresaResposta(
    Guid Id,
    string RazaoSocial,
    string NomeFantasia,
    string Cnpj,
    string Status,
    DateTimeOffset CriadoEmUtc)
{
    public static EmpresaResposta DeEntidade(Empresa empresa) => new(
        empresa.Id,
        empresa.RazaoSocial,
        empresa.NomeFantasia,
        empresa.Cnpj.Formatado(),
        empresa.Status.ToString(),
        empresa.CriadoEmUtc);
}