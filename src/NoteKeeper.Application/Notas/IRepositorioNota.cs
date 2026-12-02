using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Notas;

public interface IRepositorioNota
{
    Task<Nota?> ObterPorIdAsync(Guid id, bool incluirExcluidas, CancellationToken ct = default);

    Task<IReadOnlyList<Nota>> ListarAsync(FiltroNota filtro, CancellationToken ct = default);

    Task AdicionarAsync(Nota nota, CancellationToken ct = default);

    void Remover(Nota nota);
}
