using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Application.Categorias;
using NoteKeeper.Application.Notas;
using NoteKeeper.Domain.Comum;
using NoteKeeper.Web.Models;

namespace NoteKeeper.Web.Controllers;

[Route("notas")]
public sealed class NotasController : Controller
{
    private readonly ServicoNota _servicoNota;
    private readonly ServicoCategoria _servicoCategoria;

    public NotasController(
        ServicoNota servicoNota,
        ServicoCategoria servicoCategoria)
    {
        _servicoNota = servicoNota ?? throw new ArgumentNullException(nameof(servicoNota));
        _servicoCategoria = servicoCategoria
            ?? throw new ArgumentNullException(nameof(servicoCategoria));
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        CancellationToken ct)
    {
        IReadOnlyList<CategoriaResumoDto> categorias =
            await ObterCategoriasDisponiveisAsync(ct);

        FiltroNota filtro = FiltroDeNotasDaQuery.Analisar(
            modo,
            categoriaId,
            semCategoria,
            categorias);

        IReadOnlyList<NotaDto> notas = await _servicoNota.ListarAsync(filtro, ct);

        return View(new NotasIndexViewModel
        {
            Filtro = filtro,
            Categorias = categorias,
            Notas = notas
        });
    }

    [HttpGet("criar")]
    public async Task<IActionResult> Criar(
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        CancellationToken ct)
    {
        IReadOnlyList<CategoriaResumoDto> categorias =
            await ObterCategoriasDisponiveisAsync(ct);

        FiltroNota filtro = FiltroDeNotasDaQuery.Analisar(
            modo,
            categoriaId,
            semCategoria,
            categorias);

        return View(new NotaFormularioViewModel
        {
            Modo = filtro.Modo,
            CategoriaIdFiltro = filtro.CategoriaId,
            SemCategoria = filtro.SemCategoria,
            CategoriasDisponiveis = categorias
        });
    }

    [HttpPost("criar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(
        NotaFormularioViewModel modelo,
        CancellationToken ct)
    {
        FiltroNota filtro = await PrepararFormularioAsync(modelo, ct);

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        try
        {
            await _servicoNota.CriarAsync(
                new DadosNota(
                    modelo.Titulo!,
                    modelo.Descricao,
                    modelo.Prioridade,
                    modelo.CategoriaIds),
                ct);
        }
        catch (ExcecaoDeDominio excecao)
        {
            ModelState.AddModelError(string.Empty, excecao.Message);
            return View(modelo);
        }

        TempData["Mensagem"] = "Nota criada com sucesso.";
        return RedirecionarParaListagem(filtro);
    }

    [HttpGet("{id:guid}/editar")]
    public async Task<IActionResult> Editar(
        Guid id,
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        CancellationToken ct)
    {
        NotaDto? nota = await _servicoNota.ObterParaEdicaoAsync(id, ct);

        if (nota is null)
        {
            return NotFound();
        }

        IReadOnlyList<CategoriaResumoDto> categorias =
            await ObterCategoriasDisponiveisAsync(ct);

        FiltroNota filtro = FiltroDeNotasDaQuery.Analisar(
            modo,
            categoriaId,
            semCategoria,
            categorias);

        return View(new NotaFormularioViewModel
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Descricao = nota.Descricao,
            Prioridade = nota.Prioridade,
            Modo = filtro.Modo,
            CategoriaIdFiltro = filtro.CategoriaId,
            SemCategoria = filtro.SemCategoria,
            CategoriaIds = nota.Categorias.Select(c => c.Id).ToList(),
            CategoriasDisponiveis = categorias
        });
    }

    [HttpPost("{id:guid}/editar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        Guid id,
        NotaFormularioViewModel modelo,
        CancellationToken ct)
    {
        FiltroNota filtro = await PrepararFormularioAsync(modelo, ct);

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
                new DadosNota(
                    modelo.Titulo!,
                    modelo.Descricao,
                    modelo.Prioridade,
                    modelo.CategoriaIds),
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
        return RedirecionarParaListagem(filtro);
    }

    [HttpGet("{id:guid}/excluir")]
    public async Task<IActionResult> Excluir(
        Guid id,
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        CancellationToken ct)
    {
        NotaDto? nota = await _servicoNota.ObterParaEdicaoAsync(id, ct);

        if (nota is null)
        {
            return NotFound();
        }

        IReadOnlyList<CategoriaResumoDto> categorias =
            await ObterCategoriasDisponiveisAsync(ct);

        FiltroNota filtro = FiltroDeNotasDaQuery.Analisar(
            modo,
            categoriaId,
            semCategoria,
            categorias);

        return View(CriarConfirmacaoDeExclusao(nota, filtro));
    }

    [HttpPost("{id:guid}/excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(
        Guid id,
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        CancellationToken ct)
    {
        bool excluiu = await _servicoNota.EnviarParaLixeiraAsync(id, ct);

        if (!excluiu)
        {
            return NotFound();
        }

        FiltroNota filtro = await ObterFiltroAsync(
            modo,
            categoriaId,
            semCategoria,
            ct);

        TempData["Mensagem"] = "Nota enviada para a lixeira.";
        return RedirecionarParaListagem(filtro);
    }

    [HttpPost("{id:guid}/restaurar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restaurar(
        Guid id,
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        CancellationToken ct)
    {
        bool restaurou = await _servicoNota.RestaurarAsync(id, ct);

        if (!restaurou)
        {
            return NotFound();
        }

        FiltroNota filtro = await ObterFiltroAsync(
            modo,
            categoriaId,
            semCategoria,
            ct);

        TempData["Mensagem"] = "Nota restaurada.";
        return RedirecionarParaListagem(filtro with { Modo = ModoListagem.Lixeira });
    }

    [HttpGet("{id:guid}/excluir-definitivamente")]
    public async Task<IActionResult> ExcluirDefinitivamente(
        Guid id,
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        CancellationToken ct)
    {
        NotaDto? nota = await _servicoNota.ObterDaLixeiraAsync(id, ct);

        if (nota is null)
        {
            return NotFound();
        }

        FiltroNota filtro = await ObterFiltroAsync(
            modo,
            categoriaId,
            semCategoria,
            ct);

        return View(CriarConfirmacaoDeExclusao(
            nota,
            filtro with { Modo = ModoListagem.Lixeira }));
    }

    [HttpPost("{id:guid}/excluir-definitivamente")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusaoDefinitiva(
        Guid id,
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        CancellationToken ct)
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

            FiltroNota filtroErro = await ObterFiltroAsync(
                modo,
                categoriaId,
                semCategoria,
                ct);

            return RedirecionarParaListagem(
                filtroErro with { Modo = ModoListagem.Lixeira });
        }

        FiltroNota filtro = await ObterFiltroAsync(
            modo,
            categoriaId,
            semCategoria,
            ct);

        TempData["Mensagem"] = "Nota excluída definitivamente.";
        return RedirecionarParaListagem(
            filtro with { Modo = ModoListagem.Lixeira });
    }

    private async Task<FiltroNota> PrepararFormularioAsync(
        NotaFormularioViewModel modelo,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(modelo);

        IReadOnlyList<CategoriaResumoDto> categorias =
            await ObterCategoriasDisponiveisAsync(ct);

        FiltroNota filtro = FiltroDeNotasDaQuery.Analisar(
            modelo.Modo,
            modelo.CategoriaIdFiltro,
            modelo.SemCategoria,
            categorias);

        modelo.Modo = filtro.Modo;
        modelo.CategoriaIdFiltro = filtro.CategoriaId;
        modelo.SemCategoria = filtro.SemCategoria;
        modelo.CategoriasDisponiveis = categorias;

        return filtro;
    }

    private async Task<FiltroNota> ObterFiltroAsync(
        string? modo,
        string? categoriaId,
        bool? semCategoria,
        CancellationToken ct)
    {
        IReadOnlyList<CategoriaResumoDto> categorias =
            await ObterCategoriasDisponiveisAsync(ct);

        return FiltroDeNotasDaQuery.Analisar(
            modo,
            categoriaId,
            semCategoria,
            categorias);
    }

    private async Task<IReadOnlyList<CategoriaResumoDto>> ObterCategoriasDisponiveisAsync(
        CancellationToken ct)
    {
        IReadOnlyList<CategoriaDto> categorias = await _servicoCategoria.ListarAsync(ct);

        return categorias
            .Select(categoria => new CategoriaResumoDto(categoria.Id, categoria.Titulo))
            .ToList();
    }

    private RedirectToActionResult RedirecionarParaListagem(FiltroNota filtro)
    {
        return RedirectToAction(
            nameof(Index),
            FiltroDeNotasDaQuery.ParaRota(filtro));
    }

    private static ExclusaoNotaViewModel CriarConfirmacaoDeExclusao(
        NotaDto nota,
        FiltroNota filtro)
    {
        return new ExclusaoNotaViewModel
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Descricao = nota.Descricao,
            Prioridade = nota.Prioridade,
            ExcluidaEm = nota.ExcluidaEm,
            Modo = filtro.Modo,
            CategoriaIdFiltro = filtro.CategoriaId,
            SemCategoria = filtro.SemCategoria
        };
    }
}
