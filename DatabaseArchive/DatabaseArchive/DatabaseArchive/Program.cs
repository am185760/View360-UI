using System.Data;
using System.Data.SqlClient;

namespace DatabaseArchive
{
    internal class Program
    {
        static string CoreDBString = "data source=WPKMM185856-3O2\\SQLEXPRESS; initial catalog=Core; user id=mm185856; pwd=Bukc@09120912;";
        static string TrxDBString = "data source=WPKMM185856-3O2\\SQLEXPRESS; initial catalog=Trx; user id=mm185856; pwd=Bukc@09120912;";
        static string CashDBString = "data source=WPKMM185856-3O2\\SQLEXPRESS; initial catalog=Cash; user id=mm185856; pwd=Bukc@09120912;";
        static void Main(string[] args)
        {
            ArchiveCashDatabase();
            ArchiveTrxDatabase();

        }

        private static void ArchiveCashDatabase()
        {
            try
            {
                SqlConnection sqlCon = null;

                using (sqlCon = new SqlConnection(CoreDBString))
                {
                    sqlCon.Open();
                    SqlCommand sql_cmnd = new SqlCommand("ArchiveCashDatabase", sqlCon);
                    sql_cmnd.CommandType = CommandType.StoredProcedure;
                    sql_cmnd.ExecuteNonQuery();
                    sqlCon.Close();
                }
            }
            catch (Exception ex)
            {
            }
        }
        private static void ArchiveTrxDatabase()
        {
            try
            {
                SqlConnection sqlCon = null;

                using (sqlCon = new SqlConnection(sqlConString))
                {
                    sqlCon.Open();
                    SqlCommand sql_cmnd = new SqlCommand("ArchiveTrxDatabase", sqlCon);
                    sql_cmnd.CommandType = CommandType.StoredProcedure;
                    sql_cmnd.ExecuteNonQuery();
                    sqlCon.Close();
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}