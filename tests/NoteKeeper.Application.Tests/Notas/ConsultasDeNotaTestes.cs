using NoteKeeper.Application.Notas;
using NoteKeeper.Domain.Categorias;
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

    [TestMethod]
    public void AplicarCategoria_ComCategoria_DeveRetornarSomenteNotasVinculadas()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Nota vinculada = CriarNota("Vinculada", trabalho);
        Nota semVinculo = Nota.Criar("Sem vinculo");

        List<Nota> resultado = new[] { vinculada, semVinculo }
            .AsQueryable()
            .AplicarCategoria(trabalho.Id, semCategoria: false)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { vinculada }, resultado);
    }

    [TestMethod]
    public void AplicarCategoria_NoModoAtivas_DeveRetornarSomenteAtivasDaCategoria()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Categoria pessoal = Categoria.Criar("Pessoal");
        Nota ativaTrabalho = CriarNota("Ativa trabalho", trabalho);
        Nota ativaPessoal = CriarNota("Ativa pessoal", pessoal);
        Nota arquivadaTrabalho = CriarNota("Arquivada trabalho", trabalho);
        arquivadaTrabalho.Arquivar();
        Nota excluidaTrabalho = CriarNota("Excluida trabalho", trabalho);
        excluidaTrabalho.EnviarParaLixeira(DateTime.UtcNow);

        List<Nota> resultado = new[]
            {
                ativaTrabalho,
                ativaPessoal,
                arquivadaTrabalho,
                excluidaTrabalho
            }
            .AsQueryable()
            .AplicarModo(ModoListagem.Ativas)
            .AplicarCategoria(trabalho.Id, semCategoria: false)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { ativaTrabalho }, resultado);
    }

    [TestMethod]
    public void AplicarCategoria_NoModoArquivadas_DeveRetornarSomenteArquivadasDaCategoria()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Nota ativaTrabalho = CriarNota("Ativa trabalho", trabalho);
        Nota arquivadaTrabalho = CriarNota("Arquivada trabalho", trabalho);
        arquivadaTrabalho.Arquivar();
        Nota arquivadaSemCategoria = Nota.Criar("Arquivada sem categoria");
        arquivadaSemCategoria.Arquivar();

        List<Nota> resultado = new[]
            {
                ativaTrabalho,
                arquivadaTrabalho,
                arquivadaSemCategoria
            }
            .AsQueryable()
            .AplicarModo(ModoListagem.Arquivadas)
            .AplicarCategoria(trabalho.Id, semCategoria: false)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { arquivadaTrabalho }, resultado);
    }

    [TestMethod]
    public void AplicarCategoria_NoModoLixeira_DeveRetornarSomenteExcluidasDaCategoria()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Nota ativaTrabalho = CriarNota("Ativa trabalho", trabalho);
        Nota excluidaTrabalho = CriarNota("Excluida trabalho", trabalho);
        excluidaTrabalho.EnviarParaLixeira(DateTime.UtcNow);
        Nota excluidaSemCategoria = Nota.Criar("Excluida sem categoria");
        excluidaSemCategoria.EnviarParaLixeira(DateTime.UtcNow);

        List<Nota> resultado = new[]
            {
                ativaTrabalho,
                excluidaTrabalho,
                excluidaSemCategoria
            }
            .AsQueryable()
            .AplicarModo(ModoListagem.Lixeira)
            .AplicarCategoria(trabalho.Id, semCategoria: false)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { excluidaTrabalho }, resultado);
    }

    [TestMethod]
    public void AplicarCategoria_NotaComVariasCategorias_DeveAparecerEmAmbosOsFiltros()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Categoria estudos = Categoria.Criar("Estudos");
        Nota nota = CriarNota("Nota compartilhada", trabalho, estudos);
        Nota outra = CriarNota("Outra nota", trabalho);

        List<Nota> porTrabalho = new[] { nota, outra }
            .AsQueryable()
            .AplicarCategoria(trabalho.Id, semCategoria: false)
            .ToList();

        List<Nota> porEstudos = new[] { nota, outra }
            .AsQueryable()
            .AplicarCategoria(estudos.Id, semCategoria: false)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { nota, outra }, porTrabalho);
        CollectionAssert.AreEquivalent(new[] { nota }, porEstudos);
    }

    [TestMethod]
    public void AplicarCategoria_NotaSemCategoria_DeveAparecerSomenteNoFiltroSemCategoria()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Nota comCategoria = CriarNota("Com categoria", trabalho);
        Nota semCategoria = Nota.Criar("Sem categoria");

        List<Nota> resultado = new[] { comCategoria, semCategoria }
            .AsQueryable()
            .AplicarCategoria(categoriaId: null, semCategoria: true)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { semCategoria }, resultado);
    }

    [TestMethod]
    public void AplicarCategoria_SemCategoria_NoModoAtivas_DeveRetornarSomenteAtivasSemVinculo()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Nota ativaSemCategoria = Nota.Criar("Ativa sem categoria");
        Nota ativaComCategoria = CriarNota("Ativa com categoria", trabalho);
        Nota arquivadaSemCategoria = Nota.Criar("Arquivada sem categoria");
        arquivadaSemCategoria.Arquivar();

        List<Nota> resultado = new[]
            {
                ativaSemCategoria,
                ativaComCategoria,
                arquivadaSemCategoria
            }
            .AsQueryable()
            .AplicarModo(ModoListagem.Ativas)
            .AplicarCategoria(categoriaId: null, semCategoria: true)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { ativaSemCategoria }, resultado);
    }

    [TestMethod]
    public void AplicarCategoria_SemCategoria_NoModoArquivadas_DeveRetornarSomenteArquivadasSemVinculo()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Nota arquivadaSemCategoria = Nota.Criar("Arquivada sem categoria");
        arquivadaSemCategoria.Arquivar();
        Nota arquivadaComCategoria = CriarNota("Arquivada com categoria", trabalho);
        arquivadaComCategoria.Arquivar();
        Nota ativaSemCategoria = Nota.Criar("Ativa sem categoria");

        List<Nota> resultado = new[]
            {
                arquivadaSemCategoria,
                arquivadaComCategoria,
                ativaSemCategoria
            }
            .AsQueryable()
            .AplicarModo(ModoListagem.Arquivadas)
            .AplicarCategoria(categoriaId: null, semCategoria: true)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { arquivadaSemCategoria }, resultado);
    }

    [TestMethod]
    public void AplicarCategoria_SemCategoria_NoModoLixeira_DeveRetornarSomenteExcluidasSemVinculo()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Nota excluidaSemCategoria = Nota.Criar("Excluida sem categoria");
        excluidaSemCategoria.EnviarParaLixeira(DateTime.UtcNow);
        Nota excluidaComCategoria = CriarNota("Excluida com categoria", trabalho);
        excluidaComCategoria.EnviarParaLixeira(DateTime.UtcNow);
        Nota ativaSemCategoria = Nota.Criar("Ativa sem categoria");

        List<Nota> resultado = new[]
            {
                excluidaSemCategoria,
                excluidaComCategoria,
                ativaSemCategoria
            }
            .AsQueryable()
            .AplicarModo(ModoListagem.Lixeira)
            .AplicarCategoria(categoriaId: null, semCategoria: true)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { excluidaSemCategoria }, resultado);
    }

    [TestMethod]
    public void AplicarCategoria_ComCategoriaESemCategoria_DevePriorizarCategoria()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Nota comCategoria = CriarNota("Com categoria", trabalho);
        Nota semCategoria = Nota.Criar("Sem categoria");

        List<Nota> resultado = new[] { comCategoria, semCategoria }
            .AsQueryable()
            .AplicarCategoria(trabalho.Id, semCategoria: true)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { comCategoria }, resultado);
    }

    [TestMethod]
    public void AplicarCategoria_SemFiltro_NaoDeveRestringirAListagem()
    {
        Nota nota = Nota.Criar("Nota");
        Nota outra = Nota.Criar("Outra");

        List<Nota> resultado = new[] { nota, outra }
            .AsQueryable()
            .AplicarCategoria(categoriaId: null, semCategoria: false)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { nota, outra }, resultado);
    }

    private static Nota CriarNota(string titulo, params Categoria[] categorias)
    {
        Nota nota = Nota.Criar(titulo);

        foreach (Categoria categoria in categorias)
        {
            nota.AdicionarCategoria(categoria);
        }

        return nota;
    }
}
