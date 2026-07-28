# AGENTS.md — Regras do Projeto ClienteApi

## ARQUITETURA DO PROJETO
- Projeto backend: C# .NET 9 Web API.
- Padrão arquitetural: Clean Architecture, DDD, CQRS (com MediatR) e SOLID.

## ESTRUTURA DE CAMADAS (Api/src)
1. ClienteApi.Domain: Entidades, Value Objects (CNPJ), Interfaces. Agnóstico de infraestrutura.
2. ClienteApi.Application: Commands, Queries, Handlers (MediatR), DTOs.
3. ClienteApi.Infrastructure: Implementações de repositório, SQLite, DbContext.
4. ClienteApi.Api: Controllers (apenas orquestradores HTTP via MediatR), Program.cs.
5. ClienteApi.Test: Testes automatizados (xUnit + Moq) focados em Handlers e Domínio.

## DIRETRIZES TÉCNICAS E DE NEGÓCIO
- O CNPJ é obrigatório, validado matematicamente, não pode ser duplicado e é imutável após a criação.
- A exclusão de clientes deve ser lógica (Soft Delete).
- O tratamento de erros deve seguir a RFC 7807 (Problem Details).
- O banco de dados a ser utilizado é o SQLite.

## REGRAS DE COMPORTAMENTO DA IA
- Siga estritamente as regras definidas neste arquivo e em `.agents/rules/backend-rules.md`.
- Leia o arquivo README.md para entender os requisitos do desafio técnico.
- Escreva código direto e conciso, sem enfeites visuais ou emojis.
- Aplique design patterns exigidos (CQRS, MediatR, DDD) em todas as implementações, delegando execução dos Controllers para a camada de Application.
