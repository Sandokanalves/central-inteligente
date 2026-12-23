using CentralInteligente.Aplicacao.Conhecimento;
using CentralInteligente.Dominio.Conhecimento;
using Microsoft.EntityFrameworkCore;
using Pgvector;

namespace CentralInteligente.Infraestrutura.Persistencia.Repositorios;

public sealed class RepositorioConhecimento(CentralInteligenteDbContext contexto) : IRepositorioConhecimento
{
    public async Task AdicionarAsync(ArtigoConhecimento artigo, CancellationToken cancellationToken = default) =>
        await contexto.ArtigosConhecimento.AddAsync(artigo, cancellationToken);

    public async Task<IReadOnlyList<ArtigoConhecimento>> ListarAsync(CancellationToken cancellationToken = default) =>
        await contexto.ArtigosConhecimento
            .AsNoTracking()
            .Where(a => a.Ativo)
            .OrderBy(a => a.Titulo)
            .ToListAsync(cancellationToken);

    // Já protegido automaticamente pelo Filtro Global Multi-Tenant (WHERE EmpresaId = @EmpresaAtualId)
    public async Task<IReadOnlyList<ArtigoConhecimento>> BuscarRelevantesAsync(
        string consulta,
        int limite = 3,
        CancellationToken cancellationToken = default)
    {
        var termos = consulta
            .ToLowerInvariant()
            .Split([' ', ',', '.', '?', '!', ';', ':', '-', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 3)
            .Distinct()
            .ToArray();

        var ativos = await contexto.ArtigosConhecimento
            .AsNoTracking()
            .Where(a => a.Ativo)
            .ToListAsync(cancellationToken);

        if (termos.Length == 0)
            return ativos.Take(limite).ToList();

        return ativos
            .Select(a => new
            {
                Artigo = a,
                Pontos = termos.Count(t =>
                    a.Titulo.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    a.Conteudo.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    a.Categoria.Contains(t, StringComparison.OrdinalIgnoreCase))
            })
            .Where(x => x.Pontos > 0)
            .OrderByDescending(x => x.Pontos)
            .Take(limite)
            .Select(x => x.Artigo)
            .ToList();
    }

     // Busca semântica no PostgreSQL usando Distância de Cosseno (<=>) + Filtro Global Multi-Tenant!
 public async Task<IReadOnlyList<ArtigoConhecimento>> BuscarPorVetorAsync(
     float[] vetorConsulta,
     int limite = 3,
     CancellationToken cancellationToken = default)
 {
     var vetor = new Vector(vetorConsulta);

     return await contexto.ArtigosConhecimento
         .FromSqlInterpolated($"""
             SELECT * FROM artigos_conhecimento
             WHERE "Embedding" IS NOT NULL
             ORDER BY "Embedding" <=> {vetor}
             """)
         .AsNoTracking()
         .Where(a => a.Ativo)
         .Take(limite)
         .ToListAsync(cancellationToken);
 }
}