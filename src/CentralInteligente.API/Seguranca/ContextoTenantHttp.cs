using CentralInteligente.Aplicacao.Comum;

namespace CentralInteligente.API.Seguranca;

public sealed class ContextoTenantHttp(IHttpContextAccessor httpContextAccessor) : IContextoTenant
{
    public Guid? EmpresaId
    {
        get
        {
            var valor = httpContextAccessor.HttpContext?.User.FindFirst("empresa_id")?.Value;
            return Guid.TryParse(valor, out var empresaId) ? empresaId : null;
        }
    }
}