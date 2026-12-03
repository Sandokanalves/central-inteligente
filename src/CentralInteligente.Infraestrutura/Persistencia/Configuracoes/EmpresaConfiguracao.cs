using CentralInteligente.Dominio.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CentralInteligente.Infraestrutura.Persistencia.Configuracoes;

public sealed class EmpresaConfiguracao : IEntityTypeConfiguration<Empresa>
{
    public void Configure(EntityTypeBuilder<Empresa> builder)
    {
        builder.ToTable("empresas");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.RazaoSocial)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.NomeFantasia)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.Cnpj)
            .HasConversion(
                cnpj => cnpj.Numero,
                valor => Cnpj.Criar(valor))
            .HasMaxLength(14)
            .IsRequired();

        builder.HasIndex(e => e.Cnpj).IsUnique();

        builder.Property(e => e.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(e => e.CriadoEmUtc).IsRequired();
    }
}