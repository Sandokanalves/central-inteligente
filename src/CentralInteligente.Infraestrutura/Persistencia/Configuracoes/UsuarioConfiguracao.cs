using CentralInteligente.Dominio.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CentralInteligente.Infraestrutura.Persistencia.Configuracoes;

public sealed class UsuarioConfiguracao : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.EmpresaId).IsRequired();

        builder.Property(u => u.Nome)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasConversion(
                email => email.Endereco,
                valor => Email.Criar(valor))
            .HasMaxLength(200)
            .IsRequired();

        // Índice único global: permite login só com e-mail + senha (sem precisar informar a empresa)
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.EmpresaId);

        builder.Property(u => u.SenhaHash)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(u => u.Perfil)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(u => u.Ativo).IsRequired();
        builder.Property(u => u.CriadoEmUtc).IsRequired();
    }
}