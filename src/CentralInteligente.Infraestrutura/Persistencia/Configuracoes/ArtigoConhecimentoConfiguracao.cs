using CentralInteligente.Dominio.Conhecimento;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Pgvector;

namespace CentralInteligente.Infraestrutura.Persistencia.Configuracoes;

public sealed class ArtigoConhecimentoConfiguracao : IEntityTypeConfiguration<ArtigoConhecimento>
{
    public void Configure(EntityTypeBuilder<ArtigoConhecimento> builder)
    {
         var comparadorEmbedding = new ValueComparer<float[]?>(
         (a, b) => (a == null && b == null) || (a != null && b != null && a.SequenceEqual(b)),
         v => v == null ? 0 : v.Aggregate(0, (hash, f) => HashCode.Combine(hash, f)),
         v => v == null ? null : v.ToArray());
        
        builder.ToTable("artigos_conhecimento");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.EmpresaId).IsRequired();

        builder.Property(a => a.Titulo)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.Conteudo)
            .HasMaxLength(8000)
            .IsRequired();

        builder.Property(a => a.Categoria)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(a => a.Ativo).IsRequired();
        builder.Property(a => a.CriadoEmUtc).IsRequired();

        builder.HasIndex(a => new { a.EmpresaId, a.Ativo });
        builder.HasIndex(a => new { a.EmpresaId, a.Categoria });

         builder.Property(a => a.Embedding)
         .HasColumnType("vector(768)")
         .HasConversion(
             v => v == null ? null : new Vector(v),
             v => v == null ? null : v.ToArray(),
             comparadorEmbedding);
    }
}