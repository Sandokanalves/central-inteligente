using CentralInteligente.Aplicacao.Comum;

namespace CentralInteligente.Infraestrutura.Persistencia;

public sealed class ContextoTenantPadrao : IContextoTenant
{
    public Guid? EmpresaId => null;
}