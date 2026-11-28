/*=============================================================================
	TABELA HISTÓRICO DE VENDAS: Armazena o histórico de vendas de cada produto
===============================================================================*/
CREATE TABLE t_historico_venda 
(
   id_venda			 INT IDENTITY(1,1) NOT NULL
  ,id_venda_lote	 INT NOT NULL
  ,id_produto		 INT NOT NULL
  ,dt_venda			 DATE NOT NULL
  ,qt_vendida		 INT NOT NULL
  ,vl_custo_unitario DECIMAL(10,2) NOT NULL
)
ALTER TABLE t_historico_venda
ADD CONSTRAINT [PK_t_historico_venda(id_venda)] PRIMARY KEY (id_venda)

ALTER TABLE t_historico_venda
ADD CONSTRAINT [FK_t_historico_venda_X_t_historico_venda_lote(id_venda_lote)]
FOREIGN KEY (id_venda_lote)
REFERENCES t_historico_venda_lote(id_venda_lote)

ALTER TABLE t_historico_venda
ADD CONSTRAINT [FK_t_historico_venda_X_t_produto(id_produto)]
FOREIGN KEY (id_produto)
REFERENCES t_produto(id_produto)