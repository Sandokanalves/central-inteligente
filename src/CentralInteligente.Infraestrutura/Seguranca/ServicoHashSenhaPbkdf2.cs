using System.Security.Cryptography;
using CentralInteligente.Aplicacao.Autenticacao;

namespace CentralInteligente.Infraestrutura.Seguranca;

public sealed class ServicoHashSenhaPbkdf2 : IServicoHashSenha
{
    private const int TamanhoSalt = 16;
    private const int TamanhoChave = 32;
    private const int Iteracoes = 100_000;

    public string GerarHash(string senha)
    {
        var salt = RandomNumberGenerator.GetBytes(TamanhoSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            senha,
            salt,
            Iteracoes,
            HashAlgorithmName.SHA512,
            TamanhoChave);

        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string senha, string hashArmazenado)
    {
        var partes = hashArmazenado.Split('.');
        if (partes.Length != 2)
            return false;

        var salt = Convert.FromBase64String(partes[0]);
        var hashOriginal = Convert.FromBase64String(partes[1]);

        var hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
            senha,
            salt,
            Iteracoes,
            HashAlgorithmName.SHA512,
            TamanhoChave);

        return CryptographicOperations.FixedTimeEquals(hashCalculado, hashOriginal);
    }
}