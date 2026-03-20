# API Panificadora

Uma API REST desenvolvida em .NET 8 para avaliação na disciplina Plataforma de Desenvolvimento de Sistemas, a ideia é um smart stock para gerenciamento de uma panificadora, incluindo funcionalidades de clientes, produtos e pedidos.

## 📋 Pré-requisitos

- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB (incluído no Visual Studio)
- NuGet Package Manager

## 🚀 Como Executar o Projeto

### Passo 1: Clonar e Abrir no Visual Studio 2022

Após clonar o repositório, abra o projeto no Visual Studio 2022 em modo solução:
- Se estiver em modo "Exibição de Pastas", clique 2x no arquivo `api-panificadora.sln` para abrir em modo solução.

### Passo 2: Abrir o Gerenciador de Pacotes NuGet

Acesse: `Tools` > `Gerenciador de Pacotes NuGet` > `Gerenciar Pacotes NuGet para a Solução`

> **Nota:** Se estiver em modo "Exibição de Pastas", use apenas a CLI (command line).

### Passo 3: Instalar as Dependências

Instale os seguintes pacotes via NuGet:
- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.EntityFrameworkCore.Design`

### Passo 4: Aplicar Migrações ao Banco de Dados

Abra o **Package Manager Console** (`Tools` > `NuGet Package Manager` > `Package Manager Console`) e execute:


---

## 🔌 Configuração da Connection String

A conexão com o banco de dados está definida em `appsettings.json`:

---

## 📝 Tecnologias Utilizadas

- **.NET 8**: Framework principal
- **Entity Framework Core 8**: ORM para acesso a dados
- **SQL Server / LocalDB**: Banco de dados relacional
- **ASP.NET Core**: Framework web para APIs REST

---


# 🚀 Fluxo da Arquitetura — api-panificadora

```
Requisição HTTP (JSON)
        ↓
[Controller]
- Recebe os dados via DTO
- Chama a Service pela Interface
- Retorna a resposta (também via DTO)
        ↓
[Service]
- Converte DTO → Model
- Aplica as regras de negócio
- Usa o PaniContext para salvar/buscar
- Converte Model → DTO para retornar
        ↓
[PaniContext (EF Core)]
- Persiste a entidade no banco
        ↓
[Banco de Dados]
```

O **Controller** chama a **Service** por meio das **Interfaces** e usa as **DTOs** para criar os objetos, evitando usar as Models diretamente.

Na **Service** acontece a conversão da DTO para Model e o armazenamento no banco utilizando o **PaniContext**.
