using CentralInteligente.Dominio.Comum;
using CentralInteligente.Dominio.Conhecimento;

namespace CentralInteligente.Dominio.Testes.Conhecimento;

public class ArtigoConhecimentoTestes
{
    [Fact]
    public void Criar_ComDadosValidos_DeveNascerAtivoEVinculadoAEmpresa()
    {
        var empresaId = Guid.CreateVersion7();
        var artigo = ArtigoConhecimento.Criar(
            empresaId,
            "Como emitir segunda via do boleto",
            "Acesse o menu Financeiro > Faturas e clique em Baixar PDF.",
            "Financeiro");

        Assert.Equal(empresaId, artigo.EmpresaId);
        Assert.True(artigo.Ativo);
        Assert.Equal("Financeiro", artigo.Categoria);
    }

    [Fact]
    public void Criar_SemEmpresaId_DeveLancarExcecaoDeDominio()
    {
        Assert.Throws<ExcecaoDeDominio>(() =>
            ArtigoConhecimento.Criar(Guid.Empty, "Titulo valido", "Conteudo valido aqui", "Geral"));
    }

    [Fact]
    public void Criar_ComConteudoMuitoCurto_DeveLancarExcecaoDeDominio()
    {
        Assert.Throws<ExcecaoDeDominio>(() =>
            ArtigoConhecimento.Criar(Guid.CreateVersion7(), "Titulo valido", "Curto", "Geral"));
    }
}