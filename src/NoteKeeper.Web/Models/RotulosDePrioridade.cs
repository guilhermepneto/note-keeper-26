using Microsoft.AspNetCore.Mvc.Rendering;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Web.Models;

public static class RotulosDePrioridade
{
    private static readonly IReadOnlyDictionary<Prioridade, string> Rotulos =
        new Dictionary<Prioridade, string>
        {
            [Prioridade.Baixa] = "Baixa",
            [Prioridade.Media] = "Média",
            [Prioridade.Alta] = "Alta",
            [Prioridade.Urgente] = "Urgente"
        };

    public static string Obter(Prioridade prioridade)
    {
        return Rotulos.TryGetValue(prioridade, out string? rotulo)
            ? rotulo
            : prioridade.ToString();
    }

    public static IEnumerable<SelectListItem> Opcoes()
    {
        return Enum.GetValues<Prioridade>()
            .Select(prioridade => new SelectListItem(Obter(prioridade), prioridade.ToString()));
    }
}
