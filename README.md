[README.md](https://github.com/user-attachments/files/29295499/README.md)
# 📦 Tracking — Sistema de Rastreabilidade de Produtos

Aplicação web desenvolvida em **ASP.NET Core 8 MVC** para gerenciamento e rastreabilidade de produtos, permitindo registrar, consultar, editar e remover produtos com informações de fornecedor e órgão fiscalizador.

---

## 🚀 Tecnologias Utilizadas

- [.NET 8](https://dotnet.microsoft.com/)
- ASP.NET Core MVC
- Entity Framework Core 8 (SQL Server)
- Razor Views com Runtime Compilation
- Padrão Repository com injeção de dependência

---

## 📋 Funcionalidades

- ✅ Listagem de todos os produtos cadastrados
- ✅ Cadastro de novos produtos
- ✅ Edição de produtos existentes
- ✅ Exclusão de produtos (com tela de confirmação)
- ✅ Busca de produto por ID

---

## 🗄️ Modelo de Dados

A entidade principal é `ProdutoRastreabilidade`, mapeada para a tabela `ProdutoRastreabilidade` no banco de dados:

| Campo               | Tipo       | Descrição                        |
|---------------------|------------|----------------------------------|
| `Id`                | `int`      | Identificador único              |
| `DataRegistro`      | `DateTime` | Data de registro do produto      |
| `NomeProduto`       | `string`   | Nome do produto                  |
| `NomeFornecedor`    | `string`   | Nome do fornecedor               |
| `OrgaoFiscalizador` | `string`   | Órgão responsável pela fiscalização |

---

## ⚙️ Configuração e Execução

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (local ou remoto)

### 1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/Tracking.git
cd Tracking
```

### 2. Configure a string de conexão

No arquivo `appsettings.json`, adicione a sua connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SEU_SERVIDOR;Database=TrackingDb;Trusted_Connection=True;"
  }
}
```

### 3. Execute as migrações do banco de dados

```bash
dotnet ef database update
```

### 4. Execute a aplicação

```bash
dotnet run
```

A aplicação estará disponível em: `http://localhost:5216`

---

## 🏗️ Estrutura do Projeto

```
Tracking/
├── Controllers/
│   ├── HomeController.cs         # Página inicial e erros
│   └── ProdutoController.cs      # CRUD de produtos
├── Models/
│   ├── ProdutoRastreabilidade.cs # Entidade principal
│   └── ProdutoUpdate.cs          # ViewModel para edição
├── Repositories/
│   ├── IProduto.cs               # Interface do repositório
│   └── Produtos.cs               # Implementação do repositório
├── Data/
│   └── AppDbContext.cs           # Contexto do Entity Framework
├── Views/                        # Razor Views (MVC)
├── appsettings.json
└── Program.cs
```

---

## 🔌 Endpoints (Rotas MVC)

| Método | Rota                        | Descrição                      |
|--------|-----------------------------|--------------------------------|
| GET    | `/Produto`                  | Lista todos os produtos        |
| GET    | `/Produto/Criar`            | Formulário de cadastro         |
| POST   | `/Produto/Criar`            | Salva novo produto             |
| GET    | `/Produto/Editar/{id}`      | Formulário de edição           |
| POST   | `/Produto/Alterar`          | Salva alterações do produto    |
| GET    | `/Produto/ApagarConfirmacao/{id}` | Tela de confirmação de exclusão |
| POST   | `/Produto/ApagarProduto/{id}` | Remove o produto             |

---

## 🧱 Arquitetura

O projeto segue o padrão **MVC + Repository**:

- **Controllers** — recebem as requisições e delegam para o repositório
- **Repository (`IProduto` / `Produtos`)** — abstrai o acesso ao banco via EF Core
- **Models** — entidades e ViewModels
- **Views** — interface Razor renderizada no servidor

A injeção de dependência é configurada em `Program.cs`:

```csharp
builder.Services.AddScoped<IProduto, Produtos>();
```
