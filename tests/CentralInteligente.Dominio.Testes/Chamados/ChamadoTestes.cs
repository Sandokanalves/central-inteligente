using CentralInteligente.Dominio.Chamados;
using CentralInteligente.Dominio.Comum;

namespace CentralInteligente.Dominio.Testes.Chamados;

public class ChamadoTestes
{
    private static readonly DateTimeOffset DataBase =
        new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private static Chamado CriarChamadoValido() =>
        Chamado.Abrir(
            Guid.CreateVersion7(),
            "Erro ao emitir nota fiscal",
            "Sistema retorna timeout ao clicar em emitir.",
            PrioridadeChamado.Alta,
            DataBase);

    [Fact]
    public void Abrir_ComDadosValidos_DeveNascerAbertoComProtocolo()
    {
        var chamado = CriarChamadoValido();

        Assert.Equal(StatusChamado.Aberto, chamado.Status);
        Assert.StartsWith("CH-2026-", chamado.Protocolo.Codigo);
        Assert.Null(chamado.ResponsavelId);
        Assert.Null(chamado.ResolvidoEmUtc);
    }

    [Fact]
    public void Abrir_SemEmpresaId_DeveLancarExcecaoDeDominio()
    {
        Assert.Throws<ExcecaoDeDominio>(() =>
            Chamado.Abrir(Guid.Empty, "Titulo valido", "Descricao", PrioridadeChamado.Media, DataBase));
    }

    [Fact]
    public void FluxoCompleto_AbrirIniciarEResolver_DeveAtualizarStatusEDatas()
    {
        var chamado = CriarChamadoValido();
        var atendenteId = Guid.CreateVersion7();
        var dataResolucao = DataBase.AddHours(2);

        chamado.IniciarAtendimento(atendenteId, DataBase);
        chamado.Resolver(dataResolucao);

        Assert.Equal(StatusChamado.Resolvido, chamado.Status);
        Assert.Equal(atendenteId, chamado.ResponsavelId);
        Assert.Equal(dataResolucao, chamado.ResolvidoEmUtc);
    }

    [Fact]
    public void Resolver_ChamadoAindaAberto_DeveLancarExcecaoDeDominio()
    {
        var chamado = CriarChamadoValido();

        Assert.Throws<ExcecaoDeDominio>(() => chamado.Resolver(DataBase.AddHours(1)));
    }

    [Fact]
    public void Reabrir_DentroDoPrazoDe7Dias_DeveVoltarParaAberto()
    {
        var chamado = CriarChamadoValido();
        chamado.IniciarAtendimento(Guid.CreateVersion7(), DataBase);
        chamado.Resolver(DataBase);

        chamado.Reabrir(DataBase.AddDays(7));

        Assert.Equal(StatusChamado.Aberto, chamado.Status);
        Assert.Null(chamado.ResolvidoEmUtc);
        Assert.Null(chamado.ResponsavelId);
    }

    [Fact]
    public void Reabrir_AposPrazoDe7Dias_DeveLancarExcecaoDeDominio()
    {
        var chamado = CriarChamadoValido();
        chamado.IniciarAtendimento(Guid.CreateVersion7(), DataBase);
        chamado.Resolver(DataBase);

        Assert.Throws<ExcecaoDeDominio>(() =>
            chamado.Reabrir(DataBase.AddDays(7).AddMinutes(1)));
    }

    [Fact]
    public void Cancelar_ChamadoResolvido_DeveLancarExcecaoDeDominio()
    {
        var chamado = CriarChamadoValido();
        chamado.IniciarAtendimento(Guid.CreateVersion7(), DataBase);
        chamado.Resolver(DataBase);

        Assert.Throws<ExcecaoDeDominio>(() => chamado.Cancelar());
    }

    [Fact]
    public void Abrir_PrioridadeCritica_DeveDefinirSlaDe1HoraEResolucaoDe4Horas()
    {
    var chamado = Chamado.Abrir(
        Guid.CreateVersion7(),
        "Sistema fora do ar",
        "Producao inacessivel.",
        PrioridadeChamado.Critica,
        DataBase);

        Assert.Equal(DataBase.AddHours(1), chamado.PrazoPrimeiraRespostaUtc);
        Assert.Equal(DataBase.AddHours(4), chamado.PrazoResolucaoUtc);
        Assert.False(chamado.SlaResolucaoViolado(DataBase.AddHours(4)));
        Assert.True(chamado.SlaResolucaoViolado(DataBase.AddHours(4).AddMinutes(1)));
    }

    [Fact]
    public void SlaResolucaoViolado_ChamadoCanceladoAposPrazo_DeveRetornarFalse()
    {
        var chamado = CriarChamadoValido();
        chamado.Cancelar();

        Assert.False(chamado.SlaResolucaoViolado(DataBase.AddDays(10)));
    }

}