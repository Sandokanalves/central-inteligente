using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Dominio.Conhecimento;

public sealed class ArtigoConhecimento : EntidadeMultiTenant
{
    public string Titulo { get; private set; }
    public string Conteudo { get; private set; }
    public string Categoria { get; private set; }
    public bool Ativo { get; private set; }
    public float[]? Embedding { get; private set; }

    private ArtigoConhecimento(
        Guid empresaId,
        string titulo,
        string conteudo,
        string categoria) : base(empresaId)
    {
        Titulo = titulo;
        Conteudo = conteudo;
        Categoria = categoria;
        Ativo = true;
    }

    // Construtor reservado para o EF Core
    private ArtigoConhecimento()
    {
        Titulo = null!;
        Conteudo = null!;
        Categoria = null!;
    }

    public static ArtigoConhecimento Criar(
        Guid empresaId,
        string titulo,
        string conteudo,
        string categoria)
    {
        Validar(titulo, conteudo, categoria);
        return new ArtigoConhecimento(empresaId, titulo.Trim(), conteudo.Trim(), categoria.Trim());
    }

    public void Atualizar(string titulo, string conteudo, string categoria)
    {
        Validar(titulo, conteudo, categoria);
        Titulo = titulo.Trim();
        Conteudo = conteudo.Trim();
        Categoria = categoria.Trim();
        RegistrarAtualizacao();
    }

    public void Desativar()
    {
        if (!Ativo) return;
        Ativo = false;
        RegistrarAtualizacao();
    }

    private static void Validar(string titulo, string conteudo, string categoria)
    {
        if (string.IsNullOrWhiteSpace(titulo) || titulo.Trim().Length < 5)
            throw new ExcecaoDeDominio("O título do artigo deve ter pelo menos 5 caracteres.");

        if (string.IsNullOrWhiteSpace(conteudo) || conteudo.Trim().Length < 10)
            throw new ExcecaoDeDominio("O conteúdo do artigo deve ter pelo menos 10 caracteres.");

        if (string.IsNullOrWhiteSpace(categoria))
            throw new ExcecaoDeDominio("A categoria do artigo é obrigatória.");
    }

    public void DefinirEmbedding(float[] embedding)
    {
        if (embedding is null || embedding.Length == 0)
            throw new ExcecaoDeDominio("O embedding do artigo não pode ser vazio.");

        Embedding = embedding;
        RegistrarAtualizacao();
    }
}