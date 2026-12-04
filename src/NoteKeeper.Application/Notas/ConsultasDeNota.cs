using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Application.Notas;

public static class ConsultasDeNota
{
    public static IQueryable<Nota> AplicarModo(this IQueryable<Nota> consulta, ModoListagem modo)
    {
        ArgumentNullException.ThrowIfNull(consulta);

        return modo switch
        {
            ModoListagem.Ativas => consulta.Where(n => !n.Excluida && !n.Arquivada),
            ModoListagem.Arquivadas => consulta.Where(n => !n.Excluida && n.Arquivada),
            ModoListagem.Lixeira => consulta.Where(n => n.Excluida),
            _ => throw new ArgumentOutOfRangeException(
                nameof(modo), modo, "O modo de listagem informado é inválido.")
        };
    }

    public static IQueryable<Nota> AplicarCategoria(
        this IQueryable<Nota> consulta,
        Guid? categoriaId,
        bool semCategoria)
    {
        ArgumentNullException.ThrowIfNull(consulta);

        if (categoriaId is Guid id)
        {
            return consulta.Where(n => n.Categorias.Any(c => c.Id == id));
        }

        if (semCategoria)
        {
            return consulta.Where(n => !n.Categorias.Any());
        }

        return consulta;
    }

    public static IQueryable<Nota> OrdenarParaListagem(this IQueryable<Nota> consulta, ModoListagem modo)
    {
        ArgumentNullException.ThrowIfNull(consulta);

        return modo == ModoListagem.Lixeira
            ? consulta.OrderByDescending(n => n.ExcluidaEm)
            : consulta.OrderByDescending(n => n.AtualizadaEm ?? n.CriadaEm);
    }
}
