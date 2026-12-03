using NoteKeeper.Application.Categorias;
using NoteKeeper.Application.Tests.Notas;
using NoteKeeper.Domain.Categorias;
using NoteKeeper.Domain.Comum;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Tests.Categorias;

[TestClass]
public sealed class ServicoCategoriaTestes
{
    private RepositorioCategoriaFake _repositorio = null!;
    private UnidadeDeTrabalhoFake _unidadeDeTrabalho = null!;
    private ServicoCategoria _servico = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _repositorio = new RepositorioCategoriaFake();
        _unidadeDeTrabalho = new UnidadeDeTrabalhoFake();
        _servico = new ServicoCategoria(_repositorio, _unidadeDeTrabalho);
    }

    [TestMethod]
    public async Task CriarAsync_DevePersistirCategoriaNormalizada()
    {
        Guid id = await _servico.CriarAsync(new DadosCategoria("  Trabalho  "));

        Categoria categoria = _repositorio.Categorias.Single();
        Assert.AreEqual(id, categoria.Id);
        Assert.AreEqual("Trabalho", categoria.Titulo);
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task CriarAsync_ComTituloDuplicadoIgnorandoCaixa_DeveLancarExcecao()
    {
        _repositorio.Categorias.Add(Categoria.Criar("Trabalho"));

        await Assert.ThrowsExactlyAsync<ExcecaoDeDominio>(
            () => _servico.CriarAsync(new DadosCategoria("trabalho")));

        Assert.AreEqual(1, _repositorio.Categorias.Count);
        Assert.AreEqual(0, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task AtualizarAsync_DeveRenomearCategoria()
    {
        Categoria categoria = Categoria.Criar("Trabalho");
        _repositorio.Categorias.Add(categoria);

        bool atualizou = await _servico.AtualizarAsync(
            categoria.Id,
            new DadosCategoria("  Pessoal  "));

        Assert.IsTrue(atualizou);
        Assert.AreEqual("Pessoal", categoria.Titulo);
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task AtualizarAsync_ComTituloDeOutraCategoria_DeveLancarExcecao()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Categoria pessoal = Categoria.Criar("Pessoal");
        _repositorio.Categorias.AddRange(new[] { trabalho, pessoal });

        await Assert.ThrowsExactlyAsync<ExcecaoDeDominio>(
            () => _servico.AtualizarAsync(trabalho.Id, new DadosCategoria("pessoal")));

        Assert.AreEqual("Trabalho", trabalho.Titulo);
        Assert.AreEqual(0, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task AtualizarAsync_AlterandoApenasCaixaDoProprioTitulo_DeveAceitar()
    {
        Categoria categoria = Categoria.Criar("Trabalho");
        _repositorio.Categorias.Add(categoria);

        bool atualizou = await _servico.AtualizarAsync(
            categoria.Id,
            new DadosCategoria("trabalho"));

        Assert.IsTrue(atualizou);
        Assert.AreEqual("trabalho", categoria.Titulo);
    }

    [TestMethod]
    public async Task AtualizarAsync_CategoriaInexistente_DeveRetornarFalse()
    {
        bool atualizou = await _servico.AtualizarAsync(
            Guid.NewGuid(),
            new DadosCategoria("Trabalho"));

        Assert.IsFalse(atualizou);
        Assert.AreEqual(0, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task ListarAsync_DeveOrdenarPorTituloEContarNotasNaoExcluidas()
    {
        Categoria trabalho = Categoria.Criar("Trabalho");
        Categoria estudos = Categoria.Criar("Estudos");
        Categoria pessoal = Categoria.Criar("Pessoal");

        trabalho.Notas.Add(Nota.Criar("Nota de trabalho"));

        estudos.Notas.Add(Nota.Criar("Nota de estudos 1"));
        estudos.Notas.Add(Nota.Criar("Nota de estudos 2"));

        Nota notaExcluida = Nota.Criar("Nota excluída");
        notaExcluida.EnviarParaLixeira(DateTime.UtcNow);
        estudos.Notas.Add(notaExcluida);

        _repositorio.Categorias.AddRange(new[] { trabalho, estudos, pessoal });

        IReadOnlyList<CategoriaDto> categorias = await _servico.ListarAsync();

        CollectionAssert.AreEqual(
            new[] { "Estudos", "Pessoal", "Trabalho" },
            categorias.Select(c => c.Titulo).ToList());
        Assert.AreEqual(2, categorias.Single(c => c.Id == estudos.Id).QuantidadeDeNotas);
        Assert.AreEqual(1, categorias.Single(c => c.Id == trabalho.Id).QuantidadeDeNotas);
        Assert.AreEqual(0, categorias.Single(c => c.Id == pessoal.Id).QuantidadeDeNotas);
    }

    [TestMethod]
    public async Task ObterParaExclusaoAsync_DeveRetornarQuantidadeDeNotas()
    {
        Categoria categoria = Categoria.Criar("Trabalho");
        categoria.Notas.Add(Nota.Criar("Nota"));
        _repositorio.Categorias.Add(categoria);

        CategoriaDto? dto = await _servico.ObterParaExclusaoAsync(categoria.Id);

        Assert.IsNotNull(dto);
        Assert.AreEqual(categoria.Id, dto!.Id);
        Assert.AreEqual("Trabalho", dto.Titulo);
        Assert.AreEqual(1, dto.QuantidadeDeNotas);
    }

    [TestMethod]
    public async Task ObterParaExclusaoAsync_CategoriaInexistente_DeveRetornarNull()
    {
        CategoriaDto? dto = await _servico.ObterParaExclusaoAsync(Guid.NewGuid());

        Assert.IsNull(dto);
    }

    [TestMethod]
    public async Task ExcluirAsync_ComNotas_DeveEnviarParaLixeiraERemoverCategoria()
    {
        Categoria categoria = Categoria.Criar("Trabalho");

        Nota notaAtiva = Nota.Criar("Ativa");
        Nota notaArquivada = Nota.Criar("Arquivada");
        notaArquivada.Arquivar();

        Nota notaJaExcluida = Nota.Criar("Já excluída");
        DateTime dataOriginal = new(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);
        notaJaExcluida.EnviarParaLixeira(dataOriginal);

        categoria.Notas.Add(notaAtiva);
        categoria.Notas.Add(notaArquivada);
        categoria.Notas.Add(notaJaExcluida);
        _repositorio.Categorias.Add(categoria);

        bool excluiu = await _servico.ExcluirAsync(categoria.Id);

        Assert.IsTrue(excluiu);
        Assert.AreEqual(0, _repositorio.Categorias.Count);

        Assert.IsTrue(notaAtiva.Excluida);
        Assert.IsNotNull(notaAtiva.ExcluidaEm);
        Assert.AreEqual(DateTimeKind.Utc, notaAtiva.ExcluidaEm.Value.Kind);

        Assert.IsTrue(notaArquivada.Excluida);
        Assert.IsTrue(notaArquivada.Arquivada);
        Assert.AreEqual(dataOriginal, notaJaExcluida.ExcluidaEm);
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task ExcluirAsync_SemNotas_DeveRemoverSomenteCategoria()
    {
        Categoria categoria = Categoria.Criar("Trabalho");
        _repositorio.Categorias.Add(categoria);

        bool excluiu = await _servico.ExcluirAsync(categoria.Id);

        Assert.IsTrue(excluiu);
        Assert.AreEqual(0, _repositorio.Categorias.Count);
        Assert.AreEqual(1, _unidadeDeTrabalho.Salvamentos);
    }

    [TestMethod]
    public async Task ExcluirAsync_CategoriaInexistente_DeveRetornarFalse()
    {
        bool excluiu = await _servico.ExcluirAsync(Guid.NewGuid());

        Assert.IsFalse(excluiu);
        Assert.AreEqual(0, _unidadeDeTrabalho.Salvamentos);
    }
}
