# 🚀 Gs-Dotnet - O Futuro do Trabalho

## 📖 Descrição do Projeto

**Gs-Dotnet** é uma API RESTful desenvolvida em **ASP.NET Core 8** para desenvolvimento profissional inteligente, utilizando tecnologias modernas para preparar profissionais para o futuro do trabalho. A plataforma oferece análise preditiva de carreiras, recomendações de upskilling/reskilling, monitoramento de bem-estar no trabalho e previsões de carreiras do futuro utilizando **Machine Learning (ML.NET)**.

O projeto foi construído utilizando uma arquitetura em camadas bem definida, com foco em boas práticas de desenvolvimento como **Separação de Responsabilidades (SoC)**, **Injeção de Dependência (DI)** e o uso do padrão de **Serviços**, visando garantir um código limpo, testável e de fácil manutenção.

---

## 🎯 Tema do Projeto

**O Futuro do Trabalho** - Solução inovadora que utiliza Machine Learning para:

- ✅ **Análise Preditiva de Carreiras** - Previsões inteligentes sobre compatibilidade e potencial de crescimento
- ✅ **Recomendações de Upskilling/Reskilling** - Sugestões personalizadas de desenvolvimento profissional
- ✅ **Monitoramento de Bem-estar** - Acompanhamento de saúde mental e satisfação no trabalho
- ✅ **Previsão de Carreiras do Futuro** - Identificação de profissões emergentes e em alta demanda
- ✅ **Plataforma de Treinamentos** - Cursos e capacitação personalizados

---

## 🏗️ Arquitetura do Projeto

Foi implementada uma **Arquitetura em Camadas (Layered Architecture)**, que organiza o código em áreas de responsabilidade distintas, desacoplando a lógica de negócio das demais partes da aplicação.

### Diagrama de Arquitetura de Alto Nível

```
┌─────────────────────────────────────────────────────────────────┐
│                         CLIENT (Swagger/Postman)                │
└────────────────────────────┬────────────────────────────────────┘
                             │ HTTP/REST
                             │
┌────────────────────────────▼────────────────────────────────────┐
│                    API LAYER (Controllers)                      │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐       │
│  │   V1     │  │   V2     │  │  Auth    │  │  Health  │       │
│  │Controllers│ │Controllers│ │Controller│ │  Checks   │       │
│  └────┬─────┘  └────┬─────┘  └────┬─────┘  └────┬─────┘       │
└───────┼─────────────┼─────────────┼─────────────┼─────────────┘
        │             │             │             │
        │             │             │             │
┌───────▼─────────────▼─────────────▼─────────────▼─────────────┐
│                    SERVICE LAYER                                 │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │ AuthService  │  │CareerPrediction│  │MLPrediction  │         │
│  │              │  │    Service    │  │   Service    │         │
│  └──────┬───────┘  └──────┬────────┘  └──────┬───────┘         │
└─────────┼─────────────────┼──────────────────┼─────────────────┘
          │                 │                  │
          │                 │                  │
┌─────────▼─────────────────▼──────────────────▼─────────────────┐
│                    DATA LAYER                                    │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │           ApplicationDbContext (EF Core)                 │  │
│  │  ┌────────┐ ┌────────┐ ┌────────┐ ┌────────┐          │  │
│  │  │ Users  │ │ Skills │ │Career  │ │Training│          │  │
│  │  │        │ │        │ │ Paths  │ │        │          │  │
│  │  └────────┘ └────────┘ └────────┘ └────────┘          │  │
│  └──────────────────────────────────────────────────────────┘  │
└────────────────────────────┬───────────────────────────────────┘
                             │
┌────────────────────────────▼───────────────────────────────────┐
│                    DATABASE (SQLite/SQL Server)                 │
│  ┌────────┐ ┌────────┐ ┌────────┐ ┌────────┐ ┌────────┐   │
│  │ Users  │ │ Skills │ │Career  │ │Training│ │Wellbeing│   │
│  │        │ │        │ │ Paths  │ │        │ │         │   │
│  └────────┘ └────────┘ └────────┘ └────────┘ └────────┘   │
└───────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                    CROSS-CUTTING CONCERNS                       │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐       │
│  │   JWT Auth   │  │   Serilog    │  │ Health Checks │       │
│  │              │  │   Logging    │  │               │       │
│  └──────────────┘  └──────────────┘  └──────────────┘       │
└─────────────────────────────────────────────────────────────────┘
```

### Fluxo de Requisição

1. **Cliente** → Envia requisição HTTP para o endpoint da API
2. **Controller** → Recebe a requisição, valida e delega para o Service
3. **Service** → Executa a lógica de negócio e interage com o Data Layer
4. **Data Layer** → Acessa o banco de dados através do Entity Framework Core
5. **Database** → Retorna os dados
6. **Response** → Dados são transformados em DTOs e retornados ao cliente com HATEOAS

### Estrutura de Pastas

```
Gs-Dotnet.API/
├── Controllers/          # Recebe requisições HTTP e retorna respostas
│   ├── V1/              # Controllers versionados v1
│   │   ├── AuthController.cs
│   │   ├── SkillsController.cs
│   │   ├── CareerPathsController.cs
│   │   ├── TrainingsController.cs
│   │   ├── WellbeingController.cs
│   │   └── CareerPredictionsController.cs
│   └── V2/              # Controllers versionados v2
│       └── HealthController.cs
├── Services/            # Lógica de negócio da aplicação
│   ├── IAuthService.cs
│   ├── AuthService.cs
│   ├── ICareerPredictionService.cs
│   ├── CareerPredictionService.cs
│   ├── IMLPredictionService.cs
│   └── MLPredictionService.cs
├── Data/                # DbContext e Data Seeding
│   └── ApplicationDbContext.cs
├── Models/              # Entidades do banco de dados
│   ├── User.cs
│   ├── Skill.cs
│   ├── CareerPath.cs
│   ├── Training.cs
│   ├── Wellbeing.cs
│   └── CareerPrediction.cs
├── DTOs/                # Objetos de transferência de dados
│   ├── ApiResponse.cs
│   ├── PagedResponse.cs
│   ├── LinkDto.cs
│   └── ...
└── Program.cs           # Configuração e startup

```

### Benefícios

* **Manutenibilidade**: Cada componente possui responsabilidade única
* **Testabilidade**: Serviços podem ser testados de forma isolada
* **Desacoplamento**: Mudanças em uma camada não afetam outras
* **Escalabilidade**: Fácil adicionar novas funcionalidades

---

## 🚀 Tecnologias Utilizadas

* **.NET 8.0** - Framework principal
* **ASP.NET Core Web API** - API RESTful
* **Entity Framework Core 8.0** - ORM e Migrations
* **SQLite / SQL Server** - Banco de dados relacional (configurável)
* **ML.NET 5.0** - Machine Learning para análises preditivas
* **JWT Authentication** - Autenticação e autorização
* **Serilog** - Logging estruturado (console e arquivo)
* **Health Checks** - Monitoramento de saúde da API
* **API Versioning** - Versionamento de API (`/api/v1`)
* **Swagger/OpenAPI** - Documentação da API
* **xUnit** - Framework de testes
* **Moq & FluentAssertions** - Ferramentas de teste

---

## 📋 Requisitos Atendidos

### ✅ Boas Práticas REST (30 pts)
- ✅ **Paginação** - Implementada em todos os endpoints de listagem (`pageNumber`, `pageSize`)
- ✅ **HATEOAS** - Links de navegação em todas as respostas (`LinkDto`)
- ✅ **Status Codes** - Códigos HTTP adequados (200, 201, 204, 400, 401, 404)
- ✅ **Verbos HTTP** - Uso correto de GET, POST, PUT, DELETE

### ✅ Monitoramento e Observabilidade (15 pts)
- ✅ **Health Check** - Endpoints `/health` e `/health/ready`
- ✅ **Logging** - Serilog com logs estruturados em console e arquivo
- ✅ **Tracing** - Logging de requisições HTTP com Serilog Request Logging

### ✅ Versionamento da API (10 pts)
- ✅ **Estrutura de Versões** - `/api/v1` implementado
- ✅ **Controle de Rotas** - Microsoft.AspNetCore.Mvc.Versioning
- ✅ **Documentação** - Swagger com suporte a múltiplas versões

### ✅ Integração e Persistência (30 pts)
- ✅ **SQL Server / SQLite** - Banco de dados relacional (configurável via `appsettings.json`)
- ✅ **Entity Framework Core** - ORM completo com migrations
- ✅ **Data Seeding** - População automática de dados iniciais

### ✅ Testes Integrados (15 pts)
- ✅ **xUnit** - Framework de testes
- ✅ **Testes de Integração** - Testes de controllers com banco em memória
- ✅ **Moq e FluentAssertions** - Ferramentas de teste

### ✅ Itens Opcionais (Bônus)
- ✅ **ML.NET** - Serviço de predição de carreira com Machine Learning
- ✅ **Autenticação JWT** - Autenticação via JWT Bearer Token

---

## 📊 Entidades do Domínio

### Principais Entidades

* **User** - Profissionais/Usuários com informações de carreira (nome, email, posição atual, anos de experiência)
* **Skill** - Habilidades e competências (tecnológicas, soft skills, etc.) com categorias e níveis
* **CareerPath** - Caminhos de carreira e profissões do futuro com projeções salariais e crescimento
* **Training** - Treinamentos e cursos (upskilling/reskilling) com categorias e níveis
* **Wellbeing** - Bem-estar e saúde mental no trabalho (satisfação, saúde mental, estresse)
* **CareerPrediction** - Previsões de carreira geradas com ML.NET

### Relacionamentos

* User → CareerPredictions (1:N)
* User → Wellbeing (1:N)
* CareerPath → CareerPredictions (1:N)
* CareerPath → Trainings (1:N)

---

## 🔐 Autenticação e Segurança

### JWT Authentication

A API utiliza autenticação por **JWT (JSON Web Tokens)** para proteger os endpoints.

### Como usar o JWT Token

#### No Swagger UI:

1. Clique no botão **"Authorize"** (🔒) no topo da página
2. Faça login primeiro usando `POST /api/v1/auth/login`
3. Copie o `token` da resposta
4. No campo `Bearer`, insira: `Bearer <seu-token>`
5. Clique em **"Authorize"** e depois em **"Close"**

#### Em requisições HTTP:

Adicione o header:

```
Authorization: Bearer <seu-token>
```

#### Exemplo com cURL:

```bash
curl -X GET "http://localhost:5193/api/v1/skills" \
  -H "Authorization: Bearer <seu-token>"
```

### Roles (Papéis)

* **User** - Usuário comum
* **Admin** - Administrador
* **HR** - Recursos Humanos
* **Mentor** - Mentor

---

## 📡 Endpoints da API

### 🔑 Autenticação

* `POST /api/v1/auth/login` - Login e obtenção de token JWT
* `POST /api/v1/auth/register` - Registro de novo usuário
* `GET /api/v1/auth/users/{id}` - Obter informações do usuário

### 💼 Habilidades (Skills)

* `GET /api/v1/skills` - Listar habilidades (paginado)
* `GET /api/v1/skills/{id}` - Obter habilidade específica
* `POST /api/v1/skills` - Criar nova habilidade
* `PUT /api/v1/skills/{id}` - Atualizar habilidade
* `DELETE /api/v1/skills/{id}` - Deletar habilidade

### 🎯 Caminhos de Carreira (Career Paths)

* `GET /api/v1/career-paths` - Listar caminhos de carreira (paginado)
* `GET /api/v1/career-paths/{id}` - Obter caminho específico
* `POST /api/v1/career-paths` - Criar novo caminho de carreira
* `PUT /api/v1/career-paths/{id}` - Atualizar caminho
* `DELETE /api/v1/career-paths/{id}` - Deletar caminho

### 📚 Treinamentos (Trainings)

* `GET /api/v1/trainings` - Listar treinamentos (paginado)
* `GET /api/v1/trainings/{id}` - Obter treinamento específico
* `POST /api/v1/trainings` - Criar novo treinamento

### 💚 Bem-estar (Wellbeing)

* `POST /api/v1/wellbeing` - Registrar bem-estar
* `GET /api/v1/wellbeing/{id}` - Obter registro de bem-estar
* `GET /api/v1/wellbeing/user/{userId}` - Histórico de bem-estar do usuário (paginado)
* `GET /api/v1/wellbeing/user/{userId}/average-mental-health` - Média de saúde mental do usuário

### 🤖 Previsões de Carreira (ML.NET)

* `POST /api/v1/career-predictions/generate` - Gerar previsão de carreira com ML.NET
* `GET /api/v1/career-predictions/{id}` - Obter previsão específica
* `GET /api/v1/career-predictions/user/{userId}` - Previsões por usuário (paginado)

### ❤️ Health Checks

* `GET /health` - Verifica saúde da aplicação (retorna JSON detalhado)
* `GET /health/ready` - Verifica readiness (conectividade com banco de dados)

### 🔄 API Version 2.0

* `GET /api/v2/health` - Health check detalhado da aplicação (versão 2.0)
* `GET /api/v2/health/stats` - Estatísticas da aplicação (memória, threads, etc.)

---

## 📌 Exemplos de Uso dos Endpoints

### 1. Login e Obter Token

**POST** `/api/v1/auth/login`

```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": 1,
      "username": "admin",
      "email": "admin@workfuture.com",
      "role": "Admin"
    }
  },
  "links": [...]
}
```

### 2. Criar uma Nova Habilidade

**POST** `/api/v1/skills`

```json
{
  "name": "ML.NET",
  "description": "Machine Learning com .NET",
  "category": 1,
  "level": 2,
  "inDemand": true,
  "futureProof": true
}
```

### 3. Criar um Caminho de Carreira

**POST** `/api/v1/career-paths`

```json
{
  "title": "Especialista em IA",
  "description": "Carreira em Inteligência Artificial e Machine Learning",
  "type": 0,
  "estimatedYears": 5,
  "averageSalary": 15000.0,
  "jobGrowth": 40,
  "futureCareer": true
}
```

### 4. Registrar Bem-estar

**POST** `/api/v1/wellbeing`

```json
{
  "userId": 1,
  "satisfactionScore": 8,
  "mentalHealthScore": 7,
  "stressLevel": 3,
  "notes": "Dia produtivo, mas com algumas preocupações"
}
```

### 5. Gerar Previsão de Carreira com ML.NET

**POST** `/api/v1/career-predictions/generate`

```json
{
  "userId": 1,
  "careerPathId": 1,
  "type": 1
}
```

**Response:**

```json
{
  "success": true,
  "message": "Career prediction generated successfully",
  "data": {
    "id": 1,
    "userId": 1,
    "careerPathId": 1,
    "compatibilityScore": 85.5,
    "recommendations": "Desenvolva habilidades em Python e Machine Learning...",
    "predictedSuccess": 0.92,
    "generatedAt": "2025-01-23T22:00:00Z"
  },
  "links": [...]
}
```

### 6. Consultar Habilidades (com Paginação)

**GET** `/api/v1/skills?pageNumber=1&pageSize=10`

---

## 🗄️ Banco de Dados

### SQLite (Padrão) / SQL Server

O projeto suporta tanto **SQLite** (para desenvolvimento) quanto **SQL Server** (para produção). A escolha é feita através da configuração `UseSqlite` no `appsettings.json`.

### Data Seeding

O projeto inclui um **Data Seeder** que popula automaticamente o banco de dados com dados iniciais na primeira execução:

* **Users**: 1 usuário admin padrão
* **Skills**: Habilidades de exemplo (tecnológicas e soft skills)
* **CareerPaths**: Caminhos de carreira do futuro
* **Trainings**: Treinamentos relacionados

O Data Seeder é executado automaticamente ao iniciar a aplicação e só popula tabelas que estão vazias.

---

## 🔧 Configurações

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=workfuture.db",
    "SqliteConnection": "Data Source=workfuture.db",
    "SqlServerConnection": "Server=(localdb)\\mssqllocaldb;Database=WorkFuturePlatform;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "UseSqlite": true,
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLongForJWTTokenGeneration!",
    "Issuer": "WorkFuturePlatform",
    "Audience": "WorkFuturePlatform"
  },
  "Serilog": {
    "Using": [ "Serilog.Sinks.Console", "Serilog.Sinks.File" ],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      {
        "Name": "File",
        "Args": {
          "path": "logs/workfuture-.txt",
          "rollingInterval": "Day"
        }
      }
    ]
  }
}
```

---

## 🚀 Como Executar

### Pré-requisitos

* .NET 8.0 SDK
* Visual Studio 2022 ou VS Code (opcional)

### Executar em Desenvolvimento

```bash
# Navegar para o diretório do projeto
cd C:\Users\Felipe\Downloads\Gs-Dotnet

# Executar a aplicação
dotnet run --project Gs-Dotnet.API
```

A API estará disponível em:
* **HTTP**: `http://localhost:5193`
* **HTTPS**: `https://localhost:7150`
* **Swagger**: `http://localhost:5193/swagger` ou `https://localhost:7150/swagger`

### Executar Testes

```bash
cd Gs-Dotnet.Tests
dotnet test
```

---

## 🔑 Usuários Padrão

O sistema cria automaticamente o seguinte usuário na primeira execução:

| Username | Password | Role | Email |
|----------|----------|------|-------|
| admin | admin123 | Admin | admin@workfuture.com |

**⚠️ IMPORTANTE**: Altere as credenciais padrão em produção!

---

## 🧪 Testando a API

### 1. Login

```bash
curl -X POST "http://localhost:5193/api/v1/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'
```

### 2. Criar Habilidade (com Token)

```bash
curl -X POST "http://localhost:5193/api/v1/skills" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <seu-token>" \
  -d '{
    "name": "ML.NET",
    "description": "Machine Learning com .NET",
    "category": 1,
    "level": 2,
    "inDemand": true,
    "futureProof": true
  }'
```

### 3. Gerar Previsão de Carreira

```bash
curl -X POST "http://localhost:5193/api/v1/career-predictions/generate" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <seu-token>" \
  -d '{
    "userId": 1,
    "careerPathId": 1,
    "type": 1
  }'
```

---

## 🤖 Machine Learning (ML.NET)

A API inclui endpoints para predição de carreira usando **ML.NET**:

### Endpoint Principal

**POST** `/api/v1/career-predictions/generate`

**Request:**

```json
{
  "userId": 1,
  "careerPathId": 1,
  "type": 1
}
```

**Response:**

```json
{
  "compatibilityScore": 85.5,
  "recommendations": "Desenvolva habilidades em Python e Machine Learning...",
  "predictedSuccess": 0.92,
  "skillsToDevelop": ["Python", "TensorFlow", "Data Science"],
  "estimatedTimeToTransition": "12-18 meses"
}
```

O sistema analisa o perfil do usuário (experiência, habilidades atuais) e o caminho de carreira desejado para gerar previsões inteligentes sobre compatibilidade, recomendações de desenvolvimento e potencial de sucesso.

---

## 📝 Regras de Negócio

### Usuários

* Email e Username devem ser **únicos** no sistema
* Senhas são criptografadas com SHA256

### Habilidades

* Nome deve ser **único** no sistema
* Categorias: Tecnológica (0), Soft Skill (1), Certificação (2)
* Níveis: Iniciante (0), Intermediário (1), Avançado (2), Especialista (3)

### Caminhos de Carreira

* Título deve ser **único** no sistema
* Tipos: Tecnologia (0), Negócios (1), Saúde (2), Educação (3)

### Previsões de Carreira

* Um usuário pode ter múltiplas previsões
* Previsões são geradas usando ML.NET baseado no perfil do usuário
* Score de compatibilidade varia de 0 a 100

---

## 🐛 Troubleshooting

### Problema: API retorna vazio

**Solução**: Verifique se o Data Seeder foi executado. Os logs no console mostrarão:

```
Database initialized successfully
Database seeded successfully
```

### Problema: Erro de conexão com banco de dados

**Solução**: 
* Para SQLite: Verifique se o arquivo `workfuture.db` pode ser criado no diretório da API
* Para SQL Server: Verifique a connection string no `appsettings.json` e se o SQL Server está acessível

### Problema: Erro ao aplicar migrations

**Solução**: O projeto usa `EnsureCreatedAsync()` que cria o banco automaticamente. Se necessário, você pode usar migrations:

```bash
dotnet ef migrations add InitialCreate --project Gs-Dotnet.API
dotnet ef database update --project Gs-Dotnet.API
```

### Problema: Porta já em uso

**Solução**: Encontre e encerre o processo usando a porta:

```powershell
netstat -ano | findstr :5193
taskkill /F /PID <PID>
```

---

## 📚 Documentação Adicional

* **Swagger UI**: `http://localhost:5193/swagger`
* **Health Check**: `http://localhost:5193/health`
* **Health Check (Ready)**: `http://localhost:5193/health/ready`

---

## 📄 Licença

Este projeto foi desenvolvido para fins acadêmicos.

---

## 🔄 Changelog

### Versão 1.0

* ✅ Implementação completa da API RESTful
* ✅ Autenticação JWT
* ✅ CRUD completo para todas as entidades
* ✅ Paginação e HATEOAS em todos os endpoints
* ✅ Health Checks e Logging estruturado
* ✅ API Versioning (`/api/v1`)
* ✅ ML.NET para previsões de carreira
* ✅ Data Seeding automático
* ✅ Suporte a SQLite e SQL Server
* ✅ Testes unitários e de integração

---

**🔑 Lembre-se**: Use as credenciais padrão `admin` / `admin123` para testar a API no Swagger!
