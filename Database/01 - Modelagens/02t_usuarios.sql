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