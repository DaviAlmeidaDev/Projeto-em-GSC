/*=============================================================================
	TABELA PRODUTO: Armazena o produto que serão contados no estoque
===============================================================================*/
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