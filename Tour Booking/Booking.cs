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

namespace Tour_Booking
{
    public partial class booking : Form
    {
        public booking()
        {
            InitializeComponent();
        }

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
                        txtCustomerName.Text =
                            reader["FirstName"].ToString() + " " +
                            reader["LastName"].ToString();

                        txtPhone.Text = reader["PhoneNumber"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadTours()
        {
            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("GetAvailablePrograms", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader reader = cmd.ExecuteReader();

                    cmbTour.Items.Clear();

                    while (reader.Read())
                    {
                        cmbTour.Items.Add(reader["ProgramNumber"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CalculateTotal()
        {
            if (cmbTour.SelectedIndex == -1)
            {
                txtTotalPrice.Clear();
                return;
            }

            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("CalculatePrice", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProgramNumber",
                        int.Parse(cmbTour.Text));

                    cmd.Parameters.AddWithValue("@NumberOfTravelers",
                        (int)numTravelers.Value);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        txtTotalPrice.Text =
                            Convert.ToDecimal(result).ToString("F2");
                    }
                    else
                    {
                        txtTotalPrice.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void booking_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainform m3 = new mainform();
            m3.Show();
        }

        private void btnAddBooking_Click(object sender, EventArgs e)
        {
          
            if (cmbTour.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a flight");
                return;
            }

            if (rdoCard.Checked)
            {
                if (!decimal.TryParse(txtTotalPrice.Text, out decimal total)
                    || total <= 0)
                {
                    MessageBox.Show("Invalid total price");
                    return;
                }

                payment p = new payment();

                p.ProgramNumber = int.Parse(cmbTour.Text);
                p.NumberOfTravelers = (int)numTravelers.Value;
                p.TotalPrice = total;

                if (p.ShowDialog() == DialogResult.OK)
                {
                    LoadTours();
                    numTravelers.Value = 1;
                    txtTotalPrice.Clear();
                }

                p.Dispose();
                return;
            }

            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("BookNow", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", loginform.UserEmail);
                    cmd.Parameters.AddWithValue("@ProgramNumber", int.Parse(cmbTour.Text));
                    cmd.Parameters.AddWithValue("@NumberOfTravelers", (int)numTravelers.Value);
                    cmd.Parameters.AddWithValue("@PaymentMethod", "Cash");

                    string result = Convert.ToString(cmd.ExecuteScalar()) ?? "";

                    MessageBox.Show(result);

                    if (result == "Booking successful")
                    {
                        LoadTours();

                        numTravelers.Value = 1;
                        txtTotalPrice.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBackBookings_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClearBooking_Click(object sender, EventArgs e)
        {

         
            cmbTour.SelectedIndex = -1;
            numTravelers.Value = 1;
            txtTotalPrice.Clear();
            rdoCash.Checked = true;

            LoadTours();
        }

        

        private void booking_Load(object sender, EventArgs e)
        {
            LoadCustomer();
            LoadTours();
        }

        private void cmbTour_SelectedIndexChanged(object sender, EventArgs e)
        {

            CalculateTotal();
        }

        private void numTravelers_ValueChanged(object sender, EventArgs e)
        { 
            CalculateTotal();
        }
    
    }
}
