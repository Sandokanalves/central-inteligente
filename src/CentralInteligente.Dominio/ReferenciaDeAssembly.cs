using System.Reflection;

namespace CentralInteligente.Dominio;

/// <summary>
/// Ponto estável de acesso ao assembly de Domínio para testes de arquitetura.
/// </summary>
public static class ReferenciaDeAssembly
{
    public static readonly Assembly Assembly = typeof (ReferenciaDeAssembly).Assembly;
}