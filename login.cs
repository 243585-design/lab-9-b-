using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace lab_9_243585
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        string connectionString =
            @"Data Source=DESKTOP-ROLBV4\SQLEXPRESS;
              Initial Catalog=LibraryDB;
              Integrated Security=True;
              TrustServerCertificate=True;";

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@u", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", textBox2.Text.Trim());

                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count == 1)
                    {
                        MessageBox.Show("Login Successful",
                                     "Welcome",
                                     MessageBoxButtons.OK,
                                     MessageBoxIcon.Information);
                        Dashboard db = new Dashboard();
                        db.Show();
                        this.Hide();   
  
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password",
                                        "Login Failed",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
