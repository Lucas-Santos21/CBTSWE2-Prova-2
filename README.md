# Prova II - Sistemas Web II

## 📚 Sobre o projeto

Sistema de gerenciamento de usuários e produtos, desenvolvido como parte da Prova II da disciplina de Sistemas Web II, utilizando:

- ASP.NET Core Web API
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- SQLite
- Bootstrap
- Windows Forms
- JWT (JSON Web Token)
- Cookie Authentication
- Swagger / OpenAPI

O projeto utiliza uma arquitetura organizada em três aplicações independentes: uma API REST responsável pelo acesso aos dados e pelas operações CRUD, um Website para gerenciamento de produtos e uma aplicação Desktop para gerenciamento de usuários.

A comunicação entre as aplicações é realizada por meio de requisições HTTP, utilizando a API como camada central de acesso aos dados.

## 💻 Requisitos

- Visual Studio 2026
- SDK .NET 10
- Windows (para executar a aplicação Desktop)
- Entity Framework Core Tools

## 🛠️ Executar

1. Clone o repositório.
2. Abra `Prova2.sln` no Visual Studio.
3. Restaure os pacotes NuGet dos projetos.
4. Configure as URLs da API nos arquivos de configuração do Website e da aplicação Desktop, conforme as portas definidas em `launchSettings.json`.
5. Na primeira execução, crie ou atualize o banco de dados utilizando as migrations do Entity Framework Core:

   ```powershell
   dotnet ef database update --project Prova2.API --startup-project Prova2.API
   ```

6. Execute primeiro o projeto `Prova2.API`.
7. Execute o projeto `Prova2.Web` para acessar o Website.
8. Execute o projeto `Prova2.Desktop` para acessar o gerenciamento de usuários.

A API utiliza SQLite para armazenar os dados. Sua documentação e seus endpoints podem ser acessados por meio do Swagger, no endereço `/swagger`.

**Observação:** a API precisa estar em execução para que o Website e a aplicação Desktop consigam realizar suas operações.

## 🚀 Funcionalidades

### API

- CRUD completo de usuários.
- CRUD completo de produtos.
- Consulta de usuários e produtos por identificador.
- Persistência de dados utilizando Entity Framework Core e SQLite.
- Autenticação de usuários utilizando JWT.
- Proteção dos endpoints de produtos por autenticação.
- Armazenamento de senhas utilizando hash.
- Registro dos usuários responsáveis pelo cadastro e pela última atualização dos produtos.
- Tratamento de operações inválidas e exclusões de usuários vinculados a produtos.
- Documentação e testes dos endpoints por meio do Swagger.

### Website

- Autenticação de usuários por meio de login.
- Gerenciamento de sessão utilizando Cookie Authentication.
- Comunicação com a API REST por meio de requisições HTTP.
- Cadastro de produtos.
- Listagem de produtos cadastrados.
- Edição de produtos.
- Exclusão de produtos.
- Alteração do status dos produtos.
- Registro automático do usuário responsável pelo cadastro e pelas atualizações.
- Proteção das páginas de gerenciamento de produtos para usuários autenticados.
- Página de créditos com informações dos desenvolvedores e da instituição.

### Aplicação Desktop

- Gerenciamento de usuários por meio de Windows Forms.
- Cadastro de usuários.
- Consulta de usuários por código.
- Edição de usuários.
- Alteração opcional de senha durante a edição.
- Ativação e desativação de usuários.
- Exclusão de usuários.
- Filtros para visualização de usuários ativos e inativos.
- Atualização automática da listagem após as operações.
- Comunicação com a API REST por meio de requisições HTTP.

## 🏗️ Estrutura principal

- `Prova2.API/` — aplicação ASP.NET Core Web API, responsável pelas operações CRUD, autenticação e persistência dos dados.
- `Prova2.API/Controllers/` — controllers responsáveis pelos endpoints de usuários, produtos e autenticação.
- `Prova2.API/Models/` — entidades, modelos de requisição e modelos de resposta.
- `Prova2.API/Data/` — contexto do Entity Framework Core e acesso ao banco de dados.
- `Prova2.API/Migrations/` — migrações do Entity Framework Core.
- `Prova2.Web/` — aplicação ASP.NET Core MVC responsável pela interface Web e pelo gerenciamento de produtos.
- `Prova2.Web/Controllers/` — controllers responsáveis pela navegação e pelas operações do Website.
- `Prova2.Web/Views/` — páginas Razor da aplicação.
- `Prova2.Web/wwwroot/` — arquivos CSS, JavaScript e recursos estáticos.
- `Prova2.Desktop/` — aplicação Windows Forms responsável pelo gerenciamento de usuários.
- `Prova2.Desktop/Forms/` — formulários da aplicação Desktop.
- `Prova2.Desktop/Models/` — modelos utilizados pela aplicação Desktop.
- `Prova2.Desktop/Services/` — serviços responsáveis pela comunicação com a API.
- `Prova2.sln` — solução que reúne os três projetos.

## 🔐 Autenticação e auditoria

A aplicação utiliza JWT para autenticação na API e Cookie Authentication para gerenciar a sessão do usuário no Website.

As senhas são armazenadas utilizando hash, evitando o armazenamento em texto puro.

Os produtos possuem informações de auditoria para identificar:

- `IdUsuarioCadastro`: usuário responsável pelo cadastro do produto.
- `IdUsuarioUpdate`: usuário responsável pela última atualização do produto, incluindo alterações de status.

Essas informações são obtidas a partir do usuário autenticado, evitando que sejam definidas livremente pelo cliente.

## 👥 Autores (Dupla)

- **Lucas Santos** — [GitHub/Lucas-Santos21](https://github.com/Lucas-Santos21)
- **Kaueh Farias** — [GitHub/KauehF](https://github.com/KauehF)

---

**Curso:** Análise e Desenvolvimento de Sistemas – ADS 671  
**Instituição:** Instituto Federal de São Paulo – IFSP  
**Campus:** Cubatão – SP  
**Disciplina:** Sistemas Web II  
**Professor:** Wellington Tuler Moraes  
**Trabalho:** Prova II — Gerenciamento de Usuários e Produtos
