# Desafio Técnico - Desenvolvedor(a) Backend (.NET)

## Objetivo
Avaliar sua capacidade de projetar uma API RESTful robusta, focando em modelagem de domínio, arquitetura e tomada de decisão. Queremos ver como você resolve problemas e justifica suas escolhas técnicas, demonstrando domínio além da geração automática de código.

## Contexto
Desenvolver o módulo de Gestão de Clientes de uma plataforma B2B. A API será consumida por múltiplos serviços e precisa ser consistente e de fácil manutenção. As regras mínimas estão abaixo, mas a identificação e tratamento de cenários de borda fazem parte da avaliação.

## Stack Técnica
* **Obrigatório:** .NET 9, MediatR (CQRS), xUnit + Moq (ou equivalente), SQLite (para execução sem dependências externas).
* **Livre Escolha:** ORM e bibliotecas de mapeamento (a escolha deve ser justificada no README).
* **Diferenciais:** Docker, JWT, Serilog, CI/CD, Testes de Integração.

## Diretrizes Arquiteturais
* Aplique Clean Architecture, DDD e SOLID.
* O domínio deve ser agnóstico a frameworks e concentrar as regras de negócio (ex: validações intrínsecas de entidades e Value Objects).
* Controllers devem atuar apenas como orquestradores HTTP, delegando a execução para a camada de aplicação.

## Requisitos Funcionais

1. **Cadastro de Cliente (POST /clientes)**
   * Nome Fantasia é obrigatório (defina e justifique os limites).
   * CNPJ deve ser validado matematicamente e armazenado em formato padronizado.
   * Não é permitido cadastrar CNPJs duplicados. O erro deve ser tratado como regra de negócio.
   * Retornar HTTP 201 com o header `Location`.

2. **Consulta por ID (GET /clientes/{id})**
   * Retornar o cliente ou o status HTTP adequado caso não exista.

3. **Listagem (GET /clientes)**
   * Implementar paginação.
   * Permitir filtros opcionais por Nome Fantasia e/ou CNPJ.

4. **Atualização (PUT /clientes/{id})**
   * Permitir alteração apenas do Nome Fantasia.
   * O CNPJ é imutável após a criação. Garanta essa proteção na modelagem do domínio, não apenas na borda da API.

5. **Exclusão (DELETE /clientes/{id})**
   * Implementar Soft Delete (exclusão lógica). Registros inativos não devem ser retornados nas listagens.

## Tratamento de Erros e Testes
* **Erros:** Utilize um padrão claro para respostas de erro (ex: Problem Details RFC 7807), garantindo o uso correto dos HTTP Status Codes (400, 404, 409, 500).
* **Testes:** Escreva testes automatizados focados no comportamento (Handlers e Domínio). Isole dependências externas utilizando mocks. A definição dos cenários de teste faz parte da sua avaliação.

## Entregáveis
Submeta a solução em um repositório Git público contendo:
1. O código-fonte.
2. Arquivo `.http` ou Collection (Postman/Insomnia) configurada para testar as rotas.
3. **README.md (Critério de maior peso):**
   * Instruções claras de execução local.
   * Justificativa da escolha do ORM e outras bibliotecas de terceiros.
   * Defesa das decisões arquiteturais e de modelagem.
   * Trade-offs assumidos e melhorias futuras.