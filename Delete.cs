using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab_9_243585
{
    public partial class Delete : Form
    {
        string connectionString = @"Data Source=DESKTOP-ROLBV4\SQLEXPRESS;Initial Catalog=LibraryDB
;Integrated Security=True;TrustServerCertificate=True;";

        public Delete()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string bookID = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(bookID))
            {
                MessageBox.Show("Please enter a valid BookID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this book?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Books WHERE BookID = @BookID", con))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookID);
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Book deleted successfully!");
                    else
                        MessageBox.Show("Book not found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
