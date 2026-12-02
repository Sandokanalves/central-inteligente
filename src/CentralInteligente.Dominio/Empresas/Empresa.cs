using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Dominio.Empresas;

public sealed class Empresa : Entidade
{
    public string RazaoSocial { get; private set; }
    public string NomeFantasia { get; private set; }
    public Cnpj Cnpj { get; private set; }
    public StatusEmpresa Status { get; private set; }

    private Empresa(string razaoSocial, string nomeFantasia, Cnpj cnpj)
    {
        RazaoSocial = razaoSocial;
        NomeFantasia = nomeFantasia;
        Cnpj = cnpj;
        Status = StatusEmpresa.Ativa;
    }

    // Construtor reservado para o EF Core (materialização)
    private Empresa()
    {
        RazaoSocial = null!;
        NomeFantasia = null!;
        Cnpj = null!;
    }

    public static Empresa Criar(string razaoSocial, string nomeFantasia, Cnpj cnpj)
    {
        if (string.IsNullOrWhiteSpace(razaoSocial))
            throw new ExcecaoDeDominio("A razão social é obrigatória.");

        if (string.IsNullOrWhiteSpace(nomeFantasia))
            throw new ExcecaoDeDominio("O nome fantasia é obrigatório.");

        if (cnpj is null)
            throw new ExcecaoDeDominio("O CNPJ é obrigatório.");

        return new Empresa(razaoSocial.Trim(), nomeFantasia.Trim(), cnpj);
    }

    public void Suspender()
    {
        if (Status == StatusEmpresa.Inativa)
            throw new ExcecaoDeDominio("Não é possível suspender uma empresa inativa.");

        if (Status == StatusEmpresa.Suspensa)
            return;

        Status = StatusEmpresa.Suspensa;
        RegistrarAtualizacao();
    }

    public void Reativar()
    {
        if (Status == StatusEmpresa.Ativa)
            return;

        Status = StatusEmpresa.Ativa;
        RegistrarAtualizacao();
    }

    public void Desativar()
    {
        if (Status == StatusEmpresa.Inativa)
            return;

        Status = StatusEmpresa.Inativa;
        RegistrarAtualizacao();
    }

    public bool PodeAbrirChamados() => Status == StatusEmpresa.Ativa;
}