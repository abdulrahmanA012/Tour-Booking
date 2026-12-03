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


namespace Tour_Booking
{
    public partial class search : Form
    {
        public search()
        {
            InitializeComponent();
            Load += search_Load;
        }
        private void search_Load(object sender, EventArgs e)
        {
            FillCombo(comboBox1, "SourcePlace");
            FillCombo(comboBox2, "Destination");
        }

        private void FillCombo(ComboBox cmb, string column)
        {
            try
            {
                using SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                using SqlCommand cmd = new SqlCommand(
                    $"SELECT DISTINCT {column} FROM Programs ORDER BY {column}", con);
                con.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                cmb.Items.Clear();
                while (reader.Read())
                    cmb.Items.Add(reader.GetString(0));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message);
            }
        }

        private void search_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainform m1 = new mainform();
            m1.Show();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
           
          
            string sql = @" SELECT ProgramID, ProgramName, SourcePlace, Destination, DurationDays, Price
                            FROM Programs
                            WHERE (@From IS NULL OR SourcePlace = @From)
                              AND (@To   IS NULL OR Destination = @To)
                            ORDER BY ProgramID";

            try
            {
                using SqlDataAdapter adapter = new SqlDataAdapter(sql, DbHelper.ConnectionString);

                adapter.SelectCommand.Parameters.Add("@From", SqlDbType.NVarChar, 100).Value = comboBox1.SelectedIndex == -1 ? DBNull.Value : (object)comboBox1.Text;
                adapter.SelectCommand.Parameters.Add("@To", SqlDbType.NVarChar, 100).Value = comboBox2.SelectedIndex == -1 ? DBNull.Value : (object)comboBox2.Text;

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvsearch.Columns.Clear();            
                dgvsearch.AutoGenerateColumns = true;
                dgvsearch.DataSource = table;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message);
                return;
            }

            dgvsearch.Visible = true;
            btnback.Visible = true;
            dgvsearch.Location = new Point(0, 28);
            dgvsearch.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 80);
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

        }
    }
}
