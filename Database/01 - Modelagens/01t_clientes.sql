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
