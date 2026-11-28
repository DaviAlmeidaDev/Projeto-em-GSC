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
		,dt_ult_alteracao	DATETIME
	)

	ALTER TABLE t_cliente
	ADD  
		CONSTRAINT [PK_t_cliente(id_cliente)] PRIMARY KEY (id_cliente)

	PRINT 'Tabela "t_cliente" criada.'
END

IF NOT EXISTS
(
	SELECT *
	FROM sys.tables
	WHERE 
		name = 't_usuario'
		AND schema_id = 1
)
BEGIN
	CREATE TABLE dbo.t_usuario
	(
		 id_usuario			INT IDENTITY(1, 1)
		,nm_usuario			VARCHAR(150) NOT NULL
		,nm_email			VARCHAR(300)
		,bin_senha_hash		VARBINARY(Max)
		,bin_senha_salt		VARBINARY(Max)
		,id_cliente			INT NOT NULL
		,fl_ativo			BIT NOT NULL
		,dt_criacao			DATE NOT NULL
		,dt_ult_alteracao	DATETIME
	)

	ALTER TABLE dbo.t_usuario
	ADD
		 CONSTRAINT [PK_t_usuario(id_usuario)] PRIMARY KEY (id_usuario)
		,CONSTRAINT [FK_t_usuario_X_t_cliente(id_cliente)] FOREIGN KEY (id_cliente) REFERENCES dbo.t_cliente(id_cliente)

	PRINT 'Tabela "t_usuario" criada.'
END

IF NOT EXISTS
(
	SELECT *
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

IF NOT EXISTS
(
	SELECT *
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
	  ,qt_atual				INT
	  ,qt_minima			INT
	  ,qt_maxima			INT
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

IF NOT EXISTS
(
	SELECT *
	FROM sys.tables
	WHERE 
		name = 't_historico_venda_lote'
		AND schema_id = 1
)
BEGIN
	CREATE TABLE dbo.t_historico_venda_lote 
	(
	   id_venda_lote		INT IDENTITY(1,1) NOT NULL
	  ,id_cliente			INT NOT NULL
	  ,dt_criacao			DATE NOT NULL
	)
	ALTER TABLE dbo.t_historico_venda_lote
	ADD CONSTRAINT [PK_t_historico_venda_lote(id_venda_lote)] PRIMARY KEY (id_venda_lote)

	ALTER TABLE dbo.t_historico_venda_lote
	ADD CONSTRAINT [FK_t_historico_venda_lote_X_t_cliente(id_cliente)]
	FOREIGN KEY (id_cliente)
	REFERENCES t_cliente(id_cliente)

	PRINT 'Tabela "t_historico_venda_lote" criada.'

END

IF NOT EXISTS
(
	SELECT *
	FROM sys.tables
	WHERE 
		name = 't_historico_venda'
		AND schema_id = 1
)
BEGIN
	CREATE TABLE t_historico_vendaS 
	(
	   id_venda			 INT IDENTITY(1,1) NOT NULL
	  ,id_venda_lote	 INT NOT NULL
	  ,id_produto		 INT NOT NULL
	  ,dt_venda			 DATE NOT NULL
	  ,qt_vendida		 INT NOT NULL
	  ,vl_custo_unitario DECIMAL(10,2) NOT NULL
	)
	ALTER TABLE t_historico_venda
	ADD CONSTRAINT [PK_t_historico_venda(id_venda)] PRIMARY KEY (id_venda)

	ALTER TABLE t_historico_venda
	ADD CONSTRAINT [FK_t_historico_venda_X_t_historico_venda_lote(id_venda_lote)]
	FOREIGN KEY (id_venda_lote)
	REFERENCES t_historico_venda_lote(id_venda_lote)

	ALTER TABLE t_historico_venda
	ADD CONSTRAINT [FK_t_historico_venda_X_t_produto(id_produto)]
	FOREIGN KEY (id_produto)
	REFERENCES t_produto(id_produto)
	
	PRINT 'Tabela "t_historico_venda" criada.'
END

