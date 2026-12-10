namespace CatalogoFilmes.Application.Exceptions;

public sealed class NaoEncontradoException(string message) : Exception(message);

public sealed class DuplicidadeException(string message) : Exception(message);
