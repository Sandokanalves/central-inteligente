using System.Net.Mail;
using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Dominio.Usuarios;

public sealed record Email
{
    public string Endereco { get; }

    private Email(string endereco)
    {
        Endereco = endereco;
    }

    public static Email Criar(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ExcecaoDeDominio("O e-mail é obrigatório.");

        var normalizado = valor.Trim().ToLowerInvariant();

        if (!MailAddress.TryCreate(normalizado, out var mail) || mail.Address != normalizado)
            throw new ExcecaoDeDominio("E-mail inválido.");

        return new Email(normalizado);
    }

    public override string ToString() => Endereco;
}