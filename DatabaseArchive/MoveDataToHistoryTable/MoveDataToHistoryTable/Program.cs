using System.Data;
using System.Data.SqlClient;

namespace MoveDataToHistoryTable
{
    internal class Program
    {
        static string sqlConString = "data source=WPKMM185856-3O2\\SQLEXPRESS; initial catalog=Cash; user id=mm185856; pwd=Bukc@09120912;";
        static void Main(string[] args)
        {
            MoveDataToHistoryTables();
        }

        private static void MoveDataToHistoryTables()
        {
            try
            {
                SqlConnection sqlCon = null;
                string date = DateTime.Now.ToString("yyyyMM")+"01";

                using (sqlCon = new SqlConnection(sqlConString))
                {
                    sqlCon.Open();
                    SqlCommand sql_cmnd = new SqlCommand("MoveDataToHistory", sqlCon);
                    sql_cmnd.CommandType = CommandType.StoredProcedure;
                    sql_cmnd.Parameters.AddWithValue("@date", SqlDbType.VarChar).Value = "20201201";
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