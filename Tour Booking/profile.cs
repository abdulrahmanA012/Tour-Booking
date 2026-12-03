using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace Tour_Booking
{
    public partial class profile : Form
    {
        public profile()
        {
            InitializeComponent();
        }

        private void LoadProfile()
        {
            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("GetProfile", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Email", loginform.UserEmail);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtprofilefirstname.Text = reader["FirstName"].ToString();
                        txtprofilelastname.Text = reader["LastName"].ToString();
                        txtprofileemail.Text = reader["Email"].ToString();
                        txtprofileage.Text = reader["Age"].ToString();
                        txtprofilephone.Text = reader["PhoneNumber"].ToString();
                        txtprofilepassword.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void profile_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainform m = new mainform();
            m.Show();
        }



        private void profile_Load(object sender, EventArgs e)
        {
            LoadProfile();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtprofilefirstname.Text.Trim(),
                @"^[\p{L} ]{2,50}$"))
            {
                MessageBox.Show("Invalid first name");
                return;
            }

            if (!Regex.IsMatch(txtprofilelastname.Text.Trim(),
                @"^[\p{L} ]{2,50}$"))
            {
                MessageBox.Show("Invalid last name");
                return;
            }

            if (!int.TryParse(txtprofileage.Text, out int age) ||
                age < 1 || age > 120)
            {
                MessageBox.Show("Invalid age");
                return;
            }

            if (!Regex.IsMatch(txtprofilephone.Text.Trim(),
                @"^01[0125][0-9]{8}$"))
            {
                MessageBox.Show("Invalid phone number");
                return;
            }

            if (txtprofilepassword.Text != "" &&
                (txtprofilepassword.Text.Length < 8 ||
                 txtprofilepassword.Text.Length > 24 ||
                 string.IsNullOrWhiteSpace(txtprofilepassword.Text)))
            {
                MessageBox.Show("Password must be between 8 and 24 characters");
                return;
            }

            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("UpdateProfile", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Email", loginform.UserEmail);
                    cmd.Parameters.AddWithValue("@FirstName", txtprofilefirstname.Text.Trim());
                    cmd.Parameters.AddWithValue("@LastName", txtprofilelastname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@PhoneNumber", txtprofilephone.Text.Trim());

                    if (txtprofilepassword.Text == "")
                    {
                        cmd.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 255)
                            .Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@PasswordHash",
                            BCrypt.Net.BCrypt.HashPassword(txtprofilepassword.Text));
                    }

                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("User not found");
                        return;
                    }

                    MessageBox.Show("Profile updated successfully");

                    LoadProfile();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnreset_Click(object sender, EventArgs e)
        { 
            LoadProfile();
        }
    }
    


}
    

    

