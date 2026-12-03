using Microsoft.Data.SqlClient;
using System.Data;
using Tour_Booking;

class Database
{
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(
            @"Server=abdulrahman\SQLEXPRESS;
              Database=TourBooking;
              Integrated Security=True;
              TrustServerCertificate=True;");
    }
}
