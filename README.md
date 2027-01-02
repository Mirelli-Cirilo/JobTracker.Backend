# JobTracker — Backend

API REST desenvolvida com **ASP.NET Core e C#** para gerenciamento de candidaturas de emprego. O projeto permite que usuários organizem seus processos seletivos e utilizem inteligência artificial para analisar a compatibilidade entre suas experiências profissionais e os requisitos das vagas.

## Tecnologias utilizadas

- **C# / .NET 10** — desenvolvimento da API.
- **ASP.NET Core Web API** — construção dos endpoints REST.
- **Entity Framework Core** — mapeamento objeto-relacional e acesso a dados.
- **PostgreSQL** — banco de dados relacional.
- **Neon** — hospedagem do banco de dados.
- **JWT (JSON Web Token)** — autenticação e autorização.
- **BCrypt** — hash de senhas.
- **Google Gemini API** — análise de compatibilidade com vagas.
- **Render** — hospedagem da API.

## Funcionalidades

### Autenticação e usuários
- Cadastro e autenticação de usuários.
- Armazenamento seguro de senhas utilizando BCrypt.
- Geração e validação de tokens JWT.
- Proteção de endpoints por autenticação.
- Isolamento dos dados de cada usuário.

### Gerenciamento de candidaturas
- Cadastro, consulta, edição e exclusão de candidaturas.
- Registro de empresa, cargo, descrição da vaga e data de candidatura.
- Acompanhamento das etapas dos processos seletivos.
- Registro de contatos e feedbacks recebidos.

### Perfil profissional
- Cadastro de um perfil profissional por usuário.
- Edição de informações sobre objetivo profissional, habilidades, experiências e formação.
- Reutilização do perfil nas análises de compatibilidade de diferentes vagas.

### Análise de compatibilidade com IA
- Integração com a API do Google Gemini.
- Comparação entre o perfil profissional e os requisitos de uma vaga.
- Geração de pontuação de compatibilidade.
- Identificação de habilidades correspondentes e ausentes.
- Identificação de requisitos não atendidos.
- Recomendações para melhorar a aderência à oportunidade.

## Arquitetura do projeto

O backend está organizado em camadas, buscando separar responsabilidades e facilitar a manutenção e evolução da aplicação.

```text
JobTracker.Backend/
├── Controllers/
├── DTOs/
│   └── Profile/
├── Data/
├── Interfaces/
├── Middlewares/
├── Migrations/
├── Models/
├── Repositories/
├── Services/
├── Program.cs
└── appsettings.json
```

## Endpoints principais

| Recurso | Método | Endpoint |
|---|---|---|
| Cadastro | POST | `/api/Auth/register` |
| Login | POST | `/api/Auth/login` |
| Candidaturas | GET | `/api/JobApplications` |
| Candidaturas | POST | `/api/JobApplications` |
| Candidatura específica | GET | `/api/JobApplications/{id}` |
| Perfil profissional | GET | `/api/ProfessionalProfile` |
| Criar/atualizar perfil | PUT | `/api/ProfessionalProfile` |
| Análise com IA | POST | `/api/AiAnalysis/{jobApplicationId}` |

Os endpoints protegidos exigem um token JWT no cabeçalho `Authorization`, utilizando o formato `Bearer {token}`.

## Configuração e execução local

### Pré-requisitos

- .NET 10 SDK
- PostgreSQL
- Chave de API do Google Gemini

### 1. Clonar o repositório

```bash
git clone https://github.com/Mirelli-Cirilo/JobTracker.Backend.git
cd JobTracker.Backend
```

### 2. Configurar as variáveis de ambiente

Configure as seguintes chaves utilizando User Secrets:

```bash
dotnet user-secrets init

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "SUA_CONNECTION_STRING"

dotnet user-secrets set "Jwt:Key" "SUA_CHAVE_JWT"

dotnet user-secrets set "Jwt:Issuer" "SEU_ISSUER"

dotnet user-secrets set "Jwt:Audience" "SUA_AUDIENCE"

dotnet user-secrets set "Gemini:ApiKey" "SUA_CHAVE_GEMINI"

dotnet user-secrets set "FrontendUrl" "URL_DO_FRONTEND"
```

Não compartilhe ou versione chaves de API, credenciais ou strings de conexão.

### 3. Aplicar as migrations

```bash
dotnet ef database update
```

### 4. Executar a aplicação

```bash
dotnet run
```

## Deploy

A API está hospedada no Render e utiliza um banco de dados PostgreSQL hospedado no Neon.

**API em produção:**  
https://jobtracker-backend-rrw0.onrender.com

## Objetivo do projeto

O JobTracker foi desenvolvido como projeto de portfólio para aplicar conhecimentos em desenvolvimento backend com C# e .NET, incluindo construção de APIs REST, autenticação, persistência de dados, organização em camadas e integração com inteligência artificial.

O projeto também busca explorar a aplicação de IA em um cenário real, utilizando informações profissionais do usuário para gerar análises relevantes durante a busca por oportunidades de emprego.

## Screenshots

### Landing Page
![Landing Page](Docs/Images/landingPage.png)

### Dashboard
![Dashboard](Docs/Images/dashboard.png)

### Análise de compatibilidade com IA
![Análise com IA](Docs/Images/compatibilidade.png)

### Resumo de compatibilidade com IA
![Análise com IA](Docs/Images/resumoIA.png)
