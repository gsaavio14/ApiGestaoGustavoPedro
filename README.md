# ApiGestaoGustavoPedro

API REST de gestão de processos, feita em C# com ASP.NET Core (net10.0), Entity Framework Core (MySQL), AutoMapper, JWT e Swagger.

## O que a API faz

- CRUD de **processos**, **clientes** e **marcações**
- Associa marcações a processos (N:N) e adiciona etapas a um processo
- Conclui um processo
- Login com JWT (`POST /auth/login`)

## Como rodar

1. Instale o **.NET SDK 10** e o **MySQL 8**.
2. Crie o banco e rode os scripts da pasta `Sqls`, nesta ordem:

```sql
CREATE DATABASE api_processos_db;
USE api_processos_db;
```

   1. `Sqls/tables.sql` (cria as tabelas)
   2. `Sqls/inserts.sql` (dados de exemplo)
   3. `Sqls/usuarios.sql` (tabela de usuários e um usuário de teste)

3. Confira a conexão em `appsettings.json` (usuário `root`, senha `root`, porta `3360`) e ajuste se o seu MySQL for diferente.
4. Rode o projeto:

```
dotnet run
```

5. Abra o Swagger em `http://localhost:5257/swagger`.

## Login de teste

```json
{
  "email": "gustavo@email.com",
  "senha": "qualquercoisa"
}
```

Devolve um token JWT válido por 5 minutos.

## Rotas

| Rota | Descrição |
| --- | --- |
| `GET /` | Status da API |
| `POST /auth/login` | Login (devolve JWT) |
| `GET, POST /clientes` | Lista e cria clientes |
| `GET, POST /marcacoes` | Lista e cria marcações |
| `GET, PUT, DELETE /marcacoes/{id}` | Busca, atualiza e exclui uma marcação |
| `GET /marcacoes/{id}/processos` | Processos de uma marcação |
| `GET, POST /processos` | Lista e cria processos |
| `GET, PUT, DELETE /processos/{id}` | Busca, atualiza e exclui um processo |
| `POST /processos/{id}/concluir` | Conclui o processo |
| `POST /processos/{id}/marcacoes/{marcacaoId}` | Associa uma marcação |
| `POST /processos/{id}/etapas` | Adiciona uma etapa |

## Observação sobre a chave JWT

No `appsettings.json` a chave (`Jwt:Key`) é apenas um valor de exemplo. A chave real fica em `appsettings.Development.json`, que não é enviado ao GitHub.

## Autores

Gustavo e Pedro