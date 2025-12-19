using BOOKMANAGEMENT.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Data.Entity.Infrastructure.Design.Executor;

namespace BOOKMANAGEMENT
{
    public partial class AddBook : Form
    {
        SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-9F1R3AQ\SQLEXPRESS;Initial Catalog=LibraryDB;Integrated Security=True");
        private void LoadBooks()
        {
            throw new NotImplementedException();
        }
        public AddBook()
        {
            InitializeComponent();
        }

        private bool AddBookToDatabase(Book book)
        {
            string connectionString =
                @"Data Source=.\SQLEXPRESS;Initial Catalog=LibraryDB;Integrated Security=True;";

            string query = @"INSERT INTO Books
                     (Title, Author, Price, Quantity, DateAdded, Rating)
                     VALUES
                     (@Title, @Author, @Price, @Quantity, @DateAdded, @Rating)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar).Value = book.bookTitle;
                cmd.Parameters.Add("@Author", SqlDbType.NVarChar).Value = book.Author;
                cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = book.Price;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = book.Quantity;
                cmd.Parameters.Add("@DateAdded", SqlDbType.Date).Value = book.DateAdded;
                cmd.Parameters.Add("@Rating", SqlDbType.NVarChar).Value = book.Rating;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private void ClearFields()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();

            rbwr.Checked =
            rbwra.Checked =
            rbnr.Checked = false;
        }


        

        

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            // التحقق من الحقول الفارغة
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("الرجاء تعبئة كل الحقول المطلوبة",
                                "تنبيه",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // التحقق من السعر
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("السعر يجب أن يكون رقمًا صحيحًا",
                                "خطأ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            // التحقق من الكمية
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("الكمية يجب أن تكون رقمًا صحيحًا",
                                "خطأ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            // قراءة التقييم
            string rating =
                rbwr.Checked ? "worth reading" :
                rbwra.Checked ? "would read again" :
                rbnr.Checked ? "would not read" : "";

            if (string.IsNullOrEmpty(rating))
            {
                MessageBox.Show("الرجاء اختيار التقييم",
                                "تنبيه",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // إنشاء كائن الكتاب
            Book book = new Book
            {
                bookTitle = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Price = price,
                Quantity = quantity,
                // DateAdded = dtpDate.Value.Date,
                Rating = rating
            };

            // حفظ الكتاب
            if (AddBookToDatabase(book))
            {
                MessageBox.Show("تمت إضافة الكتاب بنجاح!",
                                "نجاح",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                ClearFields();
            }
            else
            {
                MessageBox.Show("فشل في إضافة الكتاب",
                                "خطأ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }

        }
    }
}


























            