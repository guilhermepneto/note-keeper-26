using NoteKeeper.Application.Notas;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Web.Models;

public sealed class ExclusaoNotaViewModel
{
    public Guid Id { get; init; }

    public string Titulo { get; init; } = string.Empty;

    public string? Descricao { get; init; }

    public Prioridade Prioridade { get; init; }

    public DateTime? ExcluidaEm { get; init; }

    public ModoListagem Modo { get; init; } = ModoListagem.Ativas;

    public Guid? CategoriaIdFiltro { get; init; }

    public bool SemCategoria { get; init; }

    public FiltroNota Filtro => new()
    {
        Modo = Modo,
        CategoriaId = CategoriaIdFiltro,
        SemCategoria = SemCategoria
    };
}
