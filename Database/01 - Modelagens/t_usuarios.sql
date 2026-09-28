CREATE TABLE dbo.t_usuarios
(
	 id_usuario			INT IDENTITY(1, 1)
	,nm_usuario			VARCHAR(150) NOT NULL
	,id_cliente			INTEGER NOT NULL
	,fl_ativo			BIT NOT NULL
	,dt_criacao			DATE NOT NULL
	,dt_ult_alteracao	SMALLDATETIME
)

ALTER TABLE dbo.t_usuarios
ADD
	 CONSTRAINT [PK_t_usuarios(id_usuario)] PRIMARY KEY (id_usuario)
	,CONSTRAINT [FK_t_usuarios_X_t_clientes(id_cliente)] FOREIGN KEY (id_cliente) REFERENCES dbo.t_clientes(id_cliente)