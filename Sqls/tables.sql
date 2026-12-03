CREATE TABLE autores (
    id_aut INT NOT NULL AUTO_INCREMENT,
    nome_aut VARCHAR(200) NOT NULL,
    nacionalidade_aut VARCHAR(100) NOT NULL,
    ano_nascimento_aut INT NOT NULL,
    biografia_aut LONGTEXT NULL,
    PRIMARY KEY (id_aut)
);

CREATE TABLE livros (
    id_liv INT NOT NULL AUTO_INCREMENT,
    titulo_liv VARCHAR(200) NOT NULL,
    isbn_liv VARCHAR(20) NOT NULL,
    editora_liv VARCHAR(100) NOT NULL,
    ano_publicacao_liv INT NOT NULL,
    genero_liv VARCHAR(100) NOT NULL,
    quantidade_total_liv INT NOT NULL,
    quantidade_disponivel_liv INT NOT NULL,
    sinopse_liv LONGTEXT NULL,
    created_at DATETIME(6) NOT NULL,
    id_aut_liv INT NULL,
    PRIMARY KEY (id_liv),
    UNIQUE (isbn_liv),
    FOREIGN KEY (id_aut_liv) REFERENCES autores (id_aut) ON DELETE SET NULL
);

CREATE TABLE leitores (
    id_lei INT NOT NULL AUTO_INCREMENT,
    nome_lei VARCHAR(200) NOT NULL,
    cpf_lei VARCHAR(11) NOT NULL,
    email_lei VARCHAR(200) NOT NULL,
    telefone_lei VARCHAR(11) NOT NULL,
    PRIMARY KEY (id_lei),
    UNIQUE (cpf_lei),
    UNIQUE (email_lei),
    UNIQUE (telefone_lei)
);

CREATE TABLE emprestimos (
    id_emp INT NOT NULL AUTO_INCREMENT,
    id_lei_emp INT NOT NULL,
    id_liv_emp INT NOT NULL,
    data_emprestimo DATETIME(6) NOT NULL,
    data_prevista_devolucao DATETIME(6) NOT NULL,
    data_efetiva_devolucao DATETIME(6) NULL,
    valor_multa DECIMAL(10,2) NOT NULL DEFAULT 0,
    PRIMARY KEY (id_emp),
    FOREIGN KEY (id_lei_emp) REFERENCES leitores (id_lei) ON DELETE RESTRICT,
    FOREIGN KEY (id_liv_emp) REFERENCES livros (id_liv) ON DELETE RESTRICT
);