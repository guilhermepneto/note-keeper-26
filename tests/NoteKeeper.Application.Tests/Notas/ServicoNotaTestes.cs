using NoteKeeper.Application.Notas;
using NoteKeeper.Application.Tests.Categorias;
using NoteKeeper.Domain.Comum;
using NoteKeeper.Domain.Categorias;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Tests.Notas;

[TestClass]
public sealed class ServicoNotaTestes
{
    private RepositorioNotaFake _repositorio = null!;
    private RepositorioCategoriaFake _repositorioCategoria = null!;
    private UnidadeDeTrabalhoFake _unidadeDeTrabalho = null!;
    private ServicoNota _servico = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _repositorio = new RepositorioNotaFake();
        _repositorioCategoria = new RepositorioCategoriaFake();
        _unidadeDeTrabalho = new UnidadeDeTrabalhoFake();
        _servico = new ServicoNota(_repositorio, _repositorioCategoria, _unidadeDeTrabalho);
    }

    [TestMethod]
    public async Task CriarAsync_DevePersistirNotaComValoresInformados()
    {
        Guid id = await _servico.CriarAsync(
            new DadosNota("  Minha nota  ", "  Descrição  ", Prioridade.Alta));

        Nota nota = _repositorio.Notas.Single();
        Assert.AreEqual(id, nota.Id);
        Assert.AreEqual("Minha nota", nota.Titulo);
        Assert.AreEqual("Descrição", nota.Descricao);
        Assert.AreEqual(Prioridade.Alta, nota.Prioridade);
        Assert.AreEqual(CorNota.Padrao, nota.Cor);
        Assert.IsFalse(nota.Excluida);
        Assert.IsFalse(nota.Arquivada);
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task AtualizarAsync_DevePreservarCorELembrete()
    {
        DateTime lembrete = new(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);
        Nota nota = Nota.Criar("Antigo", "Descrição antiga", Prioridade.Baixa, CorNota.Azul, lembrete);
        _repositorio.Notas.Add(nota);

        bool atualizou = await _servico.AtualizarAsync(
            nota.Id,
            new DadosNota("Novo", "Descrição nova", Prioridade.Urgente));

        Assert.IsTrue(atualizou);
        Assert.AreEqual("Novo", nota.Titulo);
        Assert.AreEqual("Descrição nova", nota.Descricao);
        Assert.AreEqual(Prioridade.Urgente, nota.Prioridade);
        Assert.AreEqual(CorNota.Azul, nota.Cor);
        Assert.AreEqual(lembrete, nota.LembreteEm);
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task AtualizarAsync_NotaExcluida_DeveRetornarFalse()
    {
        Nota nota = Nota.Criar("Antiga");
        nota.EnviarParaLixeira(DateTime.UtcNow);
        _repositorio.Notas.Add(nota);

        bool atualizou = await _servico.AtualizarAsync(
            nota.Id,
            new DadosNota("Nova", null, Prioridade.Alta));

        Assert.IsFalse(atualizou);
        Assert.AreEqual("Antiga", nota.Titulo);
        Assert.AreEqual(0, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task ObterParaEdicaoAsync_NotaExcluida_DeveRetornarNull()
    {
        Nota nota = Nota.Criar("Nota");
        nota.EnviarParaLixeira(DateTime.UtcNow);
        _repositorio.Notas.Add(nota);

        NotaDto? dto = await _servico.ObterParaEdicaoAsync(nota.Id);

        Assert.IsNull(dto);
    }

    [TestMethod]
    public async Task ObterDaLixeiraAsync_NotaExcluida_DeveRetornarDto()
    {
        Nota nota = Nota.Criar("Nota", "Descrição", Prioridade.Alta);
        DateTime excluidaEm = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
        nota.EnviarParaLixeira(excluidaEm);
        _repositorio.Notas.Add(nota);

        NotaDto? dto = await _servico.ObterDaLixeiraAsync(nota.Id);

        Assert.IsNotNull(dto);
        Assert.AreEqual(nota.Id, dto!.Id);
        Assert.AreEqual("Nota", dto.Titulo);
        Assert.IsTrue(dto.Excluida);
        Assert.AreEqual(excluidaEm, dto.ExcluidaEm);
    }

    [TestMethod]
    public async Task ObterDaLixeiraAsync_NotaAtiva_DeveRetornarNull()
    {
        Nota nota = Nota.Criar("Nota");
        _repositorio.Notas.Add(nota);

        NotaDto? dto = await _servico.ObterDaLixeiraAsync(nota.Id);

        Assert.IsNull(dto);
    }

    [TestMethod]
    public async Task ObterDaLixeiraAsync_NotaInexistente_DeveRetornarNull()
    {
        NotaDto? dto = await _servico.ObterDaLixeiraAsync(Guid.NewGuid());

        Assert.IsNull(dto);
    }

    [TestMethod]
    public async Task EnviarParaLixeiraAsync_DeveMarcarNota()
    {
        Nota nota = Nota.Criar("Nota");
        _repositorio.Notas.Add(nota);

        bool excluiu = await _servico.EnviarParaLixeiraAsync(nota.Id);

        Assert.IsTrue(excluiu);
        Assert.IsTrue(nota.Excluida);
        Assert.IsNotNull(nota.ExcluidaEm);
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task EnviarParaLixeiraAsync_Novamente_DevePreservarDataOriginal()
    {
        Nota nota = Nota.Criar("Nota");
        DateTime dataOriginal = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
        nota.EnviarParaLixeira(dataOriginal);
        _repositorio.Notas.Add(nota);

        bool excluiu = await _servico.EnviarParaLixeiraAsync(nota.Id);

        Assert.IsTrue(excluiu);
        Assert.AreEqual(dataOriginal, nota.ExcluidaEm!.Value);
    }

    [TestMethod]
    public async Task RestaurarAsync_DeveLimparExclusao()
    {
        Nota nota = Nota.Criar("Nota");
        nota.EnviarParaLixeira(DateTime.UtcNow);
        _repositorio.Notas.Add(nota);

        bool restaurou = await _servico.RestaurarAsync(nota.Id);

        Assert.IsTrue(restaurou);
        Assert.IsFalse(nota.Excluida);
        Assert.IsNull(nota.ExcluidaEm);
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task RestaurarAsync_NotaAtiva_DeveManterDados()
    {
        Nota nota = Nota.Criar("Nota", "Descrição");
        _repositorio.Notas.Add(nota);

        bool restaurou = await _servico.RestaurarAsync(nota.Id);

        Assert.IsTrue(restaurou);
        Assert.IsFalse(nota.Excluida);
        Assert.AreEqual("Nota", nota.Titulo);
        Assert.AreEqual("Descrição", nota.Descricao);
    }

    [TestMethod]
    public async Task ExcluirDefinitivamenteAsync_NaLixeira_DeveRemover()
    {
        Nota nota = Nota.Criar("Nota");
        nota.EnviarParaLixeira(DateTime.UtcNow);
        _repositorio.Notas.Add(nota);

        bool removeu = await _servico.ExcluirDefinitivamenteAsync(nota.Id);

        Assert.IsTrue(removeu);
        Assert.AreEqual(0, _repositorio.Notas.Count);
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task ExcluirDefinitivamenteAsync_ForaDaLixeira_DeveLancarExcecao()
    {
        Nota nota = Nota.Criar("Nota");
        _repositorio.Notas.Add(nota);

        await Assert.ThrowsExactlyAsync<ExcecaoDeDominio>(
            () => _servico.ExcluirDefinitivamenteAsync(nota.Id));

        Assert.AreEqual(1, _repositorio.Notas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task ExcluirDefinitivamenteAsync_NotaInexistente_DeveRetornarFalse()
    {
        bool removeu = await _servico.ExcluirDefinitivamenteAsync(Guid.NewGuid());

        Assert.IsFalse(removeu);
    }

    [TestMethod]
    public async Task ListarAsync_DeveRetornarSomenteNotasDoModo()
    {
        Nota ativa = Nota.Criar("Ativa");
        Nota excluida = Nota.Criar("Excluida");
        excluida.EnviarParaLixeira(DateTime.UtcNow);
        _repositorio.Notas.Add(ativa);
        _repositorio.Notas.Add(excluida);

        IReadOnlyList<NotaDto> notas = await _servico.ListarAsync(new FiltroNota());

        Assert.AreEqual(1, notas.Count);
        Assert.AreEqual(ativa.Id, notas[0].Id);
    }

    [TestMethod]
    public async Task CriarAsync_ComCategorias_DeveVincularTodas()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Categoria pessoal = Categoria.Criar("Pessoal");
        _repositorioCategoria.Categorias.AddRange(new[] { trabalho, pessoal });

        await _servico.CriarAsync(
            new DadosNota(
                "Nota",
                null,
                Prioridade.Media,
                new[] { trabalho.Id, pessoal.Id }));

        Nota nota = _repositorio.Notas.Single();
        CollectionAssert.AreEquivalent(
            new[] { trabalho.Id, pessoal.Id },
            nota.Categorias.Select(c => c.Id).ToList());
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task CriarAsync_ComCategoriaInexistente_DeveLancarExcecao()
    {
        await Assert.ThrowsExactlyAsync<ExcecaoDeDominio>(
            () => _servico.CriarAsync(
                new DadosNota(
                    "Nota",
                    null,
                    Prioridade.Media,
                    new[] { Guid.NewGuid() })));

        Assert.AreEqual(0, _repositorio.Notas.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task AtualizarAsync_DeveSubstituirCategorias()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Categoria pessoal = Categoria.Criar("Pessoal");
        Categoria estudos = Categoria.Criar("Estudos");
        _repositorioCategoria.Categorias.AddRange(new[] { trabalho, pessoal, estudos });

        Nota nota = Nota.Criar("Nota");
        nota.AdicionarCategoria(trabalho);
        _repositorio.Notas.Add(nota);

        bool atualizou = await _servico.AtualizarAsync(
            nota.Id,
            new DadosNota(
                "Nota",
                null,
                Prioridade.Media,
                new[] { pessoal.Id, estudos.Id }));

        Assert.IsTrue(atualizou);
        CollectionAssert.AreEquivalent(
            new[] { pessoal.Id, estudos.Id },
            nota.Categorias.Select(c => c.Id).ToList());
        Assert.IsFalse(nota.Categorias.Any(c => c.Id == trabalho.Id));
    }

    [TestMethod]
    public async Task AtualizarAsync_SemCategorias_DeveDesvincularTodas()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        _repositorioCategoria.Categorias.Add(trabalho);

        Nota nota = Nota.Criar("Nota");
        nota.AdicionarCategoria(trabalho);
        _repositorio.Notas.Add(nota);

        bool atualizou = await _servico.AtualizarAsync(
            nota.Id,
            new DadosNota("Nota", null, Prioridade.Media, Array.Empty<Guid>()));

        Assert.IsTrue(atualizou);
        Assert.AreEqual(0, nota.Categorias.Count);
    }

    [TestMethod]
    public async Task AtualizarAsync_ComCategoriaInexistente_NaoDeveAlterarNota()
    {
        Nota nota = Nota.Criar("Original");
        _repositorio.Notas.Add(nota);

        await Assert.ThrowsExactlyAsync<ExcecaoDeDominio>(
            () => _servico.AtualizarAsync(
                nota.Id,
                new DadosNota(
                    "Alterada",
                    null,
                    Prioridade.Alta,
                    new[] { Guid.NewGuid() })));

        Assert.AreEqual("Original", nota.Titulo);
        Assert.AreEqual(0, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task ObterParaEdicaoAsync_DeveMapearCategoriasOrdenadas()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Categoria estudos = Categoria.Criar("Estudos");

        Nota nota = Nota.Criar("Nota");
        nota.AdicionarCategoria(trabalho);
        nota.AdicionarCategoria(estudos);
        _repositorio.Notas.Add(nota);

        NotaDto? dto = await _servico.ObterParaEdicaoAsync(nota.Id);

        Assert.IsNotNull(dto);
        CollectionAssert.AreEqual(
            new[] { "Estudos", "Trabalho" },
            dto!.Categorias.Select(c => c.Titulo).ToList());
    }

    [TestMethod]
    public async Task ListarAsync_DeveMapearCategoriasNoDto()
    {
        Categoria categoria = Categoria.Criar("Trabalho");

        Nota nota = Nota.Criar("Nota");
        nota.AdicionarCategoria(categoria);
        _repositorio.Notas.Add(nota);

        IReadOnlyList<NotaDto> notas = await _servico.ListarAsync(new FiltroNota());

        Assert.AreEqual(1, notas.Count);
        Assert.AreEqual(1, notas[0].Categorias.Count);
        Assert.AreEqual("Trabalho", notas[0].Categorias[0].Titulo);
    }
}
