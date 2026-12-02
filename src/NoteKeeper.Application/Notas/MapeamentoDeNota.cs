using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Notas;

internal static class MapeamentoDeNota
{
    public static NotaDto ParaDto(this Nota nota)
    {
        ArgumentNullException.ThrowIfNull(nota);

        return new NotaDto(
            nota.Id,
            nota.Titulo,
            nota.Descricao,
            nota.Prioridade,
            nota.Cor,
            nota.Fixada,
            nota.Arquivada,
            nota.Excluida,
            nota.ExcluidaEm,
            nota.LembreteEm,
            nota.CriadaEm,
            nota.AtualizadaEm);
    }
}
