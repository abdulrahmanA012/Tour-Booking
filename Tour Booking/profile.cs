using Microsoft.Data.SqlClient;
using System.Data;

namespace Tour_Booking
{
    public partial class profile : Form
    {
        public profile()
        {
            InitializeComponent();
            txtprofilepassword.UseSystemPasswordChar = true;
            Load += (s, e) => LoadUser();
            btnupdate.Click += btnupdate_Click;
        }

        private void LoadUser()
        {
            try
            {
                using var con = new SqlConnection(DbHelper.ConnectionString);
                using var cmd = new SqlCommand("SELECT FirstName, LastName, Email, Phone, Age FROM Users WHERE UserID = @U", con);
                cmd.Parameters.Add("@U", SqlDbType.Int).Value = Session.CurrentUserID;
                con.Open();
                using var r = cmd.ExecuteReader();
                if (!r.Read()) { MessageBox.Show("User not found."); return; }
                txtprofilefirstname.Text = r.GetString(0);
                txtprofilelastname.Text = r.GetString(1);
                txtprofileemail.Text = r.GetString(2);
                txtprofilephone.Text = r.IsDBNull(3) ? "" : r.GetString(3);
                txtprofileage.Text = r.IsDBNull(4) ? "" : r.GetInt32(4).ToString();
                txtprofilepassword.Clear();   // the saved password is never shown
            }
            catch (SqlException ex) { MessageBox.Show("Database error:\n" + ex.Message); }
        }

        private void btnupdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtprofilefirstname.Text) || string.IsNullOrWhiteSpace(txtprofilelastname.Text) ||
                string.IsNullOrWhiteSpace(txtprofileemail.Text) || !txtprofileemail.Text.Contains('@'))
            { MessageBox.Show("Fill first name, last name and a valid email."); return; }

            int? age = null;
            if (!string.IsNullOrWhiteSpace(txtprofileage.Text))
            {
                if (!int.TryParse(txtprofileage.Text, out int a) || a < 10 || a > 120)
                { MessageBox.Show("Age must be between 10 and 120."); return; }
                age = a;
            }

            // Password is only changed when something is typed in the box
            string sql = @"UPDATE Users SET FirstName = @First, LastName = @Last, Email = @Email, Phone = @Phone, Age = @Age,
                                  Password = CASE WHEN @Pass = '' THEN Password ELSE @Pass END
                           WHERE UserID = @U";
            try
            {
                using var con = new SqlConnection(DbHelper.ConnectionString);
                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@First", SqlDbType.NVarChar, 50).Value = txtprofilefirstname.Text.Trim();
                cmd.Parameters.Add("@Last", SqlDbType.NVarChar, 50).Value = txtprofilelastname.Text.Trim();
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtprofileemail.Text.Trim();
                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(txtprofilephone.Text) ? DBNull.Value : txtprofilephone.Text.Trim();
                cmd.Parameters.Add("@Age", SqlDbType.Int).Value = (object?)age ?? DBNull.Value;
                cmd.Parameters.Add("@Pass", SqlDbType.NVarChar, 256).Value = txtprofilepassword.Text.Trim();
                cmd.Parameters.Add("@U", SqlDbType.Int).Value = Session.CurrentUserID;
                con.Open();
                cmd.ExecuteNonQuery();
                txtprofilepassword.Clear();
                MessageBox.Show("Profile updated.");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("This email is already used by another account."); }
            catch (SqlException ex) { MessageBox.Show("Database error:\n" + ex.Message); }
        }

        private void profile_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainform m = new mainform();
            m.Show();
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtprofilefirstname.Clear();
            txtprofilelastname.Clear();
            txtprofileemail.Clear();
            txtprofilepassword.Clear();
            txtprofilephone.Clear();
            txtprofileage.Clear();
            txtprofilefirstname.Focus();
        }
    }
}
