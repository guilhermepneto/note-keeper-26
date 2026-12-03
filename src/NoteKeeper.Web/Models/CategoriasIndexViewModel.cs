using NoteKeeper.Application.Categorias;

namespace NoteKeeper.Web.Models;

public sealed class CategoriasIndexViewModel
{
    public IReadOnlyList<CategoriaDto> Categorias { get; init; } = Array.Empty<CategoriaDto>();
}
