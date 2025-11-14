------------------------------------------------------------
--  BANCO DE DADOS PRINCIPAL
------------------------------------------------------------
CREATE DATABASE AUTONOMUSBANCO;
GO

USE AUTONOMUSBANCO;
GO

------------------------------------------------------------
--  TABELAS PRINCIPAIS
------------------------------------------------------------

CREATE TABLE Cliente(
    id_cliente INT IDENTITY(1,1) PRIMARY KEY,
    nome_cliente VARCHAR(100) NOT NULL,
    sobrenome_cliente VARCHAR(100) NOT NULL,
    email_cliente VARCHAR(150) NOT NULL,
    genero_cliente VARCHAR(20) NOT NULL,
    estado_cliente VARCHAR(50) NOT NULL,
    tel_cliente VARCHAR(20) NOT NULL,
    senha_cliente VARCHAR(200) NOT NULL,
    avaliacao_cliente FLOAT NULL
);
GO

CREATE TABLE Prestador(
    id_prestador INT IDENTITY(1,1) PRIMARY KEY,
    nome_prestador VARCHAR(100) NOT NULL,
    sobrenome_prestador VARCHAR(100) NOT NULL,
    email_prestador VARCHAR(150) NOT NULL,
    genero_prestador VARCHAR(20) NOT NULL,
    estado_prestador VARCHAR(50) NOT NULL,
    tel_prestador VARCHAR(20) NOT NULL,
    senha_prestador VARCHAR(200) NOT NULL,
    avaliacao_prestador FLOAT NULL
);
GO

CREATE TABLE Login(
    id_usuario INT IDENTITY(1,1) PRIMARY KEY,
    email VARCHAR(150) NOT NULL,
    senha VARCHAR(200) NOT NULL,
    tipo VARCHAR(50) NOT NULL
);
GO

CREATE TABLE Chat(
    id_chat INT IDENTITY(1,1) PRIMARY KEY,
    texto_chat VARCHAR(MAX) NULL,
    data_envio DATETIME NOT NULL,
    id_cliente INT NOT NULL,
    id_prestador INT NOT NULL
);
GO

CREATE TABLE Agenda_Cliente(
    id_agenda_cliente INT IDENTITY(1,1) PRIMARY KEY,
    id_cliente INT NOT NULL,
    dia_semana VARCHAR(20) NOT NULL,
    horario VARCHAR(20) NOT NULL
);
GO

CREATE TABLE Agenda_Prestador(
    id_agenda_prestador INT IDENTITY(1,1) PRIMARY KEY,
    id_prestador INT NOT NULL,
    dia_semana VARCHAR(20) NOT NULL,
    horario VARCHAR(20) NOT NULL
);
GO

CREATE TABLE Publicacao_Cliente(
    id_publicacao_cliente INT IDENTITY(1,1) PRIMARY KEY,
    id_cliente INT NOT NULL,
    categoria_publicacao_cliente VARCHAR(50) NOT NULL,
    descricao_publicacao_cliente VARCHAR(MAX) NOT NULL,
    valor_publicacao_cliente FLOAT NULL,
    forma_de_atendimento_cliente VARCHAR(50) NOT NULL,
    data_publicacao_cliente DATETIME NOT NULL
);
GO

CREATE TABLE Publicacao_Cliente_Subcategoria(
    id_publicacao_cliente_subcategoria INT IDENTITY(1,1) PRIMARY KEY,
    id_publicacao_cliente INT NOT NULL,
    subcategoria_cliente VARCHAR(100) NOT NULL
);
GO

CREATE TABLE Publicacao_Prestador(
    id_publicacao_prestador INT IDENTITY(1,1) PRIMARY KEY,
    id_prestador INT NOT NULL,
    categoria_publicacao_prestador VARCHAR(50) NOT NULL,
    descricao_publicacao_prestador VARCHAR(MAX) NOT NULL,
    valor_publicacao_prestador FLOAT NULL,
    forma_de_atendimento_prestador VARCHAR(50) NOT NULL,
    data_publicacao_prestador DATETIME NOT NULL
);
GO

CREATE TABLE Publicacao_Prestador_Subcategoria(
    id_publicacao_prestador_subcategoria INT IDENTITY(1,1) PRIMARY KEY,
    id_publicacao_prestador INT NOT NULL,
    subcategoria_prestador VARCHAR(100) NOT NULL
);
GO

CREATE TABLE Publicacao_Prestador_Abordagem(
    id_prestador_abordagem INT IDENTITY(1,1) PRIMARY KEY,
    id_publicacao_prestador INT NOT NULL,
    descricao_abordagem_prestador VARCHAR(200) NOT NULL
);
GO

CREATE TABLE Publicacao_Prestador_Experiencias(
    id_publicacao_prestador_experiencia INT IDENTITY(1,1) PRIMARY KEY,
    id_publicacao_prestador INT NOT NULL,
    descricao_experiencia_prestador VARCHAR(200) NOT NULL
);
GO

CREATE TABLE Publicacao_Prestador_Habilidades(
    id_prestador_habilidades INT IDENTITY(1,1) PRIMARY KEY,
    id_publicacao_prestador INT NOT NULL,
    descricao_habilidade_prestador VARCHAR(200) NOT NULL
);
GO

CREATE TABLE Publicacao_Prestador_Qualidades(
    id_prestador_qualidades INT IDENTITY(1,1) PRIMARY KEY,
    id_publicacao_prestador INT NOT NULL,
    descricao_qualidade_prestador VARCHAR(200) NOT NULL
);
GO

------------------------------------------------------------
--  STORED PROCEDURES
------------------------------------------------------------

------------------------------------------------------------
-- LOGIN
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_InserirLogin
(
    @Email VARCHAR(100),
    @Senha VARCHAR(200),
    @Tipo VARCHAR(50)
)
AS
BEGIN
    INSERT INTO Login(email, senha, tipo)
    VALUES (@Email, @Senha, @Tipo);

    SELECT SCOPE_IDENTITY() AS id_usuario;
END
GO

------------------------------------------------------------
-- CLIENTE / PRESTADOR BUSCA & INSERÇÃO
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_InserirCliente
(
    @Nome VARCHAR(100),
    @Sobrenome VARCHAR(100),
    @Email VARCHAR(150),
    @Genero VARCHAR(20),
    @Estado VARCHAR(50),
    @Telefone VARCHAR(20),
    @Senha VARCHAR(200)
)
AS
BEGIN
    INSERT INTO Cliente(nome_cliente, sobrenome_cliente, email_cliente, genero_cliente, estado_cliente, tel_cliente, senha_cliente)
    VALUES (@Nome, @Sobrenome, @Email, @Genero, @Estado, @Telefone, @Senha);

    SELECT SCOPE_IDENTITY() AS id_cliente;
END
GO


CREATE OR ALTER PROCEDURE sp_InserirPrestador
(
    @Nome VARCHAR(100),
    @Sobrenome VARCHAR(100),
    @Email VARCHAR(150),
    @Genero VARCHAR(20),
    @Estado VARCHAR(50),
    @Telefone VARCHAR(20),
    @Senha VARCHAR(200)
)
AS
BEGIN
    INSERT INTO Prestador(nome_prestador, sobrenome_prestador, email_prestador, genero_prestador, estado_prestador, tel_prestador, senha_prestador)
    VALUES (@Nome, @Sobrenome, @Email, @Genero, @Estado, @Telefone, @Senha);

    SELECT SCOPE_IDENTITY() AS id_prestador;
END
GO

------------------------------------------------------------
-- AGENDA CLIENTE (CORRIGIDA)
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_AtualizarAgendaCliente
(
    @id_cliente INT,
    @dia_semana VARCHAR(20),
    @horario VARCHAR(20)
)
AS
BEGIN
    -- CORREÇÃO IMPORTANTE AQUI
    DELETE FROM Agenda_Cliente WHERE id_cliente = @id_cliente;

    INSERT INTO Agenda_Cliente(id_cliente, dia_semana, horario)
    VALUES (@id_cliente, @dia_semana, @horario);
END
GO

------------------------------------------------------------
-- AGENDA PRESTADOR
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_AtualizarAgendaPrestador
(
    @id_prestador INT,
    @dia_semana VARCHAR(20),
    @horario VARCHAR(20)
)
AS
BEGIN
    DELETE FROM Agenda_Prestador WHERE id_prestador = @id_prestador;

    INSERT INTO Agenda_Prestador(id_prestador, dia_semana, horario)
    VALUES (@id_prestador, @dia_semana, @horario);
END
GO


------------------------------------------------------------
-- CHAT
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_InserirChat
(
    @TextoChat VARCHAR(MAX),
    @DataEnvio DATETIME,
    @IdCliente INT,
    @IdPrestador INT
)
AS
BEGIN
    INSERT INTO Chat(texto_chat, data_envio, id_cliente, id_prestador)
    VALUES (@TextoChat, @DataEnvio, @IdCliente, @IdPrestador);

    SELECT SCOPE_IDENTITY() AS id_chat;
END
GO

------------------------------------------------------------
-- PUBLICAÇÃO CLIENTE
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_InserirPublicacaoCliente
(
    @IdCliente INT,
    @Categoria VARCHAR(50),
    @Descricao VARCHAR(MAX),
    @Valor FLOAT,
    @Forma VARCHAR(50),
    @Data DATETIME
)
AS
BEGIN
    INSERT INTO Publicacao_Cliente(id_cliente, categoria_publicacao_cliente, descricao_publicacao_cliente, valor_publicacao_cliente, forma_de_atendimento_cliente, data_publicacao_cliente)
    VALUES (@IdCliente, @Categoria, @Descricao, @Valor, @Forma, @Data);

    SELECT SCOPE_IDENTITY() AS id_publicacao_cliente;
END
GO

CREATE OR ALTER PROCEDURE sp_DeletarPublicacaoCliente
(
    @IdPublicacao INT
)
AS
BEGIN
    DELETE FROM Publicacao_Cliente_Subcategoria WHERE id_publicacao_cliente = @IdPublicacao;
    DELETE FROM Publicacao_Cliente WHERE id_publicacao_cliente = @IdPublicacao;
END
GO

------------------------------------------------------------
-- PUBLICAÇÃO PRESTADOR
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_InserirPublicacaoPrestador
(
    @IdPrestador INT,
    @Categoria VARCHAR(50),
    @Descricao VARCHAR(MAX),
    @Valor FLOAT,
    @Forma VARCHAR(50),
    @Data DATETIME
)
AS
BEGIN
    INSERT INTO Publicacao_Prestador(id_prestador, categoria_publicacao_prestador, descricao_publicacao_prestador, valor_publicacao_prestador, forma_de_atendimento_prestador, data_publicacao_prestador)
    VALUES (@IdPrestador, @Categoria, @Descricao, @Valor, @Forma, @Data);

    SELECT SCOPE_IDENTITY() AS id_publicacao_prestador;
END
GO

CREATE OR ALTER PROCEDURE sp_DeletarPublicacaoPrestador
(
    @IdPublicacao INT
)
AS
BEGIN
    DELETE FROM Publicacao_Prestador_Subcategoria WHERE id_publicacao_prestador = @IdPublicacao;
    DELETE FROM Publicacao_Prestador_Abordagem WHERE id_publicacao_prestador = @IdPublicacao;
    DELETE FROM Publicacao_Prestador_Experiencias WHERE id_publicacao_prestador = @IdPublicacao;
    DELETE FROM Publicacao_Prestador_Qualidades WHERE id_publicacao_prestador = @IdPublicacao;
    DELETE FROM Publicacao_Prestador_Habilidades WHERE id_publicacao_prestador = @IdPublicacao;
    DELETE FROM Publicacao_Prestador WHERE id_publicacao_prestador = @IdPublicacao;
END
GO
