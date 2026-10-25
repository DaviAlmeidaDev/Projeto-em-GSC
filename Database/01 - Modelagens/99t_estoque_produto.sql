CREATE TABLE dbo.t_estoque_produto 
(
   id_estoque_produto		INT IDENTITY(1,1) NOT NULL
  ,id_estoque				INT NOT NULL
  ,id_produto				INT NOT NULL
  ,qt_atual					INT NOT NULL
  ,qt_minima				INT NOT NULL
  ,qt_maxima				INT NOT NULL
  ,vl_custo_unitario		DECIMAL(10,2) NOT NULL
  ,dt_ult_atualizacao		DATETIME 
)

ALTER TABLE t_estoque_produto
ADD CONSTRAINT [PK_t_estoque_produto(id_estoque_produto)] PRIMARY KEY (id_estoque_produto)

ALTER TABLE t_estoque_produto 
ADD CONSTRAINT [FK_t_estoque_X_t_produto(id_estoque)] 
FOREIGN KEY (id_estoque) 
REFERENCES t_estoque(id_estoque)

ALTER TABLE t_estoque_produto 
ADD CONSTRAINT [FK_t_estoque_produto_X_t_produto(id_produto)] 
FOREIGN KEY (id_produto) 
REFERENCES t_produto(id_produto)