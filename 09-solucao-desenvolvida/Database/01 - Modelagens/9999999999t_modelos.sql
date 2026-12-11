CREATE TABLE dbo.t_modelos
(
     id_modelo			INT IDENTITY(1, 1)
	,id_cliente			INT NOT NULL
	,nm_algoritmo		VARCHAR(100) NOT NULL
	,dt_treinamento		DATETIME NOT NULL
	,dt_ult_alteracao	DATETIME NOT NULL
	,dt_criacao			DATE 
)

ALTER TABLE dbo.t_modelos
ADD 
	 CONSTRAINT [PK_t_modelos(id_modelo)] PRIMARY KEY (id_modelo)
	,CONSTRAINT [FK_t_modelos_X_t_clientes(id_cliente)] FOREIGN KEY (id_cliente) REFERENCES t_clientes(id_cliente)
