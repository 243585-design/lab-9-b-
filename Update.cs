using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab_9_243585
{
    public partial class Update : Form
    {
        public Update()
        {
            InitializeComponent();
            comboBox1.Items.Add("Fiction");
            comboBox1.Items.Add("Non-Fiction");
            comboBox1.Items.Add("Science");
            comboBox1.Items.Add("History");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-ROLBV4\SQLEXPRESS;Initial Catalog=LibraryDB;Integrated Security=True;TrustServerCertificate=True;";

            if (string.IsNullOrWhiteSpace(textBox1.Text)) return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Category, Quantity, Price FROM Books WHERE BookID=@BookID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@BookID", textBox1.Text);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        comboBox1.SelectedItem = reader["Category"].ToString();
                        textBox2.Text = reader["Quantity"].ToString();
                        textBox3.Text = reader["Price"].ToString();
                    }
                    else
                    {
                        comboBox1.SelectedIndex = -1;
                        textBox2.Clear();
                        textBox3.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                comboBox1.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }
            int quantity;
            decimal price;

            if (!int.TryParse(textBox2.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Quantity must be a valid positive number.");
                return;
            }

            if (!decimal.TryParse(textBox3.Text, out price) || price < 0)
            {
                MessageBox.Show("Price must be a valid positive number.");
                return;
            }

            // Update book details in DB
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "UPDATE Books SET Category=@Category, Quantity=@Quantity, Price=@Price WHERE BookID=@BookID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Category", comboBox1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@BookID", textBox1.Text);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("Book details updated successfully!");
                    else
                        MessageBox.Show("BookID not found.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
    
