using Microsoft.EntityFrameworkCore;
using NoteKeeper.Application.Categorias;
using NoteKeeper.Domain.Categorias;

namespace NoteKeeper.Infrastructure.Persistencia.Repositorios;

public sealed class RepositorioCategoria : IRepositorioCategoria
{
    private readonly ContextoNoteKeeper _contexto;

    public RepositorioCategoria(ContextoNoteKeeper contexto)
    {
        _contexto = contexto ?? throw new ArgumentNullException(nameof(contexto));
    }

    public async Task<Categoria?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _contexto.Categorias.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<Categoria?> ObterComNotasAsync(Guid id, CancellationToken ct = default)
    {
        return await _contexto.Categorias
            .Include(c => c.Notas)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken ct = default)
    {
        return await _contexto.Categorias
            .AsNoTracking()
            .Include(c => c.Notas)
            .OrderBy(c => c.Titulo)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Categoria>> ListarPorIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(ids);

        Guid[] idsProcurados = ids.ToArray();

        return await _contexto.Categorias
            .Where(c => idsProcurados.Contains(c.Id))
            .ToListAsync(ct);
    }

    public async Task<bool> ExisteComTituloAsync(
        string titulo,
        Guid? ignorarId,
        CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(titulo);

        return await _contexto.Categorias.AnyAsync(
            c => c.Titulo == titulo &&
                 (ignorarId == null || c.Id != ignorarId),
            ct);
    }

    public async Task AdicionarAsync(Categoria categoria, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(categoria);

        await _contexto.Categorias.AddAsync(categoria, ct);
    }

    public void Remover(Categoria categoria)
    {
        ArgumentNullException.ThrowIfNull(categoria);

        _contexto.Categorias.Remove(categoria);
    }
}
