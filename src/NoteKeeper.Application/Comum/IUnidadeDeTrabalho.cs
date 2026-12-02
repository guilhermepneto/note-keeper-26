namespace NoteKeeper.Application.Comum;

public interface IUnidadeDeTrabalho
{
    Task<int> SalvarAlteracoesAsync(CancellationToken ct = default);
}
