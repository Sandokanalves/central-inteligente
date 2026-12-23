using CentralInteligente.Dominio.Conhecimento;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CentralInteligente.Infraestrutura.Persistencia.Configuracoes;

public sealed class ArtigoConhecimentoConfiguracao : IEntityTypeConfiguration<ArtigoConhecimento>
{
    public void Configure(EntityTypeBuilder<ArtigoConhecimento> builder)
    {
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
    }
}