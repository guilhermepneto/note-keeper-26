using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoteKeeper.Application.Categorias;
using NoteKeeper.Application.Comum;
using NoteKeeper.Application.Notas;
using NoteKeeper.Infrastructure.Persistencia;
using NoteKeeper.Infrastructure.Persistencia.Repositorios;

namespace NoteKeeper.Infrastructure;

public static class InjecaoDeDependencia
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection servicos,
        IConfiguration configuracao)
    {
        string? conexao = configuracao.GetConnectionString("NoteKeeper");

        if (string.IsNullOrWhiteSpace(conexao))
        {
            throw new InvalidOperationException(
                "A connection string 'NoteKeeper' não foi configurada. " +
                "Defina-a em appsettings.Development.json ou em user secrets.");
        }

        servicos.AddDbContext<ContextoNoteKeeper>(opcoes => opcoes.UseSqlServer(conexao));

        servicos.AddScoped<RepositorioNota>();
        servicos.AddScoped<IRepositorioNota>(provedor => provedor.GetRequiredService<RepositorioNota>());
        servicos.AddScoped<IUnidadeDeTrabalho>(provedor => provedor.GetRequiredService<RepositorioNota>());

        servicos.AddScoped<RepositorioCategoria>();
        servicos.AddScoped<IRepositorioCategoria>(provedor => provedor.GetRequiredService<RepositorioCategoria>());

        return servicos;
    }
}