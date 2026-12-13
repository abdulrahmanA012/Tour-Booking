using Microsoft.Data.SqlClient;
using System.Data;

namespace Tour_Booking
{
    internal sealed record BookingRequest(int ScheduleId, string CustomerName, string Email, string Phone,
                                          int Travelers, decimal Total, string PaymentMethod);

    // Only the last 4 digits of a card are ever saved. CVV and expiry are never stored.
    internal sealed record CardPayment(string Last4, string? CardTitle, string Street, string City, string Postal);

    internal static class BookingService
    {
        // One transaction: take the seats, save the booking, save the payment, write the log.
        // Returns the new BookingID. Throws InvalidOperationException if there are not enough seats.
        public static int Save(BookingRequest r, CardPayment? card)
        {
            string status = card == null ? "Pending" : "Confirmed";   // cash = pending, card = confirmed
            using var con = new SqlConnection(DbHelper.ConnectionString);
            con.Open();
            using var tx = con.BeginTransaction();
            try
            {
                using (var seats = new SqlCommand(@"UPDATE Schedules SET AvailableSeats = AvailableSeats - @N
                                                    WHERE ScheduleID = @S AND AvailableSeats >= @N", con, tx))
                {
                    seats.Parameters.Add("@N", SqlDbType.Int).Value = r.Travelers;
                    seats.Parameters.Add("@S", SqlDbType.Int).Value = r.ScheduleId;
                    if (seats.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Not enough seats left for this schedule.");
                }

                int id;
                using (var cmd = new SqlCommand(@"INSERT INTO Bookings (UserID, ScheduleID, CustomerName, Email, Phone, Travelers, TotalPrice, Status, PaymentMethod)
                                                  OUTPUT INSERTED.BookingID
                                                  VALUES (@U, @S, @Name, @Email, @Phone, @N, @T, @Status, @PM)", con, tx))
                {
                    cmd.Parameters.Add("@U", SqlDbType.Int).Value = Session.CurrentUserID;
                    cmd.Parameters.Add("@S", SqlDbType.Int).Value = r.ScheduleId;
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = r.CustomerName;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = r.Email;
                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = r.Phone;
                    cmd.Parameters.Add("@N", SqlDbType.Int).Value = r.Travelers;
                    cmd.Parameters.Add("@T", SqlDbType.Decimal).Value = r.Total;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = status;
                    cmd.Parameters.Add("@PM", SqlDbType.NVarChar, 20).Value = r.PaymentMethod;
                    id = (int)cmd.ExecuteScalar()!;
                }

                if (card != null)
                    using (var pay = new SqlCommand(@"INSERT INTO Payments (BookingID, Amount, CardNum, CardTitle, Street, City, PostalCode)
                                                      VALUES (@B, @A, @Card, @Title, @Street, @City, @Postal)", con, tx))
                    {
                        pay.Parameters.Add("@B", SqlDbType.Int).Value = id;
                        pay.Parameters.Add("@A", SqlDbType.Decimal).Value = r.Total;
                        pay.Parameters.Add("@Card", SqlDbType.Char, 12).Value = card.Last4;
                        pay.Parameters.Add("@Title", SqlDbType.NVarChar, 50).Value = (object?)card.CardTitle ?? DBNull.Value;
                        pay.Parameters.Add("@Street", SqlDbType.NVarChar, 150).Value = card.Street;
                        pay.Parameters.Add("@City", SqlDbType.NVarChar, 50).Value = card.City;
                        pay.Parameters.Add("@Postal", SqlDbType.NVarChar, 15).Value = card.Postal;
                        pay.ExecuteNonQuery();
                    }

                using (var log = new SqlCommand("INSERT INTO AuditLog (ActionText) VALUES (@T)", con, tx))
                {
                    log.Parameters.Add("@T", SqlDbType.NVarChar, 200).Value = $"Booking {id} ({r.PaymentMethod}, {status}) by user {Session.CurrentUserID}";
                    log.ExecuteNonQuery();
                }

                tx.Commit();
                return id;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
