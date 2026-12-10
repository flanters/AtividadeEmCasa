using CatalogoFilmes.Application.DTOs;
using CatalogoFilmes.Application.Exceptions;
using CatalogoFilmes.Domain.Entities;
using CatalogoFilmes.Domain.Repositories;

namespace CatalogoFilmes.Application.Services;

public sealed class FilmeService(IFilmeRepository repository)
{
    public FilmeResponseDto Criar(CriarFilmeDto dto)
    {
        var filme = new Filme(Guid.NewGuid(), dto.Titulo, dto.Diretor, dto.AnoLancamento, dto.Disponivel);

        if (repository.ObterAtivoPorTituloEDiretor(filme.Titulo, filme.Diretor) is not null)
            throw new DuplicidadeException("Já existe um filme ativo com este título e diretor.");

        repository.Criar(filme);
        return ParaDto(filme);
    }

    public List<FilmeResponseDto> Listar()
        => repository.ListarAtivos().Select(ParaDto).ToList();

    public FilmeResponseDto Obter(Guid id)
    {
        var filme = repository.ObterAtivoPorId(id)
            ?? throw new NaoEncontradoException("Filme não encontrado.");

        return ParaDto(filme);
    }

    public FilmeResponseDto Atualizar(Guid id, AtualizarFilmeDto dto)
    {
        var filme = repository.ObterAtivoPorId(id)
            ?? throw new NaoEncontradoException("Filme não encontrado.");

        var candidato = new Filme(
            filme.Id,
            dto.Titulo ?? filme.Titulo,
            dto.Diretor ?? filme.Diretor,
            dto.AnoLancamento ?? filme.AnoLancamento,
            dto.Disponivel ?? filme.Disponivel);

        if (repository.ObterAtivoPorTituloEDiretor(candidato.Titulo, candidato.Diretor, id) is not null)
            throw new DuplicidadeException("Já existe um filme ativo com este título e diretor.");

        filme.Atualizar(dto.Titulo, dto.Diretor, dto.AnoLancamento, dto.Disponivel);
        repository.Atualizar(filme);
        return ParaDto(filme);
    }

    public void Remover(Guid id)
    {
        var filme = repository.ObterAtivoPorId(id)
            ?? throw new NaoEncontradoException("Filme não encontrado.");

        filme.Remover();
        repository.Atualizar(filme);
    }

    private static FilmeResponseDto ParaDto(Filme filme)
        => new(filme.Id, filme.Titulo, filme.Diretor, filme.AnoLancamento, filme.Disponivel);
}
