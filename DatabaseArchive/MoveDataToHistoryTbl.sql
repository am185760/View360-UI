USE [Cash]
GO

/****** Object:  StoredProcedure [dbo].[MoveDataToHistory]    Script Date: 8/16/2023 4:42:53 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE procedure [dbo].[MoveDataToHistory]   
@date varchar(10)
as   
BEGIN  
DECLARE @SQL NVARCHAR(MAX)  
  
 ALTER TABLE parsed_transaction
    SWITCH PARTITION $PARTITION.partition_function_Range(@date)
    TO parsed_transaction_history PARTITION $PARTITION.partition_function_Range(@date);

 end
GO

