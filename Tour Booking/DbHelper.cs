using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tour_Booking
{
    internal static class DbHelper
    {
        public static readonly string ConnectionString = @"Server=localhost\SQLEXPRESS;Database=Tour_Booking;Integrated Security=True;TrustServerCertificate=True;";

    }
    internal static class Session
    {
        public static int CurrentUserID;
        public static string CurrentRole = "";
    }
}
