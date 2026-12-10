using Microsoft.Data.SqlClient;

namespace Tour_Booking
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            #region test connection
            //try
            //{
            //    using SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
            //    con.Open();
            //    MessageBox.Show("Connection successful.");
            //}
            //catch (SqlException ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            #endregion

            Application.Run(new loginform());
        }
    }
}