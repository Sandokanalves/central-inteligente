using System.Reflection;

namespace CentralInteligente.Aplicacao;

/// <summary>
/// Ponto estável de acesso ao assembly de Aplicação para testes de arquitetura.
/// </summary>
public static class ReferenciaDeAssembly
{
    public static readonly Assembly Assembly = typeof(ReferenciaDeAssembly).Assembly;
}   