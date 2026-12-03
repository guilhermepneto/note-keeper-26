using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Notas;

public sealed record DadosNota(
    string Titulo,
    string? Descricao,
    Prioridade Prioridade,
    IReadOnlyCollection<Guid>? CategoriaIds = null);
