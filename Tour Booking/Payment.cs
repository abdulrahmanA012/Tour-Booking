using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace Tour_Booking
{
    public partial class payment : Form
    {
        private readonly BookingRequest? request;
        private readonly booking? owner;
        private bool completed;

        public payment()
        {
            InitializeComponent();
        }

        // Opened by the Booking page when the customer pays by card
        internal payment(BookingRequest request, booking owner) : this()
        {
            this.request = request;
            this.owner = owner;
            string[] name = request.CustomerName.Split(' ', 2);
            txtFirst.Text = name[0];
            txtLast.Text = name.Length > 1 ? name[1] : "";
            txtEmail.Text = request.Email;
            txtPhone.Text = request.Phone;
            txtAmount.Text = request.Total.ToString("0.00");
            foreach (var box in new[] { txtFirst, txtLast, txtEmail, txtPhone, txtAmount }) box.ReadOnly = true;
        }

        private void payment_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (completed) return;                       // booking page was already closed
            if (owner != null) owner.Show();             // paying was cancelled: go back to the same booking
            else new booking().Show();
        }

        private void txtCardNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (request == null) { MessageBox.Show("Open this page from the Booking page."); return; }

            string digits = Regex.Replace(txtCardNumber.Text, @"[\s-]", "");
            var expiry = Regex.Match(txtExpiry.Text, @"^\s*(0[1-9]|1[0-2])\s*/\s*(\d{2})\s*$");
            if (string.IsNullOrWhiteSpace(txtStreet1.Text)) { Warn("Enter the street.", txtStreet1); return; }
            if (string.IsNullOrWhiteSpace(txtCity.Text)) { Warn("Enter the city.", txtCity); return; }
            if (string.IsNullOrWhiteSpace(txtPostal.Text)) { Warn("Enter the postal code.", txtPostal); return; }
            if (!Regex.IsMatch(digits, @"^\d{16}$")) { Warn("Card number must be 16 digits.", txtCardNumber); return; }
            if (!expiry.Success) { Warn("Expiry must look like 08 / 29.", txtExpiry); return; }
            var lastDay = new DateTime(2000 + int.Parse(expiry.Groups[2].Value), int.Parse(expiry.Groups[1].Value), 1).AddMonths(1);
            if (lastDay <= DateTime.Today) { Warn("This card has expired.", txtExpiry); return; }
            if (!Regex.IsMatch(txtCVV.Text, @"^\d{3,4}$")) { Warn("CVV must be 3 or 4 digits.", txtCVV); return; }

            string title = txtCardTitle.Text.Trim();
            var card = new CardPayment(digits[^4..], title == "" || title.StartsWith("e.g.") ? null : title,
                                       txtStreet1.Text.Trim(), txtCity.Text.Trim(), txtPostal.Text.Trim());
            try
            {
                int id = BookingService.Save(request, card);
                MessageBox.Show($"Payment successful. Booking #{id} is confirmed.");
                completed = true;
                owner?.Close();     // opens the main form
                Close();
            }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (SqlException ex) { MessageBox.Show("Database error:\n" + ex.Message); }
        }

        private static void Warn(string message, Control field)
        {
            MessageBox.Show(message);
            field.Focus();
        }
    }
}
