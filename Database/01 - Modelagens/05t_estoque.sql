/*====================================================================
	TABELA ESTOQUE: Armazena os produtos e quantidade estocada
======================================================================*/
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