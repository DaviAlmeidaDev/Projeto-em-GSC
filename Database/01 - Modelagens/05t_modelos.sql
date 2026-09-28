/*=============================================================================
	TABELA MODELOS: Armazena o modelo de ML usado
===============================================================================*/
CREATE TABLE t_modelos 
(
   id_modelo		INT NOT NULL
  ,id_cliente		INT NOT NULL
  ,nm_algoritmo		VARCHAR(100) NOT NULL
  ,dt_treinamento	DATETIME NOT NULL
  ,dt_ult_alteracao DATETIME
  ,dt_criacao		DATE NOT NULL
)
ALTER TABLE t_modelos
ADD CONSTRAINT [PK_t_modelos(id_modelo)] PRIMARY KEY (id_modelo)

ALTER TABLE t_modelos
ADD CONSTRAINT [FK_t_modelos_X_t_cliente(id_cliente)]
FOREIGN KEY (id_cliente)
REFERENCES t_clientes(id_cliente)