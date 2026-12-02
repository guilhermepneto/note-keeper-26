using NoteKeeper.Application.Notas;

namespace NoteKeeper.Web.Models;

public static class ModoListagemDaQuery
{
    public static ModoListagem Analisar(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return ModoListagem.Ativas;
        }

        foreach (ModoListagem modo in Enum.GetValues<ModoListagem>())
        {
            if (string.Equals(modo.ToString(), valor, StringComparison.OrdinalIgnoreCase))
            {
                return modo;
            }
        }

        return ModoListagem.Ativas;
    }

    public static string NomeDoModo(ModoListagem modo)
    {
        return modo switch
        {
            ModoListagem.Arquivadas => "arquivadas",
            ModoListagem.Lixeira => "lixeira",
            _ => "ativas"
        };
    }
}
