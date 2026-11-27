namespace CentralInteligente.Dominio.Comum;

public abstract class EntidadeMultiTenant : Entidade
{
    public Guid EmpresaId { get; private set; }

    protected EntidadeMultiTenant(Guid empresaId)
    {
        if(empresaId == Guid.Empty)
        throw new ExcecaoDeDominio ( "O identificador da empresa é obrigatório");

        EmpresaId = empresaId;
    }

    protected EntidadeMultiTenant()
    {
    }
}