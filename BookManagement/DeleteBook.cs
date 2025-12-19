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
    public partial class DeleteBook : Form
    {
        public DeleteBook()
        {
            InitializeComponent();
        }

        private Book GetSelectedBook()
        {
            if (dataGridViewBooks.SelectedRows.Count > 0)
            {
                return dataGridViewBooks.SelectedRows[0].DataBoundItem as Book;
            }
            return null;
        }


        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btdelB_Click(object sender, EventArgs e)
        {
                Book selectedBook = GetSelectedBook();
                if (selectedBook == null)
                {
                    MessageBox.Show("اختر كتاباً للحذف.", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"هل تريد حذف الكتاب '{selectedBook.bookTitle}'؟\nسيتم حذف سجلات الإعارة المرتبطة به أيضاً.",
                    "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (var context = new LibraryContext())
                        {
                            context.Books.Attach(selectedBook);
                            context.Books.Remove(selectedBook);
                            context.SaveChanges();
                            MessageBox.Show($"تم حذف الكتاب '{selectedBook.bookTitle}' بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                          //  LoadBooksData(); // لتحديث DataGridView بعد الحذف
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"حدث خطأ أثناء الحذف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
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
    }

    
}
