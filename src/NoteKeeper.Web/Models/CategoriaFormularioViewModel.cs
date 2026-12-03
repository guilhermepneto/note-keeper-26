using System.ComponentModel.DataAnnotations;
using NoteKeeper.Domain.Categorias;

namespace NoteKeeper.Web.Models;

public sealed class CategoriaFormularioViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(
        Categoria.TamanhoMaximoTitulo,
        ErrorMessage = "O título deve ter no máximo 60 caracteres.")]
    [Display(Name = "Título")]
    public string? Titulo { get; set; }
}
