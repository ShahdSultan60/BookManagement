using BOOKMANAGEMENT.Models;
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
    public partial class showBook : Form
    {
        public showBook()
        {
            InitializeComponent();
        }

        // تحميل البيانات عند فتح الواجهة
        private void showBook_Load(object sender, EventArgs e)
        {
            LoadBooksData();
        }

        // عرض كل الكتب
        private void LoadBooksData()
        {
            try
            {
                using (var context = new LibraryContext())
                {
                    dataGridViewBooks.DataSource = context.Books.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtBoxSearch.Text.Trim();

            using (var context = new LibraryContext())
            {
                if (string.IsNullOrEmpty(search))
                {
                    LoadBooksData();
                    return;
                }

                var result = context.Books
                    .Where(b => b.bookTitle.Contains(search) || b.Author.Contains(search))
                    .ToList();

                dataGridViewBooks.DataSource = result;
            }

        }

        

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            Form borrowbook = new borrowBook();
            borrowbook.Show();

            
        }

        private void btnReturn_Click_1(object sender, EventArgs e)
        {
            Form returnbook = new ReturnTracking();
            returnbook.Show();

            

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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        // جلب الكتاب المحدد
        private Book GetSelectedBook()
        {
            if (dataGridViewBooks.SelectedRows.Count > 0)
                return dataGridViewBooks.SelectedRows[0].DataBoundItem as Book;

            return null;
        }
    }
}

















        
       

        

      

