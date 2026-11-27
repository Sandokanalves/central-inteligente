namespace CentralInteligente.Dominio.Comum;

public sealed class ExcecaoDeDominio(string mensagem) : Exception(mensagem);
