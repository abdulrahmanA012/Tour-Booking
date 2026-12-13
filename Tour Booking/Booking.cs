using Microsoft.Data.SqlClient;
using System.Data;

namespace Tour_Booking
{
    public partial class booking : Form
    {
        private DataTable tours = new();
        private DataTable schedules = new();

        public booking()
        {
            InitializeComponent();
            txtBookingID.ReadOnly = true;
            txtBookingID.Text = "(automatic)";
            cmbStatus.Enabled = false;                       // set automatically
            cmbSchedule.DropDownStyle = ComboBoxStyle.DropDownList;
            txtCustomerName.MaxLength = 100;
            txtEmail.MaxLength = 100;
            txtPhone.MaxLength = 20;

            Load += (s, e) => { LoadTours(); ShowStatus(); };
            cmbTour.SelectedIndexChanged += (s, e) => LoadSchedules();
            cmbSchedule.SelectedIndexChanged += (s, e) => LimitTravelers();
            numTravelers.ValueChanged += (s, e) => ShowTotal();
            rdoCash.CheckedChanged += (s, e) => ShowStatus();
        }

        private void LoadTours()
        {
            try
            {
                using var adapter = new SqlDataAdapter("SELECT ProgramID, ProgramName, Price FROM Programs ORDER BY ProgramName", DbHelper.ConnectionString);
                tours = new DataTable();
                adapter.Fill(tours);
            }
            catch (SqlException ex) { MessageBox.Show("Database error:\n" + ex.Message); return; }

            cmbTour.DataSource = null;
            cmbTour.Items.Clear();
            cmbTour.DisplayMember = "ProgramName";
            cmbTour.ValueMember = "ProgramID";
            cmbTour.DataSource = tours;
            cmbTour.SelectedIndex = -1;
        }

        private void LoadSchedules()
        {
            cmbSchedule.DataSource = null;
            cmbSchedule.Items.Clear();
            ShowTotal();
            if (cmbTour.SelectedIndex == -1) return;
            try
            {
                using var adapter = new SqlDataAdapter(@"SELECT ScheduleID, AvailableSeats,
                        CONVERT(varchar(10), StartDate, 103) + ' - ' + CONVERT(varchar(10), EndDate, 103)
                        + '  (' + CAST(AvailableSeats AS varchar(10)) + ' seats)' AS Label
                    FROM Schedules
                    WHERE ProgramID = @P AND AvailableSeats > 0 AND StartDate >= CAST(GETDATE() AS date)
                    ORDER BY StartDate", DbHelper.ConnectionString);
                adapter.SelectCommand.Parameters.Add("@P", SqlDbType.Int).Value = (int)cmbTour.SelectedValue!;
                schedules = new DataTable();
                adapter.Fill(schedules);
            }
            catch (SqlException ex) { MessageBox.Show("Database error:\n" + ex.Message); return; }

            if (schedules.Rows.Count == 0) { MessageBox.Show("This tour has no upcoming dates with free seats."); return; }
            cmbSchedule.DisplayMember = "Label";
            cmbSchedule.ValueMember = "ScheduleID";
            cmbSchedule.DataSource = schedules;
            cmbSchedule.SelectedIndex = -1;
        }

        private void LimitTravelers()
        {
            if (cmbSchedule.SelectedIndex != -1)
                numTravelers.Maximum = Math.Min(50, Math.Max(1, (int)((DataRowView)cmbSchedule.SelectedItem!)["AvailableSeats"]));
            ShowTotal();
        }

        private void ShowTotal()
        {
            if (cmbTour.SelectedIndex == -1) { txtTotalPrice.Clear(); return; }
            decimal price = Convert.ToDecimal(((DataRowView)cmbTour.SelectedItem!)["Price"]);
            txtTotalPrice.Text = (price * numTravelers.Value).ToString("0.00");
        }

        private void ShowStatus() => cmbStatus.SelectedItem = rdoCash.Checked ? "Pending" : "Confirmed";

        private void booking_FormClosed(object sender, FormClosedEventArgs e)
        {
            mainform m3 = new mainform();
            m3.Show();
        }

        private void btnAddBooking_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text)) { Warn("Enter the customer name.", txtCustomerName); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains('@')) { Warn("Enter a valid email.", txtEmail); return; }
            if (string.IsNullOrWhiteSpace(txtPhone.Text)) { Warn("Enter the phone number.", txtPhone); return; }
            if (cmbTour.SelectedIndex == -1) { Warn("Select a tour.", cmbTour); return; }
            if (cmbSchedule.SelectedIndex == -1) { Warn("Select a schedule.", cmbSchedule); return; }

            var request = new BookingRequest(
                (int)cmbSchedule.SelectedValue!, txtCustomerName.Text.Trim(), txtEmail.Text.Trim(), txtPhone.Text.Trim(),
                (int)numTravelers.Value, decimal.Parse(txtTotalPrice.Text), rdoCash.Checked ? "Cash" : "Credit Card");

            if (!rdoCash.Checked)
            {
                // Card: the booking is saved after the payment is confirmed
                new payment(request, this).Show();
                this.Hide();
                return;
            }

            try
            {
                int id = BookingService.Save(request, null);
                MessageBox.Show($"Booking #{id} saved. Please pay in cash on delivery/receipt.");
                this.Close();   // back to the main form
            }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); LoadSchedules(); }
            catch (SqlException ex) { MessageBox.Show("Database error:\n" + ex.Message); }
        }

        private static void Warn(string message, Control field)
        {
            MessageBox.Show(message);
            field.Focus();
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
            txtCustomerName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtTotalPrice.Clear();
            cmbSchedule.SelectedIndex = -1;
            cmbTour.SelectedIndex = -1;
            numTravelers.Value = 1;
        }
    }
}
