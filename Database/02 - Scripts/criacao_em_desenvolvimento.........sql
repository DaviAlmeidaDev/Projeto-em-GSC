IF NOT EXISTS
(
	SELECT *
	FROM sys.databases
	WHERE name = 'NEXUSCORP'
)
BEGIN
	CREATE DATABASE NEXUSCORP

	PRINT 'Banco de dados "NEXUSCORP" criado.'
END
GO 

USE NEXUSCORP;
GO

IF NOT EXISTS
(
	SELECT *
	FROM sys.tables
	WHERE 
		name = 't_cliente'
		AND schema_id = 1
)
BEGIN
	CREATE TABLE dbo.t_cliente
	(
		 id_cliente			INT IDENTITY(1, 1)
		,nm_cliente			VARCHAR(50) NOT NULL
		,fl_ativo			BIT NOT NULL
		,dt_criacao			DATE NOT NULL
		,dt_ult_alteracao	SMALLDATETIME
	)

	ALTER TABLE t_cliente
	ADD  
		CONSTRAINT [PK_t_cliente(id_cliente)] PRIMARY KEY (id_cliente)

	PRINT 'Tabela "t_cliente" criada.'
END

IF NOT EXISTS
(
	SELECT 1
	FROM sys.tables 
	WHERE 
		name = 't_estoque'
		AND schema_id = 1
)
BEGIN
	CREATE TABLE dbo.t_estoque 
	(
	   id_estoque			INT IDENTITY(1,1) NOT NULL
	  ,id_cliente			INT NOT NULL
	  ,dt_criacao			DATE NOT NULL
	)

	ALTER TABLE t_estoque
	ADD CONSTRAINT [PK_t_estoque(id_estoque)] PRIMARY KEY (id_estoque)

	ALTER TABLE t_estoque 
	ADD CONSTRAINT [FK_t_estoque_X_t_cliente(id_cliente)] 
	FOREIGN KEY (id_cliente) 
	REFERENCES t_cliente(id_cliente)

	PRINT 'Tabela "t_estoque" criada.'
END


IF  NOT EXISTS
(
	SELECT 1
	FROM sys.tables 
	WHERE 
		name = 't_produto'
		AND schema_id = 1
)
BEGIN
	CREATE TABLE dbo.t_produto
	(
	   id_produto			INT IDENTITY(1,1) NOT NULL
	  ,id_estoque			INT NOT NULL
	  ,nm_produto			VARCHAR(100) NOT NULL
	  ,ds_produto			VARCHAR(100)
	  ,vl_custo_unitario	DECIMAL(10,2)
	  ,fl_ativo				BIT
	  ,dt_ult_alteracao		DATETIME
	  ,dt_criacao			DATE
	)
	ALTER TABLE t_produto
	ADD CONSTRAINT [PK_t_produto(id_produto)] PRIMARY KEY (id_produto)

	ALTER TABLE t_produto
	ADD CONSTRAINT [FK_t_produto_X_t_estoque(id_estoque)]
	FOREIGN KEY (id_estoque)
	REFERENCES t_estoque(id_estoque)

	PRINT 'Tabela "t_produto" criada.'
END


IF  NOT EXISTS
(
	SELECT 1
	FROM sys.tables 
	WHERE 
		name = 't_estoque_produto'
		AND schema_id = 1
)
BEGIN
	CREATE TABLE dbo.t_estoque_produto 
	(
	   id_estoque_produto		INT IDENTITY(1,1) NOT NULL
	  ,id_estoque				INT NOT NULL
	  ,id_produto				INT NOT NULL
	  ,qt_atual					INT NOT NULL
	  ,qt_minima				INT NOT NULL
	  ,qt_maxima				INT NOT NULL
	  ,dt_ult_atualizacao		DATETIME 
	)

	ALTER TABLE t_estoque_produto
	ADD CONSTRAINT [PK_t_estoque_produto(id_estoque_produto)] PRIMARY KEY (id_estoque_produto)

	ALTER TABLE t_estoque_produto 
	ADD CONSTRAINT [FK_t_estoque_X_t_produto(id_estoque)] 
	FOREIGN KEY (id_estoque) 
	REFERENCES t_estoque(id_estoque)

	ALTER TABLE t_estoque_produto 
	ADD CONSTRAINT [FK_t_estoque_produto_X_t_produto(id_produto)] 
	FOREIGN KEY (id_produto) 
	REFERENCES t_produto(id_produto)

	PRINT 'Tabela "t_estoque_produto" criada.'
END