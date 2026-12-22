USE [Core]
GO

/****** Object:  StoredProcedure [dbo].[ArchiveTrxDatabase]    Script Date: 8/16/2023 4:42:05 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE procedure [dbo].[ArchiveTrxDatabase]   

as   
begin
declare @Year Varchar(6);
declare @TrxDbName varchar(20);
declare @SqlScript varchar(max);

begin try
set @Year = (SELECT datepart(year,getdate())-1);

--- Archiving Tex Database
set @TrxDbName = 'Trx_'+@Year;

set @SqlScript = 'ALTER DATABASE Trx MODIFY NAME ='+ @TrxDbName;
 
exec(@SqlScript);
insert into archive_db_log values(@TrxDbName,getdate(),null,'Progress',null);
dbcc clonedatabase(@TrxDbName, Trx) with verify_clonedb;
alter database Trx set read_write;
update archive_db_log set archiving_end_time = GETDATE() , [status] = 'Completed' where archive_database_name = @TrxDbName;
end try
begin catch
update archive_db_log set archiving_end_time = GETDATE() , [status] = 'Failed' , failure_reason = ERROR_MESSAGE()  where archive_database_name = @TrxDbName;

end catch

end
GO

