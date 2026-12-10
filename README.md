# Catálogo de Filmes

API ASP.NET Core .NET 10 com Controllers para gerenciamento de filmes em memória.

## Projetos

- `CatalogoFilmes.Domain`: entidade, exceções e interface de repositório.
- `CatalogoFilmes.Application`: DTOs e casos de uso.
- `CatalogoFilmes.Infrastructure`: repositório em memória usando `List<Filme>`.
- `CatalogoFilmes.Api`: Controllers, configuração de DI e OpenAPI.

## Executar

```powershell
dotnet run --project CatalogoFilmes.Api/CatalogoFilmes.Api.csproj
```

Com ambiente de desenvolvimento, o documento OpenAPI fica disponível em:

- `/openapi/v1.json`

## Endpoints

- `POST /api/filmes`: criar filme.
- `GET /api/filmes`: listar filmes ativos.
- `GET /api/filmes/{id}`: consultar filme ativo.
- `PATCH /api/filmes/{id}`: atualizar parcialmente.
- `DELETE /api/filmes/{id}`: excluir logicamente.

## Retornos

- `200`: consulta ou listagem bem-sucedida.
- `201`: filme criado.
- `204`: filme removido logicamente.
- `400`: dados inválidos.
- `404`: filme inexistente ou removido.
- `409`: título e diretor duplicados.

Os dados são mantidos apenas enquanto o processo da API estiver em execução.
