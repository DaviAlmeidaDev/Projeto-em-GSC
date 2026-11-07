--APAGA AS TABELAS FILHAS (Dependem de outras)
IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_historico_vendas_lote' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_historico_vendas_lote;
    PRINT 'Tabela "t_historico_vendas_lote" removida.';
END

IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_historico_vendas' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_historico_vendas;
    PRINT 'Tabela "t_historico_vendas" removida.';
END

IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_estoque' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_estoque_produtos;
    DROP TABLE dbo.t_estoque;
    PRINT 'Tabela "t_estoque" removida.';
END

IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_modelo' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_modelo;
    PRINT 'Tabela "t_modelo" removida.';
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

--APAGA A TABELA PAI (Base de todas as outras)
IF EXISTS (SELECT 1 FROM sys.tables WHERE name = 't_cliente' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    DROP TABLE dbo.t_cliente;
    PRINT 'Tabela "t_cliente" removida.';
END
