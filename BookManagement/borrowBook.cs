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
    public partial class borrowBook : Form
    {
        public borrowBook()
        {
            InitializeComponent();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

            WindowState = FormWindowState.Minimized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
     
                // قائمة الحقول مع أسماءها للرسائل
                var fields = new (TextBox box, string name)[]
                {
        (txtFullName, "الاسم الكامل"),
        (txtPhone, "رقم الهاتف"),
        (txtEmail, "البريد الإلكتروني"),
        (txtAddress, "العنوان"),
        (txtNameBook, "اسم الكتاب")
                };

                // التحقق من كل TextBox
                foreach (var (box, name) in fields)
                {
                    if (string.IsNullOrWhiteSpace(box.Text))
                    {
                        MessageBox.Show($"الرجاء إدخال {name}.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        box.Focus();
                        return;
                    }
                }

                // التحقق من تاريخ الإرجاع
              //  if (dtpReturnDate.Value.Date < DateTime.Now.Date)
                {
                    MessageBox.Show("تاريخ الإرجاع يجب أن يكون اليوم أو بعده.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dtpReturnDate.Focus();
                    return;
                }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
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

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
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
    }
}






// إعارة كتاب
/*  private void btnBorrow_Click(object sender, EventArgs e)
  {
      Book book = GetSelectedBook();

      if (book == null)
      {
          MessageBox.Show("اختر كتاب أولاً");
          return;
      }

      if (book.Quantity <= 0)
      {
          MessageBox.Show("الكتاب غير متوفر");
          return;
      }

      using (var context = new LibraryContext())
      {
          var b = context.Books.Find(book.BookID);
          b.Quantity--;
          context.SaveChanges();
      }

      LoadBooksData();
  }*/
