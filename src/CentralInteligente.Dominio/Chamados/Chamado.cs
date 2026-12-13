using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Dominio.Chamados;

public sealed class Chamado : EntidadeMultiTenant
{
    public Protocolo Protocolo { get; private set; }
    public string Titulo { get; private set; }
    public string Descricao { get; private set; }
    public StatusChamado Status { get; private set; }
    public PrioridadeChamado Prioridade { get; private set; }
    public Guid? ResponsavelId { get; private set; }
    public DateTimeOffset? ResolvidoEmUtc { get; private set; }
    public DateTimeOffset PrazoPrimeiraRespostaUtc { get; private set; }
    public DateTimeOffset PrazoResolucaoUtc { get; private set; }
    public DateTimeOffset? PrimeiroAtendimentoEmUtc { get; private set; }

    private Chamado(
        Guid empresaId,
        Protocolo protocolo,
        string titulo,
        string descricao, PrazoSla prazoSla, 
        PrioridadeChamado prioridade) : base(empresaId)
    {
        Protocolo = protocolo;
        Titulo = titulo;
        Descricao = descricao;
        Prioridade = prioridade;
        Status = StatusChamado.Aberto;
        PrazoPrimeiraRespostaUtc = prazoSla.PrazoPrimeiraRespostaUtc;
        PrazoResolucaoUtc = prazoSla.PrazoResolucaoUtc;
    }

    // Construtor reservado para o EF Core
    private Chamado()
    {
        Protocolo = null!;
        Titulo = null!;
        Descricao = null!;
    }

    public static Chamado Abrir(
        Guid empresaId,
        string titulo,
        string descricao,
        PrioridadeChamado prioridade,
        DateTimeOffset agoraUtc)
    {
        if (string.IsNullOrWhiteSpace(titulo) || titulo.Trim().Length < 5)
            throw new ExcecaoDeDominio("O título deve ter pelo menos 5 caracteres.");

        if (string.IsNullOrWhiteSpace(descricao))
            throw new ExcecaoDeDominio("A descrição é obrigatória.");

        if (!Enum.IsDefined(prioridade))
            throw new ExcecaoDeDominio("Prioridade inválida.");

        var protocolo = Protocolo.Gerar(agoraUtc);
        var prazoSla = PoliticaSla.Calcular(prioridade, agoraUtc);
        return new Chamado(empresaId, protocolo, titulo.Trim(), descricao.Trim(), prazoSla, prioridade);
    }

    public void IniciarAtendimento(Guid responsavelId, DateTimeOffset agoraUtc)
    {
        if (Status != StatusChamado.Aberto)
            throw new ExcecaoDeDominio("Apenas chamados abertos podem iniciar atendimento.");

        if (responsavelId == Guid.Empty)
            throw new ExcecaoDeDominio("O responsável pelo atendimento é obrigatório.");

        ResponsavelId = responsavelId;
        PrimeiroAtendimentoEmUtc ??= agoraUtc;
        Status = StatusChamado.EmAtendimento;
        RegistrarAtualizacao();
    }

    public void Resolver(DateTimeOffset agoraUtc)
    {
        if (Status != StatusChamado.EmAtendimento)
            throw new ExcecaoDeDominio("Apenas chamados em atendimento podem ser resolvidos.");

        Status = StatusChamado.Resolvido;
        ResolvidoEmUtc = agoraUtc;
        RegistrarAtualizacao();
    }

    public void Reabrir(DateTimeOffset agoraUtc, int prazoMaximoEmDias = 7)
    {
        if (Status != StatusChamado.Resolvido || ResolvidoEmUtc is null)
            throw new ExcecaoDeDominio("Apenas chamados resolvidos podem ser reabertos.");

        if (prazoMaximoEmDias <= 0)
            throw new ExcecaoDeDominio("O prazo máximo para reabertura deve ser maior que zero.");

        var dataLimite = ResolvidoEmUtc.Value.AddDays(prazoMaximoEmDias);
        if (agoraUtc > dataLimite)
            throw new ExcecaoDeDominio($"O chamado só pode ser reaberto em até {prazoMaximoEmDias} dias após a resolução.");

        Status = StatusChamado.Aberto;
        ResolvidoEmUtc = null;
        ResponsavelId = null;
        RegistrarAtualizacao();
    }

    public void Cancelar()
    {
        if (Status is StatusChamado.Resolvido or StatusChamado.Cancelado)
            throw new ExcecaoDeDominio("Não é possível cancelar um chamado já resolvido ou cancelado.");

        Status = StatusChamado.Cancelado;
        RegistrarAtualizacao();
    }
    public bool SlaPrimeiraRespostaViolado(DateTimeOffset agoraUtc)
    {
        if (Status == StatusChamado.Cancelado)
        return false;

        var referencia = PrimeiroAtendimentoEmUtc ?? agoraUtc;
        return referencia > PrazoPrimeiraRespostaUtc;
    }

    public bool SlaResolucaoViolado(DateTimeOffset agoraUtc)
    {
        if (Status == StatusChamado.Cancelado)
        return false;

        var referencia = ResolvidoEmUtc ?? agoraUtc;
        return referencia > PrazoResolucaoUtc;
    }

}