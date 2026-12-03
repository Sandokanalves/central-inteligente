using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Dominio.Chamados;

public sealed record Protocolo 
{
    public string Codigo {get;}

    private Protocolo(string codigo)
    {
        Codigo = codigo;
    }

    public static Protocolo Gerar (DateTimeOffset dataUtc)
    {

         var sufixo = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
         return new Protocolo ($"CH-{dataUtc.Year}-{sufixo}");

    }

    public static Protocolo Criar(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ExcecaoDeDominio("O protocolo é obrigatório.");
        return new Protocolo(codigo.Trim().ToUpperInvariant());
    }
    public override string ToString() => Codigo;
}