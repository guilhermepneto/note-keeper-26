using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Application.Categorias;
using NoteKeeper.Domain.Comum;
using NoteKeeper.Web.Models;

namespace NoteKeeper.Web.Controllers;

[Route("categorias")]
public sealed class CategoriasController : Controller
{
    private readonly ServicoCategoria _servicoCategoria;

    public CategoriasController(ServicoCategoria servicoCategoria)
    {
        _servicoCategoria = servicoCategoria
            ?? throw new ArgumentNullException(nameof(servicoCategoria));
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        IReadOnlyList<CategoriaDto> categorias = await _servicoCategoria.ListarAsync(ct);

        return View(new CategoriasIndexViewModel
        {
            Categorias = categorias
        });
    }

    [HttpGet("criar")]
    public IActionResult Criar()
    {
        return View(new CategoriaFormularioViewModel());
    }

    [HttpPost("criar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(
        CategoriaFormularioViewModel modelo,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        try
        {
            await _servicoCategoria.CriarAsync(
                new DadosCategoria(modelo.Titulo!),
                ct);
        }
        catch (ExcecaoDeDominio excecao)
        {
            ModelState.AddModelError(string.Empty, excecao.Message);
            return View(modelo);
        }

        TempData["Mensagem"] = "Categoria criada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:guid}/editar")]
    public async Task<IActionResult> Editar(Guid id, CancellationToken ct)
    {
        CategoriaDto? categoria = await _servicoCategoria.ObterParaEdicaoAsync(id, ct);

        if (categoria is null)
        {
            return NotFound();
        }

        return View(new CategoriaFormularioViewModel
        {
            Id = categoria.Id,
            Titulo = categoria.Titulo
        });
    }

    [HttpPost("{id:guid}/editar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        Guid id,
        CategoriaFormularioViewModel modelo,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            modelo.Id = id;
            return View(modelo);
        }

        bool atualizou;

        try
        {
            atualizou = await _servicoCategoria.AtualizarAsync(
                id,
                new DadosCategoria(modelo.Titulo!),
                ct);
        }
        catch (ExcecaoDeDominio excecao)
        {
            modelo.Id = id;
            ModelState.AddModelError(string.Empty, excecao.Message);
            return View(modelo);
        }

        if (!atualizou)
        {
            return NotFound();
        }

        TempData["Mensagem"] = "Categoria atualizada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id:guid}/excluir")]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct)
    {
        CategoriaDto? categoria = await _servicoCategoria.ObterParaExclusaoAsync(id, ct);

        if (categoria is null)
        {
            return NotFound();
        }

        return View(new ExclusaoCategoriaViewModel
        {
            Id = categoria.Id,
            Titulo = categoria.Titulo,
            QuantidadeDeNotas = categoria.QuantidadeDeNotas
        });
    }

    [HttpPost("{id:guid}/excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(Guid id, CancellationToken ct)
    {
        bool excluiu;

        try
        {
            excluiu = await _servicoCategoria.ExcluirAsync(id, ct);
        }
        catch (ExcecaoDeDominio excecao)
        {
            TempData["Erro"] = excecao.Message;
            return RedirectToAction(nameof(Index));
        }

        if (!excluiu)
        {
            return NotFound();
        }

        TempData["Mensagem"] = "Categoria excluída e notas vinculadas enviadas para a lixeira.";
        return RedirectToAction(nameof(Index));
    }
}
