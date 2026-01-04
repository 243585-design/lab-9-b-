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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab_9_243585
{
    public partial class Add : Form
    {

        string connectionString = @"Data Source=DESKTOP-ROLBV4\SQLEXPRESS;Initial Catalog=LibraryDB;Integrated Security=True;TrustServerCertificate=True;";


        public Add()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Fiction");
            comboBox1.Items.Add("Non-Fiction");
            comboBox1.Items.Add("Science");
            comboBox1.Items.Add("History");
            comboBox1.Items.Add("Mathematics");
        }



        private void ClearForm()
        {
            textBox2.Clear();
            textBox3.Clear();
            textBox8.Clear();
            comboBox1.SelectedIndex = -1;
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            dateTimePicker1.Value = DateTime.Now;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) ||
  string.IsNullOrWhiteSpace(textBox3.Text) ||
  string.IsNullOrWhiteSpace(textBox7.Text))
            {
                MessageBox.Show("Title, Author and Rack No are required.");
                return;
            }


            if (!int.TryParse(textBox5.Text.Trim(), out int quantity))
            {
                MessageBox.Show("Quantity must be a number.");
                return;
            }

            if (!decimal.TryParse(textBox6.Text.Trim(), out decimal price))
            {
                price = 0;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO Books 
                               (Title, Author, Publisher, Category, ISBN, Quantity, Price, RackNo, DateAdded)
                               VALUES
                               (@Title, @Author, @Publisher, @Category, @ISBN, @Quantity, @Price, @RackNo, @DateAdded)";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Title", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@Author", textBox3.Text.Trim());
                cmd.Parameters.AddWithValue("@Publisher", textBox8.Text.Trim());
                cmd.Parameters.AddWithValue("@Category", comboBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@ISBN", textBox4.Text.Trim());
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@RackNo", textBox7.Text.Trim());
                cmd.Parameters.AddWithValue("@DateAdded", dateTimePicker1.Value.Date);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Book added successfully!");
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }

}
