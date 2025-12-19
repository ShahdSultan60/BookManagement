using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BOOKMANAGEMENT
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

            btnDeleteBook.Enabled = false;
            btnViewBook.Enabled = false;

            // زر الإضافة يظل مفعل
            btnAddBook.Enabled = true;

            // إعدادات الجدول (مهمة)
            dataGridViewBooks.MultiSelect = false;
            dataGridViewBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


        }

        private void dataGridViewBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count > 0)
            {
                btnDeleteBook.Enabled = true;
                btnViewBook.Enabled = true;
            }
            else
            {
                btnDeleteBook.Enabled = false;
                btnViewBook.Enabled = false;
            }

        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد كتاب أولاً");
                return;
            }

            int bookId = Convert.ToInt32(
                dataGridViewBooks.SelectedRows[0].Cells["BookId"].Value
            );
            AddBook addbook = new AddBook();
            addbook.Show();

        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد كتاب أولاً");
                return;
            }

            int bookId = Convert.ToInt32(
                dataGridViewBooks.SelectedRows[0].Cells["BookId"].Value
            );
            DeleteBook deleteBook = new DeleteBook();
            deleteBook.Show();
        }

        private void pictureBoxmin_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void pictureBoxmax_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
            }
        }

        private void pictureBoxclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void btnViewBook_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد كتاب أولاً");
                return;
            }

            int bookId = Convert.ToInt32(
                dataGridViewBooks.SelectedRows[0].Cells["BookId"].Value
            );
            showBook showBook1 = new showBook();
            showBook1.Show();

        }




    }






}


