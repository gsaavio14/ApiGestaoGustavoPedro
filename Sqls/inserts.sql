INSERT INTO autores (id_aut, nome_aut, nacionalidade_aut, ano_nascimento_aut, biografia_aut)
VALUES
    (1, 'Machado de Assis', 'Brasileira', 1839, 'Escritor brasileiro, um dos fundadores da Academia Brasileira de Letras.'),
    (2, 'Clarice Lispector', 'Brasileira', 1920, 'Escritora e jornalista, autora de romances e contos.'),
    (3, 'George Orwell', 'Britânica', 1903, 'Escritor e jornalista britânico, conhecido por obras de crítica política.');

INSERT INTO livros (
    id_liv,
    titulo_liv,
    isbn_liv,
    editora_liv,
    ano_publicacao_liv,
    genero_liv,
    quantidade_total_liv,
    quantidade_disponivel_liv,
    sinopse_liv,
    created_at,
    id_aut_liv
)
VALUES
    (1, 'Dom Casmurro', '9788500000011', 'Editora Exemplo', 1899, 'Romance', 3, 2,
     'Bentinho conta a sua história e a dúvida sobre Capitu.', '2026-10-01 08:00:00.000000', 1),
    (2, 'Memórias Póstumas de Brás Cubas', '9788500000028', 'Editora Exemplo', 1881, 'Romance', 2, 2,
     'Um defunto autor narra a sua própria vida.', '2026-10-01 08:10:00.000000', 1),
    (3, 'A Hora da Estrela', '9788500000035', 'Editora Exemplo', 1977, 'Romance', 2, 2,
     'A história de Macabéa, uma jovem nordestina no Rio de Janeiro.', '2026-10-01 08:20:00.000000', 2),
    (4, '1984', '9788500000042', 'Editora Exemplo', 1949, 'Ficção distópica', 4, 3,
     'Um futuro onde o Estado vigia e controla todas as pessoas.', '2026-10-01 08:30:00.000000', 3);

INSERT INTO leitores (id_lei, nome_lei, cpf_lei, email_lei, telefone_lei)
VALUES
    (1, 'Maria Souza', '52998224725', 'maria@email.com', '69991110001'),
    (2, 'Carlos Pereira', '11144477735', 'carlos@email.com', '69991110002'),
    (3, 'Ana Lima', '12345678909', 'ana@email.com', '69991110003');

-- Os valores de quantidade_disponivel_liv dos livros já consideram os empréstimos em aberto abaixo
INSERT INTO emprestimos (
    id_emp,
    id_lei_emp,
    id_liv_emp,
    data_emprestimo,
    data_prevista_devolucao,
    data_efetiva_devolucao,
    valor_multa
)
VALUES
    (1, 1, 1, '2026-11-20 10:00:00.000000', '2026-12-04 10:00:00.000000', NULL, 0.00),
    (2, 2, 4, '2026-11-10 14:00:00.000000', '2026-11-24 14:00:00.000000', NULL, 0.00),
    (3, 1, 3, '2026-10-01 09:00:00.000000', '2026-10-15 09:00:00.000000', '2026-10-18 09:00:00.000000', 3.00);