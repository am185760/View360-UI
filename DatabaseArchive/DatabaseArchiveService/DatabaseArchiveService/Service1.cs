using Microsoft.Win32;
using System;
using System.Data;
using System.Data.SqlClient;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Timers;

namespace DatabaseArchiveService
{
    public partial class Service1 : ServiceBase
    {
        Timer timer = new Timer();
        public string regKey = @"SOFTWARE\NCR\EV360";
        public Service1()
        {
            try
            {
                InitializeComponent();
                eventLog1 = new System.Diagnostics.EventLog();
                if (!System.Diagnostics.EventLog.SourceExists("DatabaseArchiveService"))
                {
                    System.Diagnostics.EventLog.CreateEventSource(
                        "DatabaseArchiveService", "");
                }
                eventLog1.Source = "DatabaseArchiveService";
            }catch (Exception ex)
            {
                eventLog1.WriteEntry(ex.Message);
            }
        }

        protected override async void OnStart(string[] args)
        {
            // WriteToFile("Service is started at " + DateTime.Now);
            eventLog1.WriteEntry("Starting Service");
            await ArchiveCashDatabase();
            await ArchiveTrxDatabase();
            timer.Elapsed += new ElapsedEventHandler(OnElapsedTime);
            timer.Interval = 90000; //number in milisecinds
            timer.Enabled = true;
        }

        private async void OnElapsedTime(object source, ElapsedEventArgs e)
        {
            timer.Stop();
            await ArchiveCashDatabase();
            await ArchiveTrxDatabase();
            timer.Start();
        }

        private async Task ArchiveCashDatabase()
        {
            try
            {

                string sqlConString = "data source=WPKMM185856-3O2\\SQLEXPRESS; initial catalog=Core; user id=mm185856; pwd=Bukc@09120912;";
                SqlConnection sqlCon = null;

                using (sqlCon = new SqlConnection(sqlConString))
                {
                    sqlCon.Open();
                    SqlCommand sql_cmnd = new SqlCommand("ArchiveCashDatabase", sqlCon);
                    sql_cmnd.CommandType = CommandType.StoredProcedure;
                    await sql_cmnd.ExecuteNonQueryAsync();
                    sqlCon.Close();
                }
            }
            catch(Exception ex)
            {
                eventLog1.WriteEntry(ex.Message);
            }
        }

        private async Task ArchiveTrxDatabase()
        {
            try
            {

                string sqlConString = "data source=WPKMM185856-3O2\\SQLEXPRESS; initial catalog=Core; user id=mm185856; pwd=Bukc@09120912;";
                SqlConnection sqlCon = null;

                using (sqlCon = new SqlConnection(sqlConString))
                {
                    sqlCon.Open();
                    SqlCommand sql_cmnd = new SqlCommand("ArchiveTrxDatabase", sqlCon);
                    sql_cmnd.CommandType = CommandType.StoredProcedure;
                    await sql_cmnd.ExecuteNonQueryAsync();
                    sqlCon.Close();
                }
            }
            catch (Exception ex)
            {
                eventLog1.WriteEntry(ex.Message);
            }
        }

        protected override void OnStop()
        {
            eventLog1.WriteEntry("Service Stoping");
        }
    }
}
