namespace CatalogoFilmes.Domain.Entities;

public sealed class Filme
{
    public Guid Id { get; private set; }
    public string Titulo { get; private set; }
    public string Diretor { get; private set; }
    public int AnoLancamento { get; private set; }
    public bool Disponivel { get; private set; }
    public bool Removido { get; private set; }

    public Filme(Guid id, string titulo, string diretor, int anoLancamento, bool disponivel)
    {
        ValidarTitulo(titulo);
        ValidarDiretor(diretor);
        ValidarAnoLancamento(anoLancamento);

        Id = id;
        Titulo = titulo.Trim();
        Diretor = diretor.Trim();
        AnoLancamento = anoLancamento;
        Disponivel = disponivel;
        Removido = false;
    }

    public void Atualizar(string? titulo, string? diretor, int? anoLancamento, bool? disponivel)
    {
        if (titulo is not null)
        {
            ValidarTitulo(titulo);
            Titulo = titulo.Trim();
        }

        if (diretor is not null)
        {
            ValidarDiretor(diretor);
            Diretor = diretor.Trim();
        }

        if (anoLancamento is not null)
        {
            ValidarAnoLancamento(anoLancamento.Value);
            AnoLancamento = anoLancamento.Value;
        }

        if (disponivel is not null)
            Disponivel = disponivel.Value;
    }

    public void Remover()
    {
        Removido = true;
    }

    private static void ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new Domain.Exceptions.ValidacaoDomainException("O título é obrigatório.");
    }

    private static void ValidarDiretor(string diretor)
    {
        if (string.IsNullOrWhiteSpace(diretor))
            throw new Domain.Exceptions.ValidacaoDomainException("O diretor é obrigatório.");
    }

    private static void ValidarAnoLancamento(int anoLancamento)
    {
        if (anoLancamento <= 0 || anoLancamento > DateTime.UtcNow.Year)
            throw new Domain.Exceptions.ValidacaoDomainException("O ano de lançamento é inválido.");
    }
}
