CREATE TABLE usuarios (
    id INT NOT NULL AUTO_INCREMENT,
    nome LONGTEXT NOT NULL,
    email LONGTEXT NOT NULL,
    senha_hash LONGTEXT NOT NULL,
    PRIMARY KEY (id)
);

INSERT INTO usuarios (nome, email, senha_hash)
VALUES ('Gustavo', 'gustavo@email.com', 'senha123');