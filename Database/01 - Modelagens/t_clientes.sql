CREATE TABLE dbo.t_clientes
(
	 id_cliente			INT IDENTITY(1, 1)
	,nm_cliente			VARCHAR(50) NOT NULL
	,fl_ativo			BIT NOT NULL
	,dt_criacao			DATE NOT NULL
	,dt_ult_alteracao	SMALLDATETIME
)

ALTER TABLE t_clientes 
ADD  
	CONSTRAINT [PK_t_clientes(id_cliente)] PRIMARY KEY (id_cliente)
