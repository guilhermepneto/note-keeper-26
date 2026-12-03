using NoteKeeper.Application.Categorias;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Notas;

public sealed record NotaDto(
    Guid Id,
    string Titulo,
    string? Descricao,
    Prioridade Prioridade,
    CorNota Cor,
    bool Fixada,
    bool Arquivada,
    bool Excluida,
    DateTime? ExcluidaEm,
    DateTime? LembreteEm,
    DateTime CriadaEm,
    DateTime? AtualizadaEm,
    IReadOnlyList<CategoriaResumoDto> Categorias);
