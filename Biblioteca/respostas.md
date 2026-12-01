1. Complete a tabela com o **verbo** e a **rota** REST de cada ação. Siga as regras da Aula 1: o verbo diz a ação, e a URL diz o recurso.

   | Ação | Verbo | Rota |
   |---|---|---|
   | Listar os livros | | |
   | Buscar o livro 7 | | |
   | Cadastrar um livro | | |
   | Alterar o livro 7 | | |
   | Remover o livro 7 | | |
   | Emprestar o livro 7 | | |
   | Devolver o livro 7 | | |
   | Listar só os livros emprestados com "dom" no título | | |

2. Escreva o **JSON** que o cliente manda para cadastrar o livro *Dom Casmurro*, do autor de Id 1, ISBN `9788535910664`, publicado em 1899.
3. Qual destas rotas está fora do padrão REST, e por quê? `GET /api/livros/obterPorIsbn?isbn=9788535910664` ou `GET /api/livros?isbn=9788535910664`.
4. Para cada situação, diga o status code e se a culpa é de quem pediu ou do servidor:
   - a) cadastrar livro com título de 2 letras;
   - b) buscar o livro 999, que não existe;
   - c) cadastrar livro com um ISBN que já está gravado;
   - d) o PostgreSQL está parado e o `GET` falha.
