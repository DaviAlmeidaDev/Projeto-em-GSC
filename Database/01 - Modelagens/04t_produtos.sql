/*=============================================================================
	TABELA PRODUTO: Armazena o produto que serão contados no estoque
===============================================================================*/
CREATE TABLE t_produto
(
   id_produto			INT IDENTITY(1,1) NOT NULL
  ,id_cliente				INT 
  ,nm_produto			VARCHAR(100) NOT NULL
  ,ds_produto			VARCHAR(100)
  ,vl_custo				DECIMAL(10,2)
  ,fl_ativo					BIT
  ,dt_ult_alteracao	DATETIME
  ,dt_criacao				DATE
)
ALTER TABLE t_produto
ADD CONSTRAINT [PK_t_produto(id_produto)] PRIMARY KEY (id_produto)

ALTER TABLE t_produto
ADD CONSTRAINT [FK_t_produto_X_t_cliente(id_cliente)]
FOREIGN KEY (id_cliente)
REFERENCES t_clientes(id_cliente)