using Microsoft.EntityFrameworkCore;
using NoteKeeper.Application.Comum;
using NoteKeeper.Application.Notas;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Infrastructure.Persistencia.Repositorios;

public sealed class RepositorioNota : IRepositorioNota, IUnidadeDeTrabalho
{
    private readonly ContextoNoteKeeper _contexto;

    public RepositorioNota(ContextoNoteKeeper contexto)
    {
        _contexto = contexto ?? throw new ArgumentNullException(nameof(contexto));
    }

    public async Task<Nota?> ObterPorIdAsync(
        Guid id,
        bool incluirExcluidas,
        CancellationToken ct = default)
    {
        IQueryable<Nota> consulta = _contexto.Notas.Include(n => n.Categorias);

        if (incluirExcluidas)
        {
            consulta = consulta.IgnoreQueryFilters();
        }

        return await consulta.FirstOrDefaultAsync(n => n.Id == id, ct);
    }

    public async Task<IReadOnlyList<Nota>> ListarAsync(
        FiltroNota filtro,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(filtro);

        return await _contexto.Notas
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(n => n.Categorias)
            .AplicarModo(filtro.Modo)
            .AplicarCategoria(filtro.CategoriaId, filtro.SemCategoria)
            .OrdenarParaListagem(filtro.Modo)
            .ToListAsync(ct);
    }

    public async Task AdicionarAsync(Nota nota, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(nota);

        await _contexto.Notas.AddAsync(nota, ct);
    }

    public void Remover(Nota nota)
    {
        ArgumentNullException.ThrowIfNull(nota);

        _contexto.Notas.Remove(nota);
    }

    public Task<int> SalvarAlteracoesAsync(CancellationToken ct = default)
    {
        return _contexto.SaveChangesAsync(ct);
    }
}
