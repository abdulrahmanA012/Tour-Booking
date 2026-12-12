using Microsoft.Data.SqlClient;
using System.Data;

namespace Tour_Booking
{
    public partial class loginform : Form
    {
        public static string Username1 { get; set; }
        public static string Password1 { get; set; }


        public loginform()
        {
            InitializeComponent();

            Button btnsignup = new Button();
            btnsignup.Name = "btnsignup";
            btnsignup.Text = "Sign Up";
            btnsignup.Size = new Size(113, 44);
            btnsignup.Location = new Point(107, 337);
            btnsignup.BackColor = Color.Blue;
            btnsignup.Click += btnsignup_Click;
            btnsignup.UseVisualStyleBackColor = false;
            btnsignup.TabIndex = 6;
            grbsignup.Controls.Add(btnsignup);

            Button btnsignin = new Button();
            btnsignin.Name = "btnsignin";
            btnsignin.Text = "Sign In";
            btnsignin.Size = new Size(113, 44);
            btnsignin.Location = new Point(107, 337);
            btnsignin.BackColor = Color.Blue;
            btnsignin.Click += btnsignin_Click;
            btnsignin.UseVisualStyleBackColor = false;
            btnsignin.TabIndex = 6;
            grbsignin.Controls.Add(btnsignin);
        }



        private void btnopengroupboxsignin_Click(object sender, EventArgs e)
        {
            btnopengroupboxsignin.BackColor = Color.Blue;
            grbsignin.Visible = true;
            grbsignup.Visible = false;
            btnopengroupboxsignup.BackColor = Color.White;
        }

        private void btnopengroupboxsignup_Click(object sender, EventArgs e)
        {
            btnopengroupboxsignup.BackColor = Color.Blue;
            grbsignup.Visible = true;
            grbsignin.Visible = false;
            btnopengroupboxsignin.BackColor = Color.White;
        }

        private void btnsignup_Click(object sender, EventArgs e)
        {
          
            if (string.IsNullOrWhiteSpace(txtfristname.Text) ||
                string.IsNullOrWhiteSpace(txtlastname.Text) ||
                string.IsNullOrWhiteSpace(txtemale.Text) ||
                string.IsNullOrWhiteSpace(txtsignuppassword.Text))
            { MessageBox.Show("Fill name, email and password."); return; }

            int? age = null;
            if (!string.IsNullOrWhiteSpace(txtage.Text))
            {
                if (!int.TryParse(txtage.Text, out int a) || a < 10 || a > 120)
                { MessageBox.Show("Age must be between 10 and 120."); return; }
                age = a;
            }

            string sql = @"INSERT INTO Users (FirstName, LastName, Username, Email, Password, Phone, Age)
                         VALUES (@First, @Last, @Email, @Email, @Password, @Phone, @Age)";

            try
            {
                using SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                using SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@First", SqlDbType.NVarChar, 50).Value = txtfristname.Text.Trim();
                cmd.Parameters.Add("@Last", SqlDbType.NVarChar, 50).Value = txtlastname.Text.Trim();
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtemale.Text.Trim();
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 256).Value = txtsignuppassword.Text.Trim();
                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(txtphonenumber.Text) ? DBNull.Value : (object)txtphonenumber.Text.Trim();
                cmd.Parameters.Add("@Age", SqlDbType.Int).Value = (object?)age ?? DBNull.Value;

                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Account created. You can sign in now.");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("This email is already registered.");
                return;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message);
                return;
            }

            
            grbsignup.Visible = false;
            grbsignin.Visible = true;
            btnopengroupboxsignin.BackColor = Color.Blue;
            btnopengroupboxsignup.BackColor = Color.White;
        }
        

        private void btnsignin_Click(object sender, EventArgs e)
        {
            if (txtusername.Text == "" && txtpassword.Text == "")
            {
                MessageBox.Show("Please enter your username and password.");
                txtusername.Focus();
                return;
            }
            else if (txtusername.Text == "")
            {
                MessageBox.Show("Please enter your username.");
                txtusername.Focus();
                return;
            }
            else if (txtpassword.Text == "")
            {
                MessageBox.Show("Please enter your password.");
                txtpassword.Focus();
                return;
            }
            mainform m = new mainform();
            m.Show();
            this.Hide();
            string sql = "SELECT UserID, Role FROM Users WHERE Username = @U AND Password = @H";

            try
            {
                using SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                using SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = txtusername.Text.Trim();
                cmd.Parameters.Add("@H", SqlDbType.NVarChar, 256).Value =txtpassword.Text.Trim();  


                con.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("Wrong username or password.");
                    return;
                }
                Session.CurrentUserID = reader.GetInt32(0);
                Session.CurrentRole = reader.GetString(1);
            }
            catch (SqlException ex)
            {
                //MessageBox.Show("Database error:\n" + ex.Message);
                return;
            }

           
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            Username1 = txtusername.Text;
        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
            Password1 = txtpassword.Text;
        }
    }
}
