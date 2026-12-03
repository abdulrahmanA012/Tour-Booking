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
    public partial class search : Form
    {
        public search()
        {
            InitializeComponent();
        }

        private void LoadPlaces()
        {
            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    comboBox1.Items.Clear();
                    comboBox2.Items.Clear();

                    SqlCommand cmd = new SqlCommand("GetSourcePlaces", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        comboBox1.Items.Add(reader["SourcePlace"].ToString());
                    }

                    reader.Close();

                    cmd = new SqlCommand("GetDestinationPlaces", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        comboBox2.Items.Add(reader["DestinationPlace"].ToString());
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void search_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainform m1 = new mainform();
            m1.Show();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
         
            if (comboBox1.SelectedIndex == -1 ||
                comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Please select From and To");
                return;
            }

            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("SearchPrograms", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SourcePlace", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@DestinationPlace", comboBox2.Text);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No programs found");
                        return;
                    }

                    dgvsearch.DataSource = null;
                    dgvsearch.Columns.Clear();
                    dgvsearch.AutoGenerateColumns = true;
                    dgvsearch.DataSource = dt;

                    dgvsearch.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvsearch.Visible = true;
                    dgvsearch.BringToFront();

                    dgvsearch.Dock = DockStyle.Fill;
                    dgvsearch.Visible = true;
                    dgvsearch.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
        
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            dgvsearch.Visible = false;
            btnback.Visible = false;
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
        
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            dgvsearch.DataSource = null;
            dgvsearch.Visible = false;

            LoadPlaces();
        
        }

        private void search_Load(object sender, EventArgs e)
        {
            LoadPlaces();
            dgvsearch.Visible = false;
        }
    }
}
