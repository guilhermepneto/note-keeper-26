using NoteKeeper.Application.Comum;
using NoteKeeper.Application.Notas;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Tests.Notas;

internal sealed class RepositorioNotaFake : IRepositorioNota
{
    public List<Nota> Notas { get; } = new();

    public Task<Nota?> ObterPorIdAsync(
        Guid id,
        bool incluirExcluidas,
        CancellationToken ct = default)
    {
        Nota? nota = Notas.FirstOrDefault(n => n.Id == id);

        if (nota is null || (!incluirExcluidas && nota.Excluida))
        {
            return Task.FromResult<Nota?>(null);
        }

        return Task.FromResult<Nota?>(nota);
    }

    public Task<IReadOnlyList<Nota>> ListarAsync(
        FiltroNota filtro,
        CancellationToken ct = default)
    {
        IReadOnlyList<Nota> resultado = Notas.AsQueryable()
            .AplicarModo(filtro.Modo)
            .AplicarCategoria(filtro.CategoriaId, filtro.SemCategoria)
            .OrdenarParaListagem(filtro.Modo)
            .ToList();

        return Task.FromResult(resultado);
    }

    public Task AdicionarAsync(Nota nota, CancellationToken ct = default)
    {
        Notas.Add(nota);

        return Task.CompletedTask;
    }

    public void Remover(Nota nota)
    {
        Notas.Remove(nota);
    }
}

internal sealed class UnidadeDeTrabalhoFake : IUnidadeDeTrabalho
{
    public int Salvamentos { get; private set; }

    public Task<int> SalvarAlteracoesAsync(CancellationToken ct = default)
    {
        Salvamentos++;

        return Task.FromResult(Salvamentos);
    }
}
