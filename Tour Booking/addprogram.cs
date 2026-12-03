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
    public partial class addprogram : Form
    {
        public addprogram()
        {
            InitializeComponent();
        }

        private void ClearFields()
        {
            txtprogramName.Clear();
            lbladdfrom.Clear();
            txtaddto.Clear();
            txtaddprice.Clear();

            nudnumofseats.Value = 1;

            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today;
        }

        private void addprogram_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainform m4 = new mainform();
            m4.Show();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {


            // Check program number
            if (!int.TryParse(txtprogramName.Text, out int number)
                || number <= 0)
            {
                MessageBox.Show("Invalid program number");
                return;
            }

            // Check From
            if (!Regex.IsMatch(lbladdfrom.Text.Trim(),
                @"^[\p{L} ]{2,100}$"))
            {
                MessageBox.Show("Invalid source place");
                return;
            }

            // Check To
            if (!Regex.IsMatch(txtaddto.Text.Trim(),
                @"^[\p{L} ]{2,100}$"))
            {
                MessageBox.Show("Invalid destination place");
                return;
            }

            // Check different places
            if (lbladdfrom.Text.Trim().ToLower() ==
                txtaddto.Text.Trim().ToLower())
            {
                MessageBox.Show("From and To must be different");
                return;
            }

            // Check seats
            if (nudnumofseats.Value <= 0)
            {
                MessageBox.Show("Invalid number of seats");
                return;
            }

            // Check price
            if (!decimal.TryParse(txtaddprice.Text, out decimal price)
                || price <= 0 || price > 99999999.99m)
            {
                MessageBox.Show("Invalid price");
                return;
            }

            // Check dates
            if (dtpStart.Value.Date < DateTime.Today ||
                dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("Invalid program dates");
                return;
            }

            // Save program
            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("AddProgram", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProgramNumber", number);
                    cmd.Parameters.AddWithValue("@SourcePlace", lbladdfrom.Text.Trim());
                    cmd.Parameters.AddWithValue("@DestinationPlace", txtaddto.Text.Trim());
                    cmd.Parameters.AddWithValue("@NumberOfSeats", (int)nudnumofseats.Value);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@StartDate", dtpStart.Value.Date);
                    cmd.Parameters.AddWithValue("@EndDate", dtpEnd.Value.Date);

                    string result = Convert.ToString(cmd.ExecuteScalar()) ?? "";

                    MessageBox.Show(result);

                    if (result == "Program added successfully")
                    {
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        

        private void txtprogramName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void lbladdfrom_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsLetter(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtaddto_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsLetter(e.KeyChar) &&
                !char.IsControl(e.KeyChar) )
            {
                e.Handled = true;
            }

        }

        private void txtaddprice_KeyPress(object sender, KeyPressEventArgs e)
        {
         
            char separator = System.Globalization.CultureInfo
                .CurrentCulture.NumberFormat.NumberDecimalSeparator[0];

            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar) &&
                e.KeyChar != separator)
            {
                e.Handled = true;
            }

            if (e.KeyChar == separator &&
                txtaddprice.Text.Contains(separator))
            {
                e.Handled = true;
            }
        }
    }
    



}
