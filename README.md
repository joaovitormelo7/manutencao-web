# Manutenção Web

Sistema de cadastro de equipamentos e ordens de serviço de manutenção, desenvolvido para a disciplina de C# e .NET Core.

**Aluno:** João Vitor de Sá Melo
**Tema:** Gestão de manutenção de equipamentos.

## Tecnologias

- C# / .NET 8
- ASP.NET Core MVC (Razor)
- Entity Framework Core
- PostgreSQL
- API REST

## Regras de negócio

- Equipamentos com ordens de serviço vinculadas não podem ser excluídos.
- Ordens de serviço não podem ter valor negativo.
- Toda ordem de serviço deve estar vinculada a um equipamento existente.

## Como executar

Instale o .NET 8 SDK e o PostgreSQL e mantenha o serviço do banco em execução.

A conexão padrão está em `ManutencaoWeb.Web/appsettings.json`:

```text
Host=localhost;Port=5432;Database=manutencao_web;Username=postgres;Password=postgres
```

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=manutencao_web;Username=postgres;Password=SUA_SENHA_LOCAL"
```

Na pasta que contém `ManutencaoWeb.sln`, execute:

```bash
dotnet restore
dotnet tool restore
dotnet ef database update --project ManutencaoWeb.Infrastructure --startup-project ManutencaoWeb.Web
dotnet run --project ManutencaoWeb.Web
```

Acesse http://localhost:5050. Cadastre um equipamento antes de cadastrar ordens de serviço.

## API REST

Rota base: `/api/ordensservico`. A API permite listar, buscar, cadastrar, editar e excluir ordens de serviço.

**POST** `/api/ordensservico`

```json
{
  "equipamentoId": 1,
  "descricao": "Troca de rolamento",
  "dataAbertura": "2026-12-09",
  "valor": 350.00
}
```

**PUT** `/api/ordensservico/1`

```json
{
  "equipamentoId": 1,
  "descricao": "Troca de rolamento e lubrificação",
  "dataAbertura": "2026-12-09",
  "valor": 425.50
}
```

Teste pelo Postman ou pelo arquivo `api.http`. Utilize IDs existentes e envie os dados como `application/json`.
