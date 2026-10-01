/*====================================================================
	TABELA ESTOQUE: Armazena os produtos e quantidade estocada
======================================================================*/
CREATE TABLE t_estoque 
(
   id_estoque			INT IDENTITY(1,1) NOT NULL
  ,id_produto			INT NOT NULL
  ,qt_atual					INT NOT NULL
  ,qt_minima				INT NOT NULL
  ,qt_maxima			INT NOT NULL
  ,vl_custo_unitario	DECIMAL(10,2) NOT NULL
  ,dt_ult_alteracao	DATETIME 
  ,dt_criacao				DATE NOT NULL
)

ALTER TABLE t_estoque
ADD CONSTRAINT [PK_t_estoque(id_estoque)] PRIMARY KEY (id_estoque)

ALTER TABLE t_estoque 
ADD CONSTRAINT [FK_t_estoque_X_t_produto(id_produto)] 
FOREIGN KEY (id_produto) 
REFERENCES t_produto(id_produto)