using NoteKeeper.Application.Categorias;
using NoteKeeper.Application.Notas;

namespace NoteKeeper.Web.Models;

public static class FiltroDeNotasDaQuery
{
    public static FiltroNota Analisar(
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        IReadOnlyCollection<CategoriaResumoDto> categorias)
    {
        ArgumentNullException.ThrowIfNull(categorias);

        Guid? categoriaSelecionada = null;

        if (Guid.TryParse(categoriaId, out Guid id))
        {
            categoriaSelecionada = id;
        }

        return Analisar(
            ModoListagemDaQuery.Analisar(modo),
            categoriaSelecionada,
            semCategoria == true,
            categorias);
    }

    public static FiltroNota Analisar(
        ModoListagem modo,
        Guid? categoriaId,
        bool semCategoria,
        IReadOnlyCollection<CategoriaResumoDto> categorias)
    {
        ArgumentNullException.ThrowIfNull(categorias);

        Guid? categoriaSelecionada = null;

        if (categoriaId is Guid id &&
            categorias.Any(categoria => categoria.Id == id))
        {
            categoriaSelecionada = id;
        }

        return new FiltroNota
        {
            Modo = modo,
            CategoriaId = categoriaSelecionada,
            SemCategoria = categoriaSelecionada is null && semCategoria
        };
    }

    public static Dictionary<string, string> ParaRota(FiltroNota filtro)
    {
        ArgumentNullException.ThrowIfNull(filtro);

        Dictionary<string, string> valores = new()
        {
            ["modo"] = ModoListagemDaQuery.NomeDoModo(filtro.Modo)
        };

        if (filtro.CategoriaId is Guid categoriaId)
        {
            valores["categoriaId"] = categoriaId.ToString();
        }
        else if (filtro.SemCategoria)
        {
            valores["semCategoria"] = "true";
        }

        return valores;
    }

    public static Dictionary<string, string> ParaRota(FiltroNota filtro, Guid notaId)
    {
        Dictionary<string, string> valores = ParaRota(filtro);
        valores["id"] = notaId.ToString();
        return valores;
    }
}
