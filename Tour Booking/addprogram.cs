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
    public partial class addprogram : Form
    {
        public addprogram()
        {
            InitializeComponent();
        }

        private void addprogram_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainform m4 = new mainform();
            m4.Show();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            lblDestination.Clear();
            txtRating.Clear();
            txtNotes.Clear();
            txtDescription.Clear();
            cmbCategory.SelectedIndex = -1;
            nudDuration.Value = 0;
            nudMaxParticipants.Value = 1;
            txtName.Focus();
            //pbTour.Image = null;
            //imagePath = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Enter program name");
            //    return;
            //}

            //if (cmbCategory.SelectedIndex == -1)
            //{
            //    MessageBox.Show("Select category");
            //    return;
            //}

            //MessageBox.Show("Program added");

            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("Enter program name"); return; }

            if (cmbCategory.SelectedIndex == -1)
            { MessageBox.Show("Select category"); return; }

            if (string.IsNullOrWhiteSpace(txtSource.Text) ||
                string.IsNullOrWhiteSpace(lblDestination.Text))
            { MessageBox.Show("Enter source and destination"); return; }

            if (!decimal.TryParse(txtRating.Text, out decimal rating) || rating < 1 || rating > 10)
            { MessageBox.Show("Rating must be between 1 and 10"); return; }

            string sql = @"INSERT INTO Programs (ProgramName, CategoryID, SourcePlace, Destination, Description, DurationDays, MaxParticipants, Rating, Price, Notes)
                          VALUES (@Name, (SELECT CategoryID FROM Categories WHERE CategoryName = @Category),
                         @Source, @Dest, @Desc, @Days, @Max, @Rating, @Price, @Notes)";

            try
            {
                using SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();
                using SqlTransaction tx = con.BeginTransaction();

                try
                {
                    // 1) البرنامج (بيرجّع الـ ID الجديد)
                    int programId;
                    using (SqlCommand cmd1 = new SqlCommand(@" INSERT INTO Programs (ProgramName, CategoryID, SourcePlace, Destination, Description,
                                                             DurationDays, MaxParticipants, Rating, Price, Notes)
                                                            OUTPUT INSERTED.ProgramID
                                                            VALUES (@Name,(SELECT CategoryID FROM Categories WHERE CategoryName = @Category),
                                                             @Source, @Dest, @Desc, @Days, @Max, @Rating, @Price, @Notes)", con, tx))
                    {
                        cmd1.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = txtName.Text.Trim();
                        cmd1.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = cmbCategory.Text;
                        cmd1.Parameters.Add("@Source", SqlDbType.NVarChar, 100).Value = txtSource.Text.Trim();
                        cmd1.Parameters.Add("@Dest", SqlDbType.NVarChar, 100).Value = lblDestination.Text.Trim();
                        cmd1.Parameters.Add("@Desc", SqlDbType.NVarChar, 500).Value = txtDescription.Text;
                        cmd1.Parameters.Add("@Days", SqlDbType.Int).Value = (int)nudDuration.Value;
                        cmd1.Parameters.Add("@Max", SqlDbType.Int).Value = (int)nudMaxParticipants.Value;
                        cmd1.Parameters.Add("@Rating", SqlDbType.Decimal).Value = rating;
                        cmd1.Parameters.Add("@Price", SqlDbType.Decimal).Value = nudPrice.Value;
                        cmd1.Parameters.Add("@Notes", SqlDbType.NVarChar, 300).Value = txtNotes.Text;
                        programId = (int)cmd1.ExecuteScalar()!;
                    }

                   
                    using (SqlCommand cmd2 = new SqlCommand(@"
                INSERT INTO Schedules (ProgramID, StartDate, EndDate, AvailableSeats)
                VALUES (@PID, @Start, @End, @Seats)", con, tx))
                    {
                        cmd2.Parameters.Add("@PID", SqlDbType.Int).Value = programId;
                        cmd2.Parameters.Add("@Start", SqlDbType.Date).Value = dtpStart.Value.Date;
                        cmd2.Parameters.Add("@End", SqlDbType.Date).Value = dtpEnd.Value.Date;
                        cmd2.Parameters.Add("@Seats", SqlDbType.Int).Value = (int)nudMaxParticipants.Value;
                        cmd2.ExecuteNonQuery();
                    }

                   
                    using (SqlCommand cmd3 = new SqlCommand(
                        "INSERT INTO AuditLog (ActionText) VALUES (@Text)", con, tx))
                    {
                        cmd3.Parameters.Add("@Text", SqlDbType.NVarChar, 200).Value =
                            "Program added: " + txtName.Text.Trim();
                        cmd3.ExecuteNonQuery();
                    }

                    tx.Commit();
                    MessageBox.Show("Program added .");
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    MessageBox.Show("Transaction rolled back:\n" + ex.Message);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message);
            }
        }
    }

        //private string imagePath = "";
        //private void btnBrowse_Click(object sender, EventArgs e)
        //{
        //    OpenFileDialog dlg = new OpenFileDialog();
        //    dlg.Title = "Select tour image";
        //    dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

        //    if (dlg.ShowDialog() == DialogResult.OK)
        //    {
        //        try
        //        {
        //            //pbTour.Image = Image.FromFile(dlg.FileName);
        //            //pbTour.SizeMode = PictureBoxSizeMode.Zoom;
        //            imagePath = dlg.FileName;
        //        }
        //        catch
        //        {
        //            MessageBox.Show("Select a valid image file.");
        //        }
         
    
      
}   
    
    

