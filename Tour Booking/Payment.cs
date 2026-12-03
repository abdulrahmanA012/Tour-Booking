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
    public partial class payment : Form
    {
        public payment()
        {
            InitializeComponent();
        }
        public int ProgramNumber;
        public int NumberOfTravelers;
        public decimal TotalPrice;
        private void LoadCustomer()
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
                        txtFirst.Text = reader["FirstName"].ToString();
                        txtLast.Text = reader["LastName"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtPhone.Text = reader["PhoneNumber"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void payment_FormClosed(object sender, FormClosedEventArgs e)
        {
            booking b1 = new booking();
            b1.Show();
        }

        private void txtCardNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {

        }

        private void payment_Load(object sender, EventArgs e)
        {
            LoadCustomer();

            txtAmount.Text = TotalPrice.ToString("F2");
        }
    }
}
