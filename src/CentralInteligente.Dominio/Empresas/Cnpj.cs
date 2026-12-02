using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Dominio.Empresas;

public sealed record Cnpj
{
    public string Numero { get; }

    private Cnpj(string numero)
    {
        Numero = numero;
    }

    public static Cnpj Criar(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ExcecaoDeDominio("O CNPJ é obrigatório.");

        var digitos = new string(valor.Where(char.IsDigit).ToArray());

        if (digitos.Length != 14 || digitos.Distinct().Count() == 1)
            throw new ExcecaoDeDominio("CNPJ inválido.");

        if (!DigitosVerificadoresValidos(digitos))
            throw new ExcecaoDeDominio("CNPJ inválido.");

        return new Cnpj(digitos);
    }

    public string Formatado() =>
        $"{Numero[..2]}.{Numero[2..5]}.{Numero[5..8]}/{Numero[8..12]}-{Numero[12..14]}";

    public override string ToString() => Formatado();

    private static bool DigitosVerificadoresValidos(string digitos)
    {
        int[] mult1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] mult2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var primeiroDigito = CalcularDigito(digitos, mult1);
        var segundoDigito = CalcularDigito(digitos, mult2);

        return digitos[12] - '0' == primeiroDigito &&
               digitos[13] - '0' == segundoDigito;
    }

    private static int CalcularDigito(string digitos, int[] multiplicadores)
    {
        var soma = 0;
        for (var i = 0; i < multiplicadores.Length; i++)
            soma += (digitos[i] - '0') * multiplicadores[i];

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}