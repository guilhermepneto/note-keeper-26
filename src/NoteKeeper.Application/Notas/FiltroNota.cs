namespace NoteKeeper.Application.Notas;

public sealed record FiltroNota
{
    public ModoListagem Modo { get; init; } = ModoListagem.Ativas;

    public Guid? CategoriaId { get; init; }

    public bool SemCategoria { get; init; }
}
