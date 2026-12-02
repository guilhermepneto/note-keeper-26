using NoteKeeper.Application.Notas;

namespace NoteKeeper.Web.Models;

public sealed class NotasIndexViewModel
{
    public ModoListagem Modo { get; init; } = ModoListagem.Ativas;

    public IReadOnlyList<NotaDto> Notas { get; init; } = Array.Empty<NotaDto>();
}
