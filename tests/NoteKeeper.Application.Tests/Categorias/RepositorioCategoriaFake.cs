using NoteKeeper.Application.Categorias;
using NoteKeeper.Domain.Categorias;

namespace NoteKeeper.Application.Tests.Categorias;

internal sealed class RepositorioCategoriaFake : IRepositorioCategoria
{
    public List<Categoria> Categorias { get; } = new();

    public Task<Categoria?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(Categorias.FirstOrDefault(c => c.Id == id));
    }

    public Task<Categoria?> ObterComNotasAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(Categorias.FirstOrDefault(c => c.Id == id));
    }

    public Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken ct = default)
    {
        IReadOnlyList<Categoria> resultado = Categorias
            .OrderBy(c => c.Titulo, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return Task.FromResult(resultado);
    }

    public Task<IReadOnlyList<Categoria>> ListarPorIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct = default)
    {
        HashSet<Guid> idsProcurados = ids.ToHashSet();

        IReadOnlyList<Categoria> resultado = Categorias
            .Where(c => idsProcurados.Contains(c.Id))
            .ToList();

        return Task.FromResult(resultado);
    }

    public Task<bool> ExisteComTituloAsync(
        string titulo,
        Guid? ignorarId,
        CancellationToken ct = default)
    {
        bool existe = Categorias.Any(c =>
            (ignorarId is null || c.Id != ignorarId) &&
            string.Equals(c.Titulo, titulo, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(existe);
    }

    public Task AdicionarAsync(Categoria categoria, CancellationToken ct = default)
    {
        Categorias.Add(categoria);

        return Task.CompletedTask;
    }

    public void Remover(Categoria categoria)
    {
        Categorias.Remove(categoria);
    }
}
