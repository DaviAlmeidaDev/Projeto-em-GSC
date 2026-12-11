IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_historico_venda' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_historico_venda;
    PRINT 'Tabela "t_historico_venda" removida.';
END

IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_historico_venda_lote' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_historico_venda_lote;
    PRINT 'Tabela "t_historico_venda_lote" removida.';
END


IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_usuario' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_usuario;
    PRINT 'Tabela "t_usuario" removida.';
END



IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_produto' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_produto;
    PRINT 'Tabela "t_produto" removida.';
END


IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_estoque' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_estoque;
    PRINT 'Tabela "t_estoque" removida.';
END


IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_cliente' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_cliente;
    PRINT 'Tabela "t_cliente" removida.';
END
