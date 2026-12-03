using NoteKeeper.Application.Categorias;
using NoteKeeper.Application.Comum;
using NoteKeeper.Domain.Categorias;
using NoteKeeper.Domain.Comum;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Notas;

public sealed class ServicoNota
{
    private readonly IRepositorioNota _repositorio;
    private readonly IRepositorioCategoria _repositorioCategoria;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ServicoNota(
        IRepositorioNota repositorio,
        IRepositorioCategoria repositorioCategoria,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _repositorioCategoria = repositorioCategoria ?? throw new ArgumentNullException(nameof(repositorioCategoria));
        _unidadeDeTrabalho = unidadeDeTrabalho ?? throw new ArgumentNullException(nameof(unidadeDeTrabalho));
    }

    public async Task<IReadOnlyList<NotaDto>> ListarAsync(
        FiltroNota filtro,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(filtro);

        IReadOnlyList<Nota> notas = await _repositorio.ListarAsync(filtro, ct);

        return notas.Select(nota => nota.ParaDto()).ToList();
    }

    public async Task<NotaDto?> ObterParaEdicaoAsync(Guid id, CancellationToken ct = default)
    {
        Nota? nota = await _repositorio.ObterPorIdAsync(id, incluirExcluidas: false, ct);

        return nota?.ParaDto();
    }

    public async Task<NotaDto?> ObterDaLixeiraAsync(Guid id, CancellationToken ct = default)
    {
        Nota? nota = await _repositorio.ObterPorIdAsync(id, incluirExcluidas: true, ct);

        if (nota is null || !nota.Excluida)
        {
            return null;
        }

        return nota.ParaDto();
    }

    public async Task<Guid> CriarAsync(DadosNota dados, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dados);

        Nota nota = Nota.Criar(dados.Titulo, dados.Descricao, dados.Prioridade);
        IReadOnlyList<Categoria> categorias = await ResolverCategoriasAsync(dados.CategoriaIds, ct);

        nota.DefinirCategorias(categorias);

        await _repositorio.AdicionarAsync(nota, ct);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(ct);

        return nota.Id;
    }

    public async Task<bool> AtualizarAsync(
        Guid id,
        DadosNota dados,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dados);

        Nota? nota = await _repositorio.ObterPorIdAsync(id, incluirExcluidas: false, ct);

        if (nota is null)
        {
            return false;
        }

        IReadOnlyList<Categoria> categorias = await ResolverCategoriasAsync(dados.CategoriaIds, ct);

        nota.Atualizar(dados.Titulo, dados.Descricao, dados.Prioridade, nota.Cor, nota.LembreteEm);
        nota.DefinirCategorias(categorias);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(ct);

        return true;
    }

    public async Task<bool> EnviarParaLixeiraAsync(Guid id, CancellationToken ct = default)
    {
        Nota? nota = await _repositorio.ObterPorIdAsync(id, incluirExcluidas: true, ct);

        if (nota is null)
        {
            return false;
        }

        nota.EnviarParaLixeira(DateTime.UtcNow);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(ct);

        return true;
    }

    public async Task<bool> RestaurarAsync(Guid id, CancellationToken ct = default)
    {
        Nota? nota = await _repositorio.ObterPorIdAsync(id, incluirExcluidas: true, ct);

        if (nota is null)
        {
            return false;
        }

        nota.Restaurar();
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(ct);

        return true;
    }

    public async Task<bool> ExcluirDefinitivamenteAsync(Guid id, CancellationToken ct = default)
    {
        Nota? nota = await _repositorio.ObterPorIdAsync(id, incluirExcluidas: true, ct);

        if (nota is null)
        {
            return false;
        }

        if (!nota.Excluida)
        {
            throw new ExcecaoDeDominio(
                "Somente notas na lixeira podem ser excluídas definitivamente.");
        }

        _repositorio.Remover(nota);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(ct);

        return true;
    }

    private async Task<IReadOnlyList<Categoria>> ResolverCategoriasAsync(
        IReadOnlyCollection<Guid>? categoriaIds,
        CancellationToken ct)
    {
        if (categoriaIds is null || categoriaIds.Count == 0)
        {
            return Array.Empty<Categoria>();
        }

        Guid[] ids = categoriaIds.Distinct().ToArray();

        IReadOnlyList<Categoria> categorias = await _repositorioCategoria.ListarPorIdsAsync(ids, ct);

        if (categorias.Count != ids.Length)
        {
            throw new ExcecaoDeDominio(
                "Uma ou mais categorias selecionadas não existem.");
        }

        return categorias;
    }
}
