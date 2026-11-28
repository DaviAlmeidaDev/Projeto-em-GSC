/*=============================================================================
	TABELA HISTÓRICO DE VENDAS: Armazena o histórico de vendas de cada produto
===============================================================================*/
CREATE TABLE dbo.t_historico_venda_lote 
(
   id_venda_lote		INT IDENTITY(1,1) NOT NULL
  ,id_cliente			INT NOT NULL
  ,dt_criacao			DATE NOT NULL
)
ALTER TABLE dbo.t_historico_vendas_lote
ADD CONSTRAINT [PK_t_historico_vendas_lote(id_venda_lote)] PRIMARY KEY (id_venda_lote)

ALTER TABLE dbo.t_historico_vendas_lote
ADD CONSTRAINT [FK_t_historico_vendas_lote_X_t_cliente(id_cliente)]
FOREIGN KEY (id_cliente)
REFERENCES t_clientes(id_cliente)