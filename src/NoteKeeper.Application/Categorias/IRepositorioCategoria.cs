using NoteKeeper.Domain.Categorias;

namespace NoteKeeper.Application.Categorias;

public interface IRepositorioCategoria
{
    Task<Categoria?> ObterPorIdAsync(Guid id, CancellationToken ct = default);

    Task<Categoria?> ObterComNotasAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken ct = default);

    Task<IReadOnlyList<Categoria>> ListarPorIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default);

    Task<bool> ExisteComTituloAsync(
        string titulo,
        Guid? ignorarId,
        CancellationToken ct = default);

    Task AdicionarAsync(Categoria categoria, CancellationToken ct = default);

    void Remover(Categoria categoria);
}
