using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace BOOKMANAGEMENT
{
    public partial class loginM : Form
    {
        int move;
        int movx;
        int movy;
        public loginM()
        {
            InitializeComponent();
            this.AcceptButton = btlogM;
        }

        private void btlogM_Click(object sender, EventArgs e)
        {

            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            // تحقق من أن الحقول ليست فارغة
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("⚠️ الرجاء ملء كل الحقول!", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (password.Length < 8)
            {
                MessageBox.Show("⚠️ كلمة المرور يجب أن تكون 8 أحرف على الأقل!", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            if ((username.Equals("shahd", StringComparison.OrdinalIgnoreCase) && password == "shahd123"))
            {

                MessageBox.Show($"✅ مرحباً {username}! تم تسجيل الدخول بنجاح.", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);


                // فتح الفورم الثاني 
                Form mainf = new MainForm();
                mainf.Show();

                // اخفاء الفورم الحالي
                this.Hide();
            }

            else
            {
                MessageBox.Show("❌ اسم المستخدم أو كلمة المرور غير صحيحة.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       


        private void textBox2_TextChanged(object sender, EventArgs e)
        {

            // نخلي الحروف تظهر مؤقتاً
            textBox2.UseSystemPasswordChar = false;

            // نخفي النص بالنجوم
            textBox2.UseSystemPasswordChar = true;

            // نحافظ على النص والمؤشر في النهاية
            textBox2.SelectionStart = textBox2.Text.Length;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            move = 1;
            movx = e.X;
            movy = e.Y;

        }

        private void panel3_MouseUp(object sender, MouseEventArgs e)
        {
            move = 0;

        }

        private void panel3_MouseMove(object sender, MouseEventArgs e)
        {
            if (move == 1)
            {
                this.SetDesktopLocation(MousePosition.X - movx, MousePosition.Y - movy);
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }

        
    }

