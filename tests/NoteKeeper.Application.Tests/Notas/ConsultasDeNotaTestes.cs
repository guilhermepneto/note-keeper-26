using NoteKeeper.Application.Notas;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Tests.Notas;

[TestClass]
public sealed class ConsultasDeNotaTestes
{
    [TestMethod]
    public void AplicarModo_Ativas_DeveExcluirExcluidasEArquivadas()
    {
        Nota ativa = Nota.Criar("Ativa");
        Nota arquivada = Nota.Criar("Arquivada");
        arquivada.Arquivar();
        Nota excluida = Nota.Criar("Excluida");
        excluida.EnviarParaLixeira(DateTime.UtcNow);

        List<Nota> resultado = new[] { ativa, arquivada, excluida }
            .AsQueryable()
            .AplicarModo(ModoListagem.Ativas)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { ativa }, resultado);
    }

    [TestMethod]
    public void AplicarModo_Arquivadas_DeveRetornarSomenteArquivadasNaoExcluidas()
    {
        Nota ativa = Nota.Criar("Ativa");
        Nota arquivada = Nota.Criar("Arquivada");
        arquivada.Arquivar();
        Nota arquivadaEExcluida = Nota.Criar("Arquivada e excluida");
        arquivadaEExcluida.Arquivar();
        arquivadaEExcluida.EnviarParaLixeira(DateTime.UtcNow);

        List<Nota> resultado = new[] { ativa, arquivada, arquivadaEExcluida }
            .AsQueryable()
            .AplicarModo(ModoListagem.Arquivadas)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { arquivada }, resultado);
    }

    [TestMethod]
    public void AplicarModo_Lixeira_DeveRetornarSomenteExcluidas()
    {
        Nota ativa = Nota.Criar("Ativa");
        Nota arquivada = Nota.Criar("Arquivada");
        arquivada.Arquivar();
        Nota excluida = Nota.Criar("Excluida");
        excluida.EnviarParaLixeira(DateTime.UtcNow);

        List<Nota> resultado = new[] { ativa, arquivada, excluida }
            .AsQueryable()
            .AplicarModo(ModoListagem.Lixeira)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { excluida }, resultado);
    }

    [TestMethod]
    public void AplicarModo_ComModoInvalido_DeveLancarExcecao()
    {
        IQueryable<Nota> consulta = Array.Empty<Nota>().AsQueryable();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
        {
            _ = consulta.AplicarModo((ModoListagem)99);
        });
    }
}
