namespace NoteKeeper.Application.Categorias;

public sealed record CategoriaDto(
    Guid Id,
    string Titulo,
    int QuantidadeDeNotas,
    DateTime CriadaEm);
