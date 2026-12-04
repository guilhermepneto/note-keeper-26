using NoteKeeper.Application.Categorias;
using NoteKeeper.Application.Notas;

namespace NoteKeeper.Web.Models;

public sealed class NotasIndexViewModel
{
    public FiltroNota Filtro { get; init; } = new();

    public ModoListagem Modo => Filtro.Modo;

    public IReadOnlyList<CategoriaResumoDto> Categorias { get; init; } =
        Array.Empty<CategoriaResumoDto>();

    public IReadOnlyList<NotaDto> Notas { get; init; } = Array.Empty<NotaDto>();
}
