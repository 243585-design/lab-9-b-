using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab_9_243585
{
    public partial class View : Form
    {
        string connectionString = @"Data Source=DESKTOP-ROLBV4\SQLEXPRESS;Initial Catalog=LibraryDB;Integrated Security=True;TrustServerCertificate=True;";
        DataTable dt; 

        public View()
        {
            InitializeComponent();
            LoadBooks();
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.AutoGenerateColumns = false;
        }

        private void LoadBooks()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Books";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (Convert.ToInt32(row.Cells["Quantity"].Value) < 5)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                }
                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.Automatic;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dt == null) return;

            string filter = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(filter))
            {
                dt.DefaultView.RowFilter = ""; // Show all rows if search box is empty
            }
            else
            {
                dt.DefaultView.RowFilter =
                    $"Convert(BookID, 'System.String') LIKE '%{filter}%' OR " +
                    $"Title LIKE '%{filter}%' OR " +
                    $"Author LIKE '%{filter}%' OR " +
                    $"Publisher LIKE '%{filter}%' OR " +
                    $"Category LIKE '%{filter}%' OR " +
                    $"ISBN LIKE '%{filter}%'";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            button1_Click(sender, e);
        }
    }
}
