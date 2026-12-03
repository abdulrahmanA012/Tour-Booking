using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;
namespace Tour_Booking
{
    public partial class loginform : Form
    {
        public static string UserEmail = "";
        public static string Username1 { get; set; }
        public static string Password1 { get; set; }


        public loginform()
        {
            InitializeComponent();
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
            // Check empty fields
            if (txtfristname.Text.Trim() == "" ||
                txtlastname.Text.Trim() == "" ||
                txtemale.Text.Trim() == "" ||
                txtage.Text.Trim() == "" ||
                txtphonenumber.Text.Trim() == "" ||
                txtsignuppassword.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            // Check age
            if (!int.TryParse(txtage.Text, out int age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid age");
                return;
            }

            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("SignUp", con);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FirstName", txtfristname.Text.Trim());
                    cmd.Parameters.AddWithValue("@LastName", txtlastname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtemale.Text.Trim());
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@PhoneNumber", txtphonenumber.Text.Trim());

                    string hash = BCrypt.Net.BCrypt.HashPassword(txtsignuppassword.Text);

                    cmd.Parameters.AddWithValue("@PasswordHash", hash);

                    string result = Convert.ToString(cmd.ExecuteScalar()) ?? "";

                    MessageBox.Show(result);

                    if (result == "Sign up successful")
                    {
                        grbsignup.Visible = false;
                        grbsignin.Visible = true;
                        btnopengroupboxsignin.BackColor = Color.Blue;
                        btnopengroupboxsignup.BackColor = Color.White;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        

        private void btnsignin_Click(object sender, EventArgs e)
        { 
            // Check empty fields
            if (txtsigninemail.Text.Trim() == "" ||
                txtpassword.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            // Check email
            if (!Regex.IsMatch(txtsigninemail.Text.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email");
                txtsigninemail.Focus();
                return;
            }

            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("SignIn", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Email",
                        txtsigninemail.Text.Trim().ToLower());

                    string hash = cmd.ExecuteScalar() as string;

                    if (hash != null &&
                        BCrypt.Net.BCrypt.Verify(txtpassword.Text, hash))
                    {
                        UserEmail = txtsigninemail.Text.Trim().ToLower();


                        txtpassword.Clear();

                        mainform f = new mainform();
                        f.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Email or Password");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            Username1 = txtsigninemail.Text;
        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
            Password1 = txtpassword.Text;
        }


    }
}
