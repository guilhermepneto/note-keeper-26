namespace NoteKeeper.Application.Notas;

public sealed record FiltroNota
{
    public ModoListagem Modo { get; init; } = ModoListagem.Ativas;
}
