using CatalogoFilmes.Domain.Entities;

namespace CatalogoFilmes.Domain.Repositories;

public interface IFilmeRepository
{
    Filme Criar(Filme filme);
    List<Filme> ListarAtivos();
    Filme? ObterAtivoPorId(Guid id);
    Filme? ObterAtivoPorTituloEDiretor(string titulo, string diretor, Guid? excluirId = null);
    void Atualizar(Filme filme);
}
