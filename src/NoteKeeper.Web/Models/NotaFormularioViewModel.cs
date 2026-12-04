using System.ComponentModel.DataAnnotations;
using NoteKeeper.Application.Categorias;
using NoteKeeper.Application.Notas;
using NoteKeeper.Domain.Notas;

namespace NoteKeeper.Web.Models;

public sealed class NotaFormularioViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(
        Nota.TamanhoMaximoTitulo,
        ErrorMessage = "O título deve ter no máximo 120 caracteres.")]
    [Display(Name = "Título")]
    public string? Titulo { get; set; }

    [StringLength(
        Nota.TamanhoMaximoDescricao,
        ErrorMessage = "A descrição deve ter no máximo 4.000 caracteres.")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [EnumDataType(typeof(Prioridade), ErrorMessage = "Selecione uma prioridade válida.")]
    [Display(Name = "Prioridade")]
    public Prioridade Prioridade { get; set; } = Prioridade.Media;

    public ModoListagem Modo { get; set; } = ModoListagem.Ativas;

    public Guid? CategoriaIdFiltro { get; set; }

    public bool SemCategoria { get; set; }

    public FiltroNota Filtro => new()
    {
        Modo = Modo,
        CategoriaId = CategoriaIdFiltro,
        SemCategoria = SemCategoria
    };

    public List<Guid> CategoriaIds { get; set; } = new();

    public IReadOnlyList<CategoriaResumoDto> CategoriasDisponiveis { get; set; } =
        Array.Empty<CategoriaResumoDto>();
}
