# ApiBiblioteca (Gustavo e Pedro)

API REST de gestão de uma biblioteca, feita em C# com ASP.NET Core (net10.0), Entity Framework Core (MySQL), AutoMapper, JWT e Swagger.

## O que a API faz

- CRUD de **autores**, **livros**, **leitores** e **empréstimos**
- Lista os livros de um autor e o histórico de empréstimos de um leitor
- Empréstimo com prazo de 14 dias, limite de 3 livros por leitor e controle de estoque
- Devolução com multa de R$ 1,00 por dia de atraso
- Login com JWT (`POST /auth/login`)

## Como rodar

1. Instale o **.NET SDK 10** e o **MySQL 8**.
2. Crie o banco e rode os scripts da pasta `Sqls`, nesta ordem:

```sql
CREATE DATABASE api_biblioteca_db;
USE api_biblioteca_db;
```

   1. `Sqls/tables.sql` (cria as tabelas)
   2. `Sqls/inserts.sql` (dados de exemplo)
   3. `Sqls/usuarios.sql` (tabela de usuários do login e um usuário de teste)

3. Confira a conexão em `appsettings.json` (banco `api_biblioteca_db`, usuário `root`, senha `root`, porta `3360`) e ajuste se o seu MySQL for diferente.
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
| `GET, POST /autores` | Lista e cria autores |
| `GET, PUT, DELETE /autores/{id}` | Busca, atualiza e exclui um autor |
| `GET /autores/{id}/livros` | Livros de um autor |
| `GET, POST /livros` | Lista e cria livros |
| `GET, PUT, DELETE /livros/{id}` | Busca, atualiza e exclui um livro |
| `GET, POST /leitores` | Lista e cria leitores |
| `GET, PUT, DELETE /leitores/{id}` | Busca, atualiza e exclui um leitor |
| `GET /leitores/{id}/emprestimos` | Histórico de empréstimos de um leitor |
| `GET, POST /emprestimos` | Lista e cria empréstimos |
| `GET, PUT, DELETE /emprestimos/{id}` | Busca, renova (muda a data prevista) e exclui um empréstimo |
| `POST /emprestimos/{id}/devolucao` | Devolve o livro e calcula a multa |

## Regras de negócio

- **Livro:** ISBN único (10 a 13 números); ano no futuro não vale (era `DC`); `AC` guarda o ano negativo; não baixa a quantidade total abaixo do que está emprestado; não exclui livro que tem empréstimos.
- **Leitor:** CPF válido; CPF, e-mail e telefone não podem repetir; não exclui leitor que tem empréstimos.
- **Empréstimo:** só empresta se houver exemplar disponível; o leitor não pode ficar com 2 exemplares do mesmo livro nem com mais de 3 livros em aberto; devolvido não pode ser alterado.

## Observação sobre a chave JWT

No `appsettings.json` a chave (`Jwt:Key`) é apenas um valor de exemplo. A chave real fica em `appsettings.Development.json`, que não é enviado ao GitHub.

## Autores

Gustavo e Pedro