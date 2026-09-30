/*=============================================================================
	TABELA HISTÓRICO DE VENDAS: Armazena o histórico de vendas de cada produto
===============================================================================*/
CREATE TABLE t_historico_vendas 
(
   id_venda			 INT IDENTITY(1,1) NOT NULL
  ,id_cliente		 INT NOT NULL
  ,id_produto		 INT NOT NULL
  ,dt_venda			 INT NOT NULL
  ,qt_vendida		 INT NOT NULL
  ,vl_custo_unitario DECIMAL(10,2) NOT NULL
  ,vl_total_vendas   DECIMAL(12,2) NOT NULL
)
ALTER TABLE t_historico_vendas
ADD CONSTRAINT [PK_t_historico_vendas(id_venda)] PRIMARY KEY (id_venda)

ALTER TABLE t_historico_vendas
ADD CONSTRAINT [FK_t_historico_vendas_X_t_cliente(id_cliente)]
FOREIGN KEY (id_cliente)
REFERENCES t_clientes(id_cliente)

ALTER TABLE t_historico_vendas
ADD CONSTRAINT [FK_t_historico_vendas_X_t_produto(id_produto)]
FOREIGN KEY (id_produto)
REFERENCES t_produto(id_produto)