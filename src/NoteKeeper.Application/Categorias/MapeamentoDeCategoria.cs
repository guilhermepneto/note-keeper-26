using NoteKeeper.Domain.Categorias;

namespace NoteKeeper.Application.Categorias;

internal static class MapeamentoDeCategoria
{
    public static CategoriaDto ParaDto(this Categoria categoria)
    {
        ArgumentNullException.ThrowIfNull(categoria);

        return new CategoriaDto(
            categoria.Id,
            categoria.Titulo,
            categoria.Notas.Count(nota => !nota.Excluida),
            categoria.CriadaEm);
    }

    public static CategoriaResumoDto ParaResumoDto(this Categoria categoria)
    {
        ArgumentNullException.ThrowIfNull(categoria);

        return new CategoriaResumoDto(categoria.Id, categoria.Titulo);
    }
}
