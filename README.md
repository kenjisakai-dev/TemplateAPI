# TemplateAPI

Template de Web API em **.NET 10** (ASP.NET Core) com **Entity Framework Core** e **SQL Server**, organizado em camadas (API, contexto de dados e domínio). Serve como ponto de partida para novos projetos, com um exemplo de CRUD de produtos.

## Tecnologias

- .NET 10 (`net10.0`), C# com `Nullable` e `ImplicitUsings` habilitados
- ASP.NET Core Web API com controllers
- Entity Framework Core 10 + SQL Server
- OpenAPI nativo do ASP.NET Core + Scalar como interface de documentação
- Docker (imagem Linux)

## Estrutura da solução

```
TemplateAPI/
├── TemplateAPI.slnx              # Solução
├── MIGRATIONS.md                 # Comandos de migrations do EF Core
├── TemplateAPI/                  # Projeto Web (Program.cs, controllers, serviços, Dockerfile)
│   ├── Controllers/              # ProdutoController
│   ├── Extensions/               # Configuração de respostas de erro
│   ├── Middleware/               # Tratamento global de exceções
│   ├── Responses/                # Modelos de resposta e criação de erros HTTP
│   ├── Services/                 # ProdutoService (implementação de IProdutoService)
│   ├── Program.cs                # Configuração da aplicação e do pipeline HTTP
│   ├── appsettings*.json         # Configurações e connection string
│   └── Dockerfile
├── TemplateContext/              # Acesso a dados
│   ├── Context/                  # TemplateDbContext
│   └── Migrations/               # Migrations do EF Core
└── TemplateDomain/               # Domínio (sem dependências de infraestrutura)
    ├── Entities/                 # Produto, Venda
    ├── Enums/                    # VendaStatus
    ├── Interface/                # IProdutoService
    ├── Mapper/                   # Extensões de mapeamento (Request/Entity/Response)
    ├── Request/                  # ProdutoRequest
    └── Response/                 # ProdutoResponse
```

Dependências entre projetos: `TemplateAPI` → `TemplateContext` → `TemplateDomain`, e `TemplateAPI` → `TemplateDomain`.

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (LocalDB, Express ou outra instância acessível)
- Docker (opcional, para executar em contêiner)

## Configuração

A connection string é lida da chave `DefaultConnection`. Por padrão, `TemplateAPI/appsettings.Development.json` aponta para o LocalDB:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Template;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30"
}
```

Para alterar sem editar o arquivo, use [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) ou variáveis de ambiente (`ConnectionStrings__DefaultConnection`). A aplicação não inicia se a connection string não estiver configurada.

## Banco de dados (migrations)

Criar migration após modificar o modelo de domínio (`TemplateDomain`) ou o contexto (`TemplateContext/Context/TemplateDbContext.cs`).


```powershell
dotnet ef migrations add <nome_da_migration> --project .\TemplateContext\TemplateContext.csproj --startup-project .\TemplateAPI\TemplateAPI.csproj --output-dir Migrations
```

A migration inicial (`Inicial`) cria as tabelas `PRODUTO` e `VENDA`. Para aplicá-la ao banco configurado, execute na raiz do repositório:

```powershell
dotnet ef database update --project .\TemplateContext\TemplateContext.csproj --startup-project .\TemplateAPI\TemplateAPI.csproj
```

## Executando a aplicação

```powershell
dotnet run --project .\TemplateAPI\TemplateAPI.csproj
```

Com o ambiente `Development` (padrão em `launchSettings.json`):

- Documentação interativa (Scalar): `http://localhost:5266/scalar`
- Documento OpenAPI: `http://localhost:5266/openapi/v1.json`

O HTTPS também está disponível em `https://localhost:7171`.

## Endpoints

Base: `/Produto`

| Método | Rota       | Nome da operação | Descrição                                | Resposta              |
|--------|------------|------------------|------------------------------------------|-----------------------|
| POST   | `/Produto` | `CriarProduto`   | Cria um produto                          | `201 Created`         |
| GET    | `/Produto` | `ObterProdutos`  | Lista todos os produtos (sem rastreamento) | `200 OK` com a lista |

Corpo do `POST`:

```json
{
  "nome": "Caneta",
  "valor": 2.50,
  "quantidade": 100
}
```

Um arquivo de exemplo de requisições está em [TemplateAPI.http](./TemplateAPI/TemplateAPI.http).

## Respostas de sucesso

Os endpoints de produtos retornam os dados no campo `data`, com `erro` igual a
`null` e `status` igual ao status HTTP. Por exemplo, ao criar um produto:

```json
{
  "erro": null,
  "data": {
    "id": 1,
    "nome": "Caneta",
    "valor": 2.50,
    "quantidade": 100
  },
  "status": 201
}
```

O `POST` mantém o cabeçalho `Location` com o endereço do produto criado.
Este formato altera o contrato anterior: os clientes devem acessar o resultado
pelo campo `data`.

## Respostas de erro

Os erros de validação são retornados com status HTTP 400 e mensagens agrupadas
por campo. Erros sem campo específico usam a chave `global`. O campo `data` é
reservado para dados da resposta e é `null` nos erros; `status` repete o status HTTP.
`typeError` identifica o tipo de erro e `traceId` identifica o rastreamento da
requisição.

```json
{
  "erro": {
    "Nome": ["O nome do produto é obrigatório."]
  },
  "data": null,
  "status": 400,
  "typeError": "VALIDACAO_FALHOU",
  "traceId": "4bf92f3577b34da6a3ce929d0e0e4736"
}
```

O handler global trata `ValidationException` como 400 e registra exceções
inesperadas com o `traceId`, retornando 500 sem expor detalhes internos. Erros de
leitura do request e respostas sem corpo, como 404, também usam esse formato.
Os tipos definidos são `VALIDACAO_FALHOU` (400), `NAO_ENCONTRADO` (404),
`METODO_NAO_PERMITIDO` (405), `TIPO_CONTEUDO_NAO_SUPORTADO` (415) e
`ERRO_INTERNO` (500). Outros status usam `ERRO_HTTP_<status>`.

## Docker

O `Dockerfile` está em `TemplateAPI/` e precisa ser executado a partir da **raiz** do repositório, pois copia os três projetos:

```powershell
docker build -f TemplateAPI\Dockerfile -t templateapi .
docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="<sua connection string>" templateapi
```

A imagem expõe as portas `8080` (HTTP) e `8081` (HTTPS). O LocalDB do `appsettings.Development.json` não existe no Linux e o contêiner não roda em `Development`, por isso informe a connection string por variável de ambiente.

## Bibliotecas e versões

### Pacotes NuGet diretos

| Pacote | Versão | Projeto | Uso |
|--------|--------|---------|-----|
| Microsoft.AspNetCore.OpenApi | 10.0.15 | TemplateAPI | Geração do documento OpenAPI |
| Scalar.AspNetCore | 3.4.3 | TemplateAPI | Interface de documentação da API |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.15 | TemplateAPI, TemplateContext | Provider do EF Core para SQL Server |
| Microsoft.EntityFrameworkCore.Design | 10.0.15 | TemplateAPI, TemplateContext | Ferramentas de design-time (migrations); `PrivateAssets=all` |
| Microsoft.VisualStudio.Azure.Containers.Tools.Targets | 1.24.2-preview.1 | TemplateAPI | Integração de depuração em contêiner do Visual Studio |

O projeto `TemplateDomain` não possui pacotes NuGet. Os projetos usam o framework compartilhado `Microsoft.AspNetCore.App` (via SDK `Microsoft.NET.Sdk.Web`), que não precisa de referência explícita.

