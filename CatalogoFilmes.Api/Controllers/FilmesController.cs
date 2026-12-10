using CatalogoFilmes.Application.DTOs;
using CatalogoFilmes.Application.Exceptions;
using CatalogoFilmes.Application.Services;
using CatalogoFilmes.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoFilmes.Api.Controllers;

[ApiController]
[Route("api/filmes")]
public sealed class FilmesController(FilmeService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(FilmeResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<FilmeResponseDto> Criar([FromBody] CriarFilmeDto dto)
    {
        try
        {
            var filme = service.Criar(dto);
            return CreatedAtAction(nameof(ObterPorId), new { id = filme.Id }, filme);
        }
        catch (ValidacaoDomainException ex)
        {
            return BadRequest(Erro("dados_invalidos", ex.Message));
        }
        catch (DuplicidadeException ex)
        {
            return Conflict(Erro("filme_duplicado", ex.Message));
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<FilmeResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<List<FilmeResponseDto>> Listar()
        => Ok(service.Listar());

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(FilmeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<FilmeResponseDto> ObterPorId(Guid id)
    {
        try
        {
            return Ok(service.Obter(id));
        }
        catch (NaoEncontradoException ex)
        {
            return NotFound(Erro("filme_nao_encontrado", ex.Message));
        }
    }

    [HttpPatch("{id:guid}")]
    [ProducesResponseType(typeof(FilmeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<FilmeResponseDto> Atualizar(Guid id, [FromBody] AtualizarFilmeDto dto)
    {
        try
        {
            return Ok(service.Atualizar(id, dto));
        }
        catch (ValidacaoDomainException ex)
        {
            return BadRequest(Erro("dados_invalidos", ex.Message));
        }
        catch (NaoEncontradoException ex)
        {
            return NotFound(Erro("filme_nao_encontrado", ex.Message));
        }
        catch (DuplicidadeException ex)
        {
            return Conflict(Erro("filme_duplicado", ex.Message));
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Remover(Guid id)
    {
        try
        {
            service.Remover(id);
            return NoContent();
        }
        catch (NaoEncontradoException ex)
        {
            return NotFound(Erro("filme_nao_encontrado", ex.Message));
        }
    }

    private static object Erro(string codigo, string mensagem)
        => new { codigo, mensagem };
}
