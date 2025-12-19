using BOOKMANAGEMENT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BOOKMANAGEMENT
{
    public partial class ReturnTracking : Form
    {
        public ReturnTracking()
        {
            InitializeComponent();
        }

        // عند تحميل الفورم
        private void ReturnTracking_Load(object sender, EventArgs e)
        {
            //LoadBorrowedBooks();
        }

        private void LoadBorrowedBooks()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            br.BorrowID,
                            b.BookID,
                            b.BookName,
                            s.StudentName,
                            br.BorrowDate,
                            br.DueDate
                        FROM Borrowings br
                        INNER JOIN Books b ON br.BookID = b.BookID
                        INNER JOIN Students s ON br.StudentID = s.StudentID
                        WHERE br.IsReturned = 0"; // 0 = لم يُرجع بعد

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ في تحميل البيانات: " + ex.Message);
                }
            }
        }


        // 3. إرجاع الكتاب عند الضغط على زر Return
        private void returnButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد كتاب واحد للإرجاع.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            int borrowID = Convert.ToInt32(selectedRow.Cells["BorrowID"].Value);
            int bookID = Convert.ToInt32(selectedRow.Cells["BookID"].Value);
            string bookName = selectedRow.Cells["BookName"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"هل أنت متأكد من إرجاع الكتاب: {bookName}؟",
                "تأكيد الإرجاع",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    SqlTransaction transaction = null;
                    try
                    {
                        conn.Open();
                        transaction = conn.BeginTransaction();

                        // تحديث جدول الاستعارات
                        string updateBorrowQuery = @"
                            UPDATE Borrowings
                            SET IsReturned = 1, ReturnDate = GETDATE()
                            WHERE BorrowID = @BorrowID";
                        using (SqlCommand cmdBorrow = new SqlCommand(updateBorrowQuery, conn, transaction))
                        {
                            cmdBorrow.Parameters.AddWithValue("@BorrowID", borrowID);
                            cmdBorrow.ExecuteNonQuery();
                        }

                        // تحديث جدول الكتب (زيادة الكمية المتاحة)
                        string updateBookQuery = @"
                            UPDATE Books
                            SET Quantity = Quantity + 1
                            WHERE BookID = @BookID";
                        using (SqlCommand cmdBook = new SqlCommand(updateBookQuery, conn, transaction))
                        {
                            cmdBook.Parameters.AddWithValue("@BookID", bookID);
                            cmdBook.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        MessageBox.Show($"تم إرجاع الكتاب '{bookName}' بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // إعادة تحميل البيانات لإزالة الكتاب الذي تم إرجاعه
                        LoadBorrowedBooks();
                    }
                    catch (Exception ex)
                    {
                        transaction?.Rollback();
                        MessageBox.Show("حدث خطأ أثناء عملية الإرجاع: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

         
                }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = searchTextBox.Text.Trim();
            if (dataGridView1.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.Format(
                    "BookName LIKE '%{0}%' OR StudentName LIKE '%{0}%'",
                    searchText.Replace("'", "''") // تجنب مشاكل مع '
                );
            }

        }

        private void btnReturn_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد كتاب واحد للإرجاع.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            int borrowID = Convert.ToInt32(selectedRow.Cells["BorrowID"].Value);
            int bookID = Convert.ToInt32(selectedRow.Cells["BookID"].Value);
            string bookName = selectedRow.Cells["BookName"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"هل أنت متأكد من إرجاع الكتاب: {bookName}؟",
                "تأكيد الإرجاع",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    SqlTransaction transaction = null;
                    try
                    {
                        conn.Open();
                        transaction = conn.BeginTransaction();

                        // تحديث جدول الاستعارات
                        string updateBorrowQuery = @"
                            UPDATE Borrowings
                            SET IsReturned = 1, ReturnDate = GETDATE()
                            WHERE BorrowID = @BorrowID";
                        using (SqlCommand cmdBorrow = new SqlCommand(updateBorrowQuery, conn, transaction))
                        {
                            cmdBorrow.Parameters.AddWithValue("@BorrowID", borrowID);
                            cmdBorrow.ExecuteNonQuery();
                        }

                        // تحديث جدول الكتب (زيادة الكمية المتاحة)
                        string updateBookQuery = @"
                            UPDATE Books
                            SET Quantity = Quantity + 1
                            WHERE BookID = @BookID";
                        using (SqlCommand cmdBook = new SqlCommand(updateBookQuery, conn, transaction))
                        {
                            cmdBook.Parameters.AddWithValue("@BookID", bookID);
                            cmdBook.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        MessageBox.Show($"تم إرجاع الكتاب '{bookName}' بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // إعادة تحميل البيانات لإزالة الكتاب الذي تم إرجاعه
                        LoadBorrowedBooks();
                    }
                    catch (Exception ex)
                    {
                        transaction?.Rollback();
                        MessageBox.Show("حدث خطأ أثناء عملية الإرجاع: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                Form returnbook = new FRM_Return();
                returnbook.Show();
                this.Close();
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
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

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
    }


    /*

            // إرجاع كتاب
            private void btnReturn_Click(object sender, EventArgs e)
            {
                Book book = GetSelectedBook();

                if (book == null)
                {
                    MessageBox.Show("اختر كتاب أولاً");
                    return;
                }

                using (var context = new LibraryContext())
                {
                    var b = context.Books.Find(book.BookID);
                    b.Quantity++;
                    context.SaveChanges();
                }

                LoadBooksData();
            }
        }
    }*/








    // 1. تحميل الكتب المُعارة






   

            /*private void pictureBox1_Click(object sender, EventArgs e)
            {
                this.Close();
            }

            private void pictureBox3_Click(object sender, EventArgs e)
            {
                WindowState = FormWindowState.Minimized;
            }

            private void pictureBox2_Click(object sender, EventArgs e)
            {
                if (WindowState == FormWindowState.Normal)
                {
                    WindowState = FormWindowState.Maximized;
                }
                else
                {
                    WindowState = FormWindowState.Normal;
                }
            }*/

        }
  

