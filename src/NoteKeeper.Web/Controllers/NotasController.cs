using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Application.Notas;
using NoteKeeper.Domain.Comum;
using NoteKeeper.Web.Models;

namespace NoteKeeper.Web.Controllers;

[Route("notas")]
public sealed class NotasController : Controller
{
    private readonly ServicoNota _servicoNota;

    public NotasController(ServicoNota servicoNota)
    {
        _servicoNota = servicoNota ?? throw new ArgumentNullException(nameof(servicoNota));
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? modo, CancellationToken ct)
    {
        ModoListagem modoListagem = ModoListagemDaQuery.Analisar(modo);

        IReadOnlyList<NotaDto> notas = await _servicoNota.ListarAsync(
            new FiltroNota { Modo = modoListagem },
            ct);

        return View(new NotasIndexViewModel
        {
            Modo = modoListagem,
            Notas = notas
        });
    }

    [HttpGet("criar")]
    public IActionResult Criar(string? modo)
    {
        return View(new NotaFormularioViewModel
        {
            Modo = ModoListagemDaQuery.Analisar(modo)
        });
    }

    [HttpPost("criar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(
        NotaFormularioViewModel modelo,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        try
        {
            await _servicoNota.CriarAsync(
                new DadosNota(modelo.Titulo!, modelo.Descricao, modelo.Prioridade),
                ct);
        }
        catch (ExcecaoDeDominio excecao)
        {
            ModelState.AddModelError(string.Empty, excecao.Message);
            return View(modelo);
        }

        TempData["Mensagem"] = "Nota criada com sucesso.";
        return RedirectToAction(
            nameof(Index),
            new { modo = ModoListagemDaQuery.NomeDoModo(modelo.Modo) });
    }

    [HttpGet("{id:guid}/editar")]
    public async Task<IActionResult> Editar(Guid id, string? modo, CancellationToken ct)
    {
        NotaDto? nota = await _servicoNota.ObterParaEdicaoAsync(id, ct);

        if (nota is null)
        {
            return NotFound();
        }

        return View(new NotaFormularioViewModel
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Descricao = nota.Descricao,
            Prioridade = nota.Prioridade,
            Modo = ModoListagemDaQuery.Analisar(modo)
        });
    }

    [HttpPost("{id:guid}/editar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        Guid id,
        NotaFormularioViewModel modelo,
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
            atualizou = await _servicoNota.AtualizarAsync(
                id,
                new DadosNota(modelo.Titulo!, modelo.Descricao, modelo.Prioridade),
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

        TempData["Mensagem"] = "Nota atualizada com sucesso.";
        return RedirectToAction(
            nameof(Index),
            new { modo = ModoListagemDaQuery.NomeDoModo(modelo.Modo) });
    }

    [HttpGet("{id:guid}/excluir")]
    public async Task<IActionResult> Excluir(Guid id, string? modo, CancellationToken ct)
    {
        NotaDto? nota = await _servicoNota.ObterParaEdicaoAsync(id, ct);

        if (nota is null)
        {
            return NotFound();
        }

        return View(CriarConfirmacaoDeExclusao(
            nota,
            ModoListagemDaQuery.Analisar(modo)));
    }

    [HttpPost("{id:guid}/excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(Guid id, CancellationToken ct)
    {
        bool excluiu = await _servicoNota.EnviarParaLixeiraAsync(id, ct);

        if (!excluiu)
        {
            return NotFound();
        }

        TempData["Mensagem"] = "Nota enviada para a lixeira.";
        return RedirectToAction(nameof(Index), new { modo = "ativas" });
    }

    [HttpPost("{id:guid}/restaurar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restaurar(Guid id, CancellationToken ct)
    {
        bool restaurou = await _servicoNota.RestaurarAsync(id, ct);

        if (!restaurou)
        {
            return NotFound();
        }

        TempData["Mensagem"] = "Nota restaurada.";
        return RedirectToAction(nameof(Index), new { modo = "lixeira" });
    }

    [HttpGet("{id:guid}/excluir-definitivamente")]
    public async Task<IActionResult> ExcluirDefinitivamente(Guid id, CancellationToken ct)
    {
        NotaDto? nota = await _servicoNota.ObterDaLixeiraAsync(id, ct);

        if (nota is null)
        {
            return NotFound();
        }

        return View(CriarConfirmacaoDeExclusao(nota, ModoListagem.Lixeira));
    }

    [HttpPost("{id:guid}/excluir-definitivamente")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusaoDefinitiva(Guid id, CancellationToken ct)
    {
        try
        {
            bool removeu = await _servicoNota.ExcluirDefinitivamenteAsync(id, ct);

            if (!removeu)
            {
                return NotFound();
            }
        }
        catch (ExcecaoDeDominio excecao)
        {
            TempData["Erro"] = excecao.Message;
            return RedirectToAction(nameof(Index), new { modo = "lixeira" });
        }

        TempData["Mensagem"] = "Nota excluída definitivamente.";
        return RedirectToAction(nameof(Index), new { modo = "lixeira" });
    }

    private static ExclusaoNotaViewModel CriarConfirmacaoDeExclusao(
        NotaDto nota,
        ModoListagem modo)
    {
        return new ExclusaoNotaViewModel
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Descricao = nota.Descricao,
            Prioridade = nota.Prioridade,
            ExcluidaEm = nota.ExcluidaEm,
            Modo = modo
        };
    }
}
