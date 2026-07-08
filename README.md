# Smart Search API

API pública em **ASP.NET Core** para busca inteligente na rede credenciada (MedHub), sem autenticação JWT. Parte da **POC de Rede de Busca**.

## Visão geral

A **Smart Search API** expõe endpoints REST que fazem proxy para a API MedHub, com destaque para a **busca inteligente por palavra-chave clínica** na rede credenciada. O serviço interpreta a intenção de busca do usuário, resolve especialidades médicas e retorna resultados estruturados.

## Tecnologias

| Categoria | Tecnologia |
|-----------|------------|
| **Runtime** | .NET 10.0 |
| **Framework** | ASP.NET Core Web API |
| **Validação** | FluentValidation 11.x |
| **Documentação** | Swashbuckle (Swagger/OpenAPI) 10.x |
| **Serialização** | System.Text.Json |
| **Cache** | IMemoryCache (Microsoft.Extensions.Caching) |
| **HTTP Client** | IHttpClientFactory |
| **Padrões** | ProblemDetails (RFC 7807), Middleware de exceções global |
| **Containerização** | Docker (multi-stage build, .NET 10 SDK/ASP.NET) |
| **Orquestração** | Kubernetes (Deployment + LoadBalancer Service) |
| **Túnel local** | ngrok (scripts PowerShell para exposição pública) |
| **Integração externa** | API MedHub (`api.medhub.facilinformatica.com.br`) |

## Arquitetura

```
SmartSearchApi/
├── Controllers/          # Endpoints REST (MedHub)
├── Configuration/        # Injeção de dependências
├── Middleware/           # Tratamento global de exceções
├── k8s/                  # Manifests Kubernetes
└── scripts/              # Automação (ngrok)

api-vivestone-bff/        # Bibliotecas compartilhadas (referência de projeto)
├── vivestone.bff.Core/
├── vivestone.bff.Application/
└── vivestone.bff.Integrations/
```

## Endpoints principais

| Método | Rota | Descrição |
|--------|------|-----------|
| `GET` | `/api/v1/medhub/health-plans` | Catálogo de planos de saúde |
| `GET` | `/api/v1/medhub/specialty-registrations` | Especialidades cadastradas |
| `POST` | `/api/v1/medhub/smart-search` | Busca inteligente por palavra-chave clínica |
| `GET` | `/api/v1/medhub/addresses` | Busca de endereços na rede |
| `GET` | `/api/v1/medhub/google-places/autocomplete` | Autocomplete Google Places |
| `GET` | `/api/v1/medhub/table-items` | Itens de tabela MedHub |

Documentação interativa disponível em `/swagger` no ambiente de **Development**.

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- (Opcional) [Docker](https://www.docker.com/) para containerização
- (Opcional) [kubectl](https://kubernetes.io/docs/tasks/tools/) para deploy em Kubernetes
- (Opcional) [ngrok](https://ngrok.com/) para túnel público local

## Configuração

Edite `appsettings.json` ou `appsettings.Development.json`:

```json
{
  "HttpClient": {
    "TimeoutSeconds": 60
  },
  "Integrations": {
    "MedHub": {
      "BaseUrl": "https://api.medhub.facilinformatica.com.br"
    }
  }
}
```

## Executar localmente

```bash
cd SmartSearchApi
dotnet restore
dotnet run
```

A API sobe em `http://localhost:5187` (perfil HTTP) ou `https://localhost:7185` (perfil HTTPS).

## Docker

Build a partir da raiz do repositório (contexto pai):

```bash
docker build -f SmartSearchApi/Dockerfile -t smart-search-api:local .
docker run -p 8080:8080 smart-search-api:local
```

## Kubernetes

```bash
kubectl apply -f SmartSearchApi/k8s/
```

## ngrok (exposição pública para testes)

```powershell
# Configure o token uma vez
ngrok config add-authtoken <SEU_TOKEN>

# Com a API rodando na porta 8080
.\SmartSearchApi\scripts\start-ngrok.ps1
```

## Exemplo — Smart Search

```bash
curl -X POST http://localhost:5187/api/v1/medhub/smart-search \
  -H "Content-Type: application/json" \
  -d '{
    "keyword": "cardiologista",
    "healthPlanId": "<health-plan-id>",
    "latitude": -22.9068,
    "longitude": -43.1729
  }'
```

## Licença

Projeto interno — POC de Rede de Busca.
