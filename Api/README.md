# ClienteApi - Gestão de Clientes B2B (.NET 9 / 10)

API RESTful para gestão de clientes de plataforma B2B desenvolvida com Clean Architecture, DDD, CQRS (MediatR) e SOLID.

## Sumário
- [Arquitetura](#arquitetura)
- [Tecnologias e Justificativas](#tecnologias-e-justificativas)
- [Regras de Negócio e Modelagem](#regras-de-negócio-e-modelagem)
- [Endpoints](#endpoints)
- [Tratamento de Erros (RFC 7807)](#tratamento-de-erros-rfc-7807)
- [Execução Local](#execução-local)
- [Execução via Docker](#execução-via-docker)
- [Testes Automatizados](#testes-automatizados)
- [CI/CD](#cicd)
- [Trade-offs e Melhorias Futuras](#trade-offs-e-melhorias-futuras)

---

## Arquitetura

Estrutura de projetos em `Api/src`:

```
Api/src/
├── ClienteApi.Domain          # Entidades, Value Objects (CNPJ), Exceções e Interfaces
├── ClienteApi.Application     # Commands, Queries, Handlers (MediatR), DTOs e Validadores
├── ClienteApi.Infrastructure  # EF Core DbContext, Mapeamentos Fluent API e SQLite
├── ClienteApi.Api             # Controllers HTTP, Middlewares (RFC 7807) e Injeção de Dependência
└── ClienteApi.Test            # Testes automatizados (xUnit + Moq)
```

Principais diretrizes:
* Clean Architecture e DDD: Domínio agnóstico de frameworks com validações intrínsecas.
* CQRS: Separação de escrita e leitura usando MediatR.
* Controllers: Apenas orquestradores HTTP que delegam a execução para a camada de Application.

---

## Tecnologias e Justificativas

1. .NET 9 / 10 SDK: Framework principal.
2. Entity Framework Core + SQLite: Mapeamento relacional e o SQlite foi utilizado apenas para facilitar os testes locais, se fosse algo mais concreto e que fosse para produção o ideal seria utilizar um PostgreSQL por exemplo.
3. MediatR: Desacoplamento entre Controllers e Application via CQRS.
4. FluentValidation: Validação declarativa de entrada na camada Application.
5. Mapeamento de DTOs: Escolhi fazer um mapeamento manual ao inves de usar o automapper, devido a pequena quantidade de casos de uso e dtos, para não adicionar uma dependencia desnecessaria ao projeto. Lógico, se a aplicação crescer, a melhor opção seria utilizar o AutoMapper para facilitar a manutenção.

---

## Regras de Negócio e Modelagem

1. Value Object Cnpj: Validação matemática dos dígitos verificadores. Apenas dígitos numéricos são armazenados.
2. Imutabilidade do CNPJ: Protegida na entidade `Client` (sem setters públicos ou métodos de alteração).
3. Nome Fantasia: Obrigatório com tamanho entre 2 e 200 caracteres.
4. Duplicidade de CNPJ: Retorna HTTP 409 (Conflict).
5. Soft Delete: Exclusão lógica via flag `IsActive`. Registros inativos são ignorados em pesquisas.

---

## Endpoints

| Método | Endpoint | Descrição | Sucesso | Erro |
| :--- | :--- | :--- | :--- | :--- |
| POST | /clientes | Cadastra cliente | 201 Created | 400, 409 |
| GET | /clientes/{id} | Busca por ID | 200 OK | 404 |
| GET | /clientes | Listagem paginada (filtros por nomeFantasia e cnpj) | 200 OK | 400 |
| PUT | /clientes/{id} | Atualiza Nome Fantasia | 204 No Content | 400, 404 |
| DELETE | /clientes/{id} | Soft Delete do cliente | 204 No Content | 404 |

Arquivo de requisições de teste em [`Api/src/ClienteApi.Api/ClienteApi.Api.http`](file:///c:/Users/senna/OneDrive/Documentos/ApiCliente/Api/src/ClienteApi.Api/ClienteApi.Api.http).

Swagger: http://localhost:8080/swagger

Seq: http://localhost:8082/

---

## Tratamento de Erros (RFC 7807)

Erros e validações são tratados pelo `GlobalExceptionMiddleware` seguindo a RFC 7807 (Problem Details):

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.8",
  "title": "Conflito de Registro",
  "status": 409,
  "detail": "Já existe um cliente cadastrado com o CNPJ informado."
}
```

---

## Execução Local

### Pré-requisito
* .NET SDK 9 ou 10

### Comandos:
```bash
dotnet run --project Api/src/ClienteApi.Api/ClienteApi.Api.csproj
```
API disponível em `http://localhost:5207`.

---

## Execução via Docker

```bash
docker compose up --build
```
API disponível em `http://localhost:8080`.

### Inspeção do Banco de Dados no Container

Como o SQLite utiliza o modo WAL (Write-Ahead Logging), copie todo o diretório de dados para incluir os logs de transação atualizados (`.db-wal` e `.db-shm`):

```bash
docker cp cliente_api_container:/app/data/. ./
```

Para consultar os registros diretamente via CLI do SQLite:

```bash
sqlite3 cliente.db "SELECT Id, NomeFantasia, CNPJ, IsActive FROM Clientes;"
```

---

## Testes Automatizados

```bash
dotnet test Api/ClienteApi.slnx
```

---

## CI/CD

Pipeline configurada em [`.github/workflows/ci.yml`](file:///c:/Users/senna/OneDrive/Documentos/ApiCliente/.github/workflows/ci.yml) para restore, build, execução de testes e build da imagem Docker.

---

## Trade-offs e Melhorias Futuras

Trade-offs:
1. Mapeamento Manual vs AutoMapper: Mapeamento direto em DTOs mantendo o projeto sem bibliotecas extras desnecessárias para o tamanho atual.
2. SQLite: Facilidade de execução local sem contêiner de banco de dados.

Melhorias Futuras:
* Autenticação e Autorização com JWT.
* Logging Estruturado com Serilog.
* Cache distribuído com Redis.
