CREATE OR ALTER PROCEDURE [dbo].[p_procedure_padrao]
(
	/*Parâmetros alternativos*/
	@id_procedure
   /*Parâmetros obrigatórios*/
    ,@cd_retorno				INT OUTPUT
    ,@nm_retorno				VARCHAR(MAX) OUTPUT

)
AS 
/*
		*Data:		01/09/2026
	    *Objetivo: Informar a finalidade da procedure
		
		DECLARE
			@cd_retorno		INT 
		   ,@nm_retorno		VARCHAR(255)
		   ,@nr_versao			VARCHAR(max)

EXEC dbo.p_procedure_teste
		
SELECT @cd_retorno cd_retorno, @nm_retorno nm_retorno
*/
SET NOCOUNT ON 

	BEGIN TRY

	/*
	=======================================
	Aqui deve conter o desenvolvimento da procedure
	=======================================
	*/

		SELECT @cd_retorno = 0
					   ,@nm_retorno = 'Processamento efetuado com sucesso!'

	END TRY 
	BEGIN CATCH 
		/*	TRATAMENTO DE ERRO	*/
		SELECT 
			@cd_retorno = CASE WHEN ISNULL(@cd_retorno, 0) < 1 THEN 1 ELSE @cd_retorno END,
			@nm_retorno = CASE WHEN OBJECT_NAME(@@PROCID) <> ISNULL(ERROR_PROCEDURE(), OBJECT_NAME(@@PROCID))
												THEN 'ERRO NA PROC: ' + ISNULL(CONVERT(VARCHAR(100), ERROR_PROCEDURE()), '') 
										ELSE ''
									END 
	END CATCH
