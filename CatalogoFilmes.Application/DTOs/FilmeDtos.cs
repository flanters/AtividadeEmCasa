namespace CatalogoFilmes.Application.DTOs;

public sealed class CriarFilmeDto
{
    public required string Titulo { get; init; }
    public required string Diretor { get; init; }
    public required int AnoLancamento { get; init; }
    public required bool Disponivel { get; init; }
}

public sealed class AtualizarFilmeDto
{
    public string? Titulo { get; init; }
    public string? Diretor { get; init; }
    public int? AnoLancamento { get; init; }
    public bool? Disponivel { get; init; }
}

public sealed record FilmeResponseDto(
    Guid Id,
    string Titulo,
    string Diretor,
    int AnoLancamento,
    bool Disponivel);
