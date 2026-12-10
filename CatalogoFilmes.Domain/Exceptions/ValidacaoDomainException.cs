namespace CatalogoFilmes.Domain.Exceptions;

public sealed class ValidacaoDomainException(string message) : Exception(message);
