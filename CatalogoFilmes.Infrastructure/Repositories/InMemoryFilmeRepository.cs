using CatalogoFilmes.Domain.Entities;
using CatalogoFilmes.Domain.Repositories;

namespace CatalogoFilmes.Infrastructure.Repositories;

public sealed class InMemoryFilmeRepository : IFilmeRepository
{
    private readonly List<Filme> filmes = [];
    private readonly Lock sync = new();

    public Filme Criar(Filme filme)
    {
        lock (sync)
        {
            filmes.Add(filme);
            return filme;
        }
    }

    public List<Filme> ListarAtivos()
    {
        lock (sync)
            return filmes.Where(f => !f.Removido).ToList();
    }

    public Filme? ObterAtivoPorId(Guid id)
    {
        lock (sync)
            return filmes.SingleOrDefault(f => f.Id == id && !f.Removido);
    }

    public Filme? ObterAtivoPorTituloEDiretor(string titulo, string diretor, Guid? excluirId = null)
    {
        lock (sync)
        {
            return filmes.SingleOrDefault(f =>
                !f.Removido
                && (excluirId is null || f.Id != excluirId.Value)
                && string.Equals(f.Titulo, titulo.Trim(), StringComparison.OrdinalIgnoreCase)
                && string.Equals(f.Diretor, diretor.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }

    public void Atualizar(Filme filme)
    {
        lock (sync)
        {
            var existente = filmes.FindIndex(f => f.Id == filme.Id);
            if (existente >= 0)
                filmes[existente] = filme;
        }
    }
}
