# Vendinha - Controle de Dívidas

Sistema para uma vendinha controlar as contas "penduradas" dos clientes: cadastro de clientes, dívidas, listagem ordenada de quem mais deve, busca por nome e pagamento de dívidas.

Foi organizado no modelo visto em aula (projetos `Escola`, `Escola.Api` e `Escola.Desktop`):

- **Vendinha**: biblioteca com os *Models*, o *Context* (Entity Framework Core + SQLite) e os *Services* (regras de negócio e validações);
- **Vendinha.Api**: API REST com *controllers* e injeção de dependência;
- **Vendinha.Desktop**: interface em Windows Forms.

A API e o Desktop usam as mesmas classes de `Vendinha` e **o mesmo banco de dados SQLite**.

## Tecnologias

- C# com .NET 10
- Entity Framework Core + SQLite
- ASP.NET Core (Web API com Controllers)
- Windows Forms

## Estrutura

```
VendinhaConsole/
├── script.sql                 schema do banco (SQLite)
├── Vendinha.sln
├── Vendinha/                  regras de negócio
│   ├── Models/                Cliente, Divida
│   ├── Contexts/              VendinhaDbContext (EF Core)
│   └── Services/              ClienteService, DividaService
├── Vendinha.Api/              API REST
│   ├── Controllers/           ClienteController, DividaController
│   └── Program.cs
└── Vendinha.Desktop/          Windows Forms
    ├── Componentes/           PrimaryButton
    ├── Screens/               ListarClientes, CadastrarCliente, ListarDividas
    └── Form1.cs               menu principal
```

## Como executar

Pré-requisito: .NET SDK 10 (`dotnet --version`). O Desktop (Windows Forms) só roda no Windows. Não é preciso instalar banco de dados.

### 1. Banco de dados

Nada a fazer: ao iniciar, a API e o Desktop executam o `script.sql` e criam o arquivo `vendinha.db` com as tabelas, se ele ainda não existir.

O arquivo fica sempre no mesmo lugar, na pasta do usuário, para que API e Desktop compartilhem os dados:

- Windows: `%LOCALAPPDATA%\Vendinha\vendinha.db`
- Linux/macOS: `~/.local/share/Vendinha/vendinha.db`

Para recomeçar com o banco vazio, apague o `vendinha.db`. O caminho é definido em um único lugar: `VendinhaDbContext.ConnectionString`.

### 2. API

```
cd Vendinha.Api
dotnet run
```

A API fica em `http://localhost:5281/api/cliente` (exemplos de chamadas no arquivo `Vendinha.Api/Vendinha.Api.http`).

### 3. Desktop (Windows Forms)

```
cd Vendinha.Desktop
dotnet run
```

No Visual Studio, abra `Vendinha.sln` e escolha o projeto de inicialização desejado (`Vendinha.Api` ou `Vendinha.Desktop`). Também é possível executar os dois ao mesmo tempo.

## Como usar o Desktop

- **Cadastrar Cliente**: nome completo, CPF, data de nascimento (marque a caixinha ao lado da data para informá-la) e e-mail opcional.
- **Listar Clientes**: mostra 10 clientes por página, do que mais deve para o que menos deve, com idade e total devido. Use o campo de busca para filtrar pelo nome e os botões *Anterior* / *Próxima* para trocar de página.
  - **Editar** atualiza o cliente selecionado.
  - **Excluir** remove o cliente selecionado e as dívidas dele.
  - **Dívidas** abre as dívidas do cliente selecionado: permite cadastrar uma nova dívida, consultar o histórico, ver o total devido e pagar a dívida selecionada.

## Banco de dados

Tabelas (ver `script.sql`):

- `clientes`: id, nomecompleto, cpf (único, só números), datanascimento, email (opcional)
- `dividas`: id, clienteid, valor, paga, datacriacao, datapagamento

O índice único parcial `ux_dividas_cliente_em_aberto` garante no banco a regra de uma dívida em aberto por cliente.

## Documentação da API

Erros de validação retornam **422** com uma lista `[{ "memberNames": [...], "errorMessage": "..." }]`. Recurso inexistente retorna **404**.

### Clientes

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/cliente?busca=&pagina=1` | lista de 10 em 10, do que mais deve para o que menos deve, filtro por nome (texto contido); cada cliente traz idade, dívidas e `totalDevido` |
| GET | `/api/cliente/{id}` | cliente com suas dívidas |
| POST | `/api/cliente` | cadastra cliente |
| PUT | `/api/cliente/{id}` | atualiza cliente |
| DELETE | `/api/cliente/{id}` | exclui cliente e suas dívidas |

Corpo do POST/PUT:

```json
{
  "nomeCompleto": "Maria da Silva",
  "cpf": "529.982.247-25",
  "dataNascimento": "1990-05-10",
  "email": "maria@email.com"
}
```

Resposta da listagem (lista de até 10 clientes):

```json
[
  {
    "id": 1,
    "nomeCompleto": "Maria da Silva",
    "cpf": "52998224725",
    "dataNascimento": "1990-05-10T00:00:00",
    "email": "maria@email.com",
    "idade": 36,
    "totalDevido": 49.90,
    "dividas": [
      { "id": 1, "clienteId": 1, "valor": 49.90, "paga": false,
        "dataCriacao": "2026-12-07T10:30:00", "dataPagamento": null }
    ]
  }
]
```

### Dívidas

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/cliente/{clienteId}/dividas` | lista as dívidas do cliente |
| POST | `/api/cliente/{clienteId}/dividas` | cadastra dívida: `{ "valor": 49.90 }` |
| PUT | `/api/cliente/{clienteId}/dividas/{id}/pagar` | marca a dívida como paga (grava a data de pagamento); responde 204 |

## Regras de negócio

- Nome completo, CPF e data de nascimento são obrigatórios.
- O CPF é validado pelos dígitos verificadores, aceita com ou sem pontuação e é salvo só com números.
- Não pode haver dois clientes com o mesmo CPF (regra no serviço e `UNIQUE` no banco).
- O e-mail é opcional, mas se for informado precisa ser válido.
- A idade não é salva: é calculada a partir da data de nascimento.
- O total devido de um cliente é a soma das suas dívidas em aberto.
- Um cliente só pode ter uma dívida em aberto (regra no serviço e índice único parcial no banco).
- O valor da dívida deve ser maior que zero e uma dívida já paga não pode ser paga de novo.
- Ao excluir um cliente, as dívidas dele são excluídas junto.
