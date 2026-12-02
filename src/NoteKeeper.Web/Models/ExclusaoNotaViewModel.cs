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
}
