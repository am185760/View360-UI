USE [Core]
GO

/****** Object:  StoredProcedure [dbo].[ArchiveCashDatabase]    Script Date: 8/16/2023 4:41:49 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create procedure [dbo].[ArchiveCashDatabase]   

as   
begin
declare @Year Varchar(6);
declare @CashDbName varchar(20);
declare @TrxDbName varchar(20);
declare @SqlScript varchar(max);


begin try
set @Year = (SELECT datepart(year,getdate())-1);

---- Archiving Cash Database

set @CashDbName = 'Cash_'+@Year;

set @SqlScript = 'ALTER DATABASE Cash MODIFY NAME ='+ @CashDbName;
 
exec(@SqlScript);
insert into archive_db_log values(@CashDbName,getdate(),null,'Progress',null);
dbcc clonedatabase(@CashDbName, Cash) with verify_clonedb;
alter database Cash set read_write;
update archive_db_log set archiving_end_time = GETDATE() , [status] = 'Completed' where archive_database_name = @CashDbName;
end try
begin catch
update archive_db_log set archiving_end_time = GETDATE() , [status] = 'Failed' , failure_reason = ERROR_MESSAGE()  where archive_database_name = @CashDbName;

end catch

end
GO

