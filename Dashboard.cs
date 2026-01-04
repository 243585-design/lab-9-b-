using System;
using System.Windows.Forms;

namespace lab_9_243585
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void addBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Add addBookForm = new Add();
            addBookForm.Show();

        }

        private void viewBookToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            View viewBookForm = new View();
            viewBookForm.Show();
        }

        private void updateBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Update updateBookForm = new Update();
            updateBookForm.Show();
        }

        private void deleteBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Delete deleteBookForm = new Delete();
            deleteBookForm.Show();
        }

        private void logoutToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
