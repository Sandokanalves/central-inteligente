namespace CentralInteligente.Dominio.Comum;

public abstract class Entidade
{
    public Guid Id {get; protected set;}
    public DateTimeOffset CriadorEmUtc {get; protected set;}
    public DateTimeOffset? AtualizadoEmUtc {get; protected set;}

    protected Entidade()
    {
        Id = Guid.CreateVersion7();
        CriadorEmUtc = DateTimeOffset.UtcNow;     
    }

    protected void RegistrarAtualizacao()
    {
        AtualizadoEmUtc = DateTimeOffset.UtcNow;          
    }


}