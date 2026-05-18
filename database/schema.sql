-- Script de criação do banco de dados da Biblioteca SENAI
-- Execute este arquivo antes de rodar o sistema:


CREATE DATABASE IF NOT EXISTS biblioteca
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE biblioteca;

-- ── Tabela de Alunos
CREATE TABLE IF NOT EXISTS alunos (
    id         INT          NOT NULL AUTO_INCREMENT,
    nome       VARCHAR(100) NOT NULL,
    cpf        VARCHAR(14)  NOT NULL UNIQUE,
    email      VARCHAR(100) NOT NULL,
    matricula  VARCHAR(20)  NOT NULL UNIQUE,
    curso      VARCHAR(80)  NOT NULL,
    criado_em  TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ── Tabela de Funcionários 
CREATE TABLE IF NOT EXISTS funcionarios (
    id         INT            NOT NULL AUTO_INCREMENT,
    nome       VARCHAR(100)   NOT NULL,
    cpf        VARCHAR(14)    NOT NULL UNIQUE,
    email      VARCHAR(100)   NOT NULL,
    cargo      VARCHAR(80)    NOT NULL,
    salario    DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    criado_em  TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ── Tabela de Livros 
CREATE TABLE IF NOT EXISTS livros (
    id          INT          NOT NULL AUTO_INCREMENT,
    titulo      VARCHAR(200) NOT NULL,
    autor       VARCHAR(100) NOT NULL,
    isbn        VARCHAR(20)  NOT NULL UNIQUE,
    disponivel  TINYINT(1)   NOT NULL DEFAULT 1,
    criado_em   TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ── Dados de exemplo 
INSERT INTO alunos (nome, cpf, email, matricula, curso) VALUES
    ('Ana Paula Silva',    '111.222.333-44', 'ana@email.com',    'MAT001', 'Análise e Desenvolvimento de Sistemas'),
    ('Bruno Costa',        '222.333.444-55', 'bruno@email.com',  'MAT002', 'Engenharia de Software'),
    ('Carla Mendes',       '333.444.555-66', 'carla@email.com',  'MAT003', 'Ciência da Computação');

INSERT INTO funcionarios (nome, cpf, email, cargo, salario) VALUES
    ('Marcos Souza',       '444.555.666-77', 'marcos@email.com', 'Bibliotecário',       3500.00),
    ('Fernanda Lima',      '555.666.777-88', 'fernanda@email.com','Auxiliar de Acervo', 2200.00);

INSERT INTO livros (titulo, autor, isbn, disponivel) VALUES
    ('Clean Code',                     'Robert C. Martin', '978-0132350884', 1),
    ('Design Patterns',                'Gang of Four',     '978-0201633610', 1),
    ('O Programador Pragmático',       'Hunt & Thomas',    '978-8575221> 24', 0),
    ('Entendendo Algoritmos',          'Aditya Bhargava',  '978-8575225264', 1),
    ('Arquitetura Limpa',              'Robert C. Martin', '978-8550804606', 1);
