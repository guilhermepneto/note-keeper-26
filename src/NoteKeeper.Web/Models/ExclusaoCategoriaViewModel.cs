namespace NoteKeeper.Web.Models;

public sealed class ExclusaoCategoriaViewModel
{
    public Guid Id { get; init; }

    public string Titulo { get; init; } = string.Empty;

    public int QuantidadeDeNotas { get; init; }
}
