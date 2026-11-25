
using System.Reflection;

namespace CentralInteligente.Infraestrutura;

/// <summary>
/// Ponto estável de acesso ao assembly de Infraestrutura para testes de arquitetura.
/// </summary>
public static class ReferenciaDeAssembly
{
    public static readonly Assembly Assembly = typeof(ReferenciaDeAssembly).Assembly;
}