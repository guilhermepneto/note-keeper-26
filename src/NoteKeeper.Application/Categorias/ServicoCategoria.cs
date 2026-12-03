using NoteKeeper.Application.Comum;
using NoteKeeper.Domain.Categorias;
using NoteKeeper.Domain.Comum;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Categorias;

public sealed class ServicoCategoria
{
    private readonly IRepositorioCategoria _repositorio;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ServicoCategoria(
        IRepositorioCategoria repositorio,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _unidadeDeTrabalho = unidadeDeTrabalho ?? throw new ArgumentNullException(nameof(unidadeDeTrabalho));
    }

    public async Task<IReadOnlyList<CategoriaDto>> ListarAsync(CancellationToken ct = default)
    {
        IReadOnlyList<Categoria> categorias = await _repositorio.ListarAsync(ct);

        return categorias.Select(categoria => categoria.ParaDto()).ToList();
    }

    public async Task<CategoriaDto?> ObterParaEdicaoAsync(Guid id, CancellationToken ct = default)
    {
        Categoria? categoria = await _repositorio.ObterPorIdAsync(id, ct);

        return categoria?.ParaDto();
    }

    public async Task<CategoriaDto?> ObterParaExclusaoAsync(Guid id, CancellationToken ct = default)
    {
        Categoria? categoria = await _repositorio.ObterComNotasAsync(id, ct);

        return categoria?.ParaDto();
    }

    public async Task<Guid> CriarAsync(DadosCategoria dados, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dados);

        string titulo = Categoria.NormalizarTitulo(dados.Titulo);

        if (await _repositorio.ExisteComTituloAsync(titulo, ignorarId: null, ct))
        {
            throw new ExcecaoDeDominio("Já existe uma categoria com este título.");
        }

        Categoria categoria = Categoria.Criar(titulo);

        await _repositorio.AdicionarAsync(categoria, ct);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(ct);

        return categoria.Id;
    }

    public async Task<bool> AtualizarAsync(
        Guid id,
        DadosCategoria dados,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dados);

        Categoria? categoria = await _repositorio.ObterPorIdAsync(id, ct);

        if (categoria is null)
        {
            return false;
        }

        string titulo = Categoria.NormalizarTitulo(dados.Titulo);

        if (await _repositorio.ExisteComTituloAsync(titulo, categoria.Id, ct))
        {
            throw new ExcecaoDeDominio("Já existe uma categoria com este título.");
        }

        categoria.Renomear(titulo);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(ct);

        return true;
    }

    public async Task<bool> ExcluirAsync(Guid id, CancellationToken ct = default)
    {
        Categoria? categoria = await _repositorio.ObterComNotasAsync(id, ct);

        if (categoria is null)
        {
            return false;
        }

        DateTime agora = DateTime.UtcNow;

        foreach (Nota nota in categoria.Notas)
        {
            nota.EnviarParaLixeira(agora);
        }

        _repositorio.Remover(categoria);
        await _unidadeDeTrabalho.SalvarAlteracoesAsync(ct);

        return true;
    }
}
