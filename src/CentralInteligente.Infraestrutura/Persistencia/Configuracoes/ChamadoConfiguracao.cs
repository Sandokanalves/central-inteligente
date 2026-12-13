using CentralInteligente.Dominio.Chamados;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CentralInteligente.Infraestrutura.Persistencia.Configuracoes;

public sealed class ChamadoConfiguracao : IEntityTypeConfiguration<Chamado>
{
    public void Configure(EntityTypeBuilder<Chamado> builder)
    {
        builder.ToTable("chamados");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.EmpresaId).IsRequired();

        builder.Property(c => c.Protocolo)
            .HasConversion(
                protocolo => protocolo.Codigo,
                valor => Protocolo.Criar(valor))
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(c => new { c.EmpresaId, c.Protocolo }).IsUnique();
        builder.HasIndex(c => new { c.EmpresaId, c.Status });

        builder.Property(c => c.Titulo)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.Descricao)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(c => c.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(c => c.Prioridade)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(c => c.CriadoEmUtc).IsRequired();

        builder.Property(c => c.PrazoPrimeiraRespostaUtc).IsRequired();
        builder.Property(c => c.PrazoResolucaoUtc).IsRequired();
        builder.HasIndex(c => new { c.EmpresaId, c.PrazoResolucaoUtc });
    }
}