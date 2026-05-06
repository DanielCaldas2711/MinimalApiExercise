# 📝 To-Do List Minimal API - ASP.NET Core 10

Este projeto é uma API Web mínima (Minimal API) desenvolvida em **.NET 10** com **ASP.NET Core**. O projeto foi construído com base no [tutorial oficial da Microsoft](https://learn.microsoft.com/en-us/aspnet/core/tutorials/min-web-api?view=aspnetcore-10.0&tabs=visual-studio), focado na criação de um serviço leve e eficiente para gerenciamento de tarefas (To-Do List).

## 🚀 Tecnologias Utilizadas

* **[.NET 10](https://dotnet.microsoft.com/):** A versão mais recente e performática da plataforma de desenvolvimento.
* **[ASP.NET Core (Minimal APIs)](https://learn.microsoft.com/pt-br/aspnet/core/fundamentals/minimal-apis):** Uma abordagem simplificada para criar APIs HTTP com código conciso, utilizando o modelo de hospedagem moderno do .NET.
* **[Entity Framework Core (EF Core)](https://learn.microsoft.com/pt-br/ef/core/):** O ORM padrão do ecossistema .NET para mapeamento objeto-relacional.
* **EF Core In-Memory Database:** Banco de dados temporário em memória para facilitar o desenvolvimento e testes sem dependências externas.

## 🧠 Habilidades Reforçadas

Este projeto serviu para consolidar conceitos fundamentais de desenvolvimento backend moderno:

1.  **Configuração de Middleware e Builder:** Uso do `WebApplication.CreateBuilder` para configurar serviços e o pipeline de requisições.
2.  **Injeção de Dependência (DI):** Registro e consumo do contexto do banco de dados (`TodoDb`) de forma nativa.
3.  **Agrupamento de Rotas (Route Groups):** Organização de endpoints relacionados através do `MapGroup`, reduzindo repetição de código e melhorando a legibilidade.
4.  **Operações CRUD Assíncronas:** Implementação completa de fluxos de Criar, Ler, Atualizar e Deletar utilizando `async/await`.
5.  **Gerenciamento de Respostas HTTP:** Uso da classe `Results` para retornar códigos de status apropriados (`200 OK`, `201 Created`, `204 NoContent`, `404 NotFound`).
6.  **Lógica de Atualização Parcial (PATCH):** Implementação manual de atualização seletiva de campos em uma entidade existente.

## 🔗 Documentação dos Endpoints

A API está organizada sob o prefixo `/todoitems`.

| Método | Endpoint | Descrição |
| :--- | :--- | :--- |
| **GET** | `/` | Página de boas-vindas da API. |
| **GET** | `/todoitems` | Lista todas as tarefas. |
| **GET** | `/todoitems/complete` | Lista apenas tarefas marcadas como concluídas. |
| **GET** | `/todoitems/{id}` | Busca uma tarefa específica pelo ID. |
| **POST** | `/todoitems` | Cria uma nova tarefa no sistema. |
| **PUT** | `/todoitems/{id}` | Atualiza uma tarefa existente (Substituição total). |
| **PATCH** | `/todoitems/{id}` | Atualiza campos específicos de uma tarefa. |
| **DELETE** | `/todoitems/{id}` | Remove uma tarefa do sistema. |

## 🛠️ Como Executar

1.  Tenha o **SDK do .NET 10** instalado.
2.  Clone o repositório ou copie os arquivos do projeto.
3.  No terminal, dentro da pasta do projeto, execute:
    ```bash
    dotnet run
    ```
---
*Este projeto foi desenvolvido como parte de um estudo prático de Minimal APIs no ecossistema .NET.*
