using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BOOKMANAGEMENT
{
    public partial class loginmember : Form
    {
        public loginmember()
        {
            InitializeComponent();
            this.AcceptButton = btlogmem;

           // textBox3.ForeColor = Color.Red;
           // textBox4.ForeColor = Color.Red;

        }



        private void btlogmem_Click(object sender, EventArgs e)
        {

            string email = textBox3.Text.Trim();
            string pass = textBox4.Text.Trim();


           // textBox3.BackColor = Color.White;
           // textBox4.BackColor = Color.White;

            bool isValid = true;

            // التحقق من البريد الإلكتروني
            if (string.IsNullOrEmpty(email))
            {
                textBox3.Text = "الرجاء إدخال البريد الإلكتروني";
                textBox3.BackColor = Color.MistyRose;
                isValid = false;
            }
            else if (!IsValidEmail(email))
            {
                textBox3.Text = "صيغة البريد غير صحيحة";
                textBox3.BackColor = Color.MistyRose;
                isValid = false;
            }

            // التحقق من كلمة المرور
            if (string.IsNullOrEmpty(pass))
            {
                textBox4.Text = "الرجاء إدخال كلمة المرور";
                textBox4.BackColor = Color.MistyRose;
                isValid = false;
            }
            else if (pass.Length < 6)
            {
                textBox4.Text = "كلمة المرور يجب أن تكون 6 أحرف على الأقل";
                textBox4.BackColor = Color.MistyRose;
                isValid = false;
            }

            // إذا كل شيء صحيح
            if (isValid)
            {
                MessageBox.Show("تم تسجيل الدخول بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // هنا تضع الحدث الذي تريد تنفيذه بعد النجاح
                // Example:
                BRBook rbbook = new BRBook();
                rbbook.Show();
                this.Hide();
            }
            else
            {
                return;
            }
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }




    }
}



             

           


