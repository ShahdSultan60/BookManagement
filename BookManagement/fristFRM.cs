
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BOOKMANAGEMENT
{
    public partial class fristFRM : Form
    {
        int move;
        int movx;
        int movy;
        public fristFRM()
        {
            InitializeComponent();
        }

        private void btnM_Click(object sender, EventArgs e)
        {
            Form loginM = new loginM();
            loginM.Show();

           
        }

        private void btnmember_Click(object sender, EventArgs e)
        {
            Form loginmember = new loginmember();
            loginmember.Show();

            
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }



       /*  private void btnMax_Click(object sender, EventArgs e)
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

         private void btnMin_Click(object sender, EventArgs e)
         {

             WindowState = FormWindowState.Minimized;
         }*/

         private void panel4_MouseDown(object sender, MouseEventArgs e)
         {
             move = 1;
             movx = e.X;
             movy = e.Y;

         }

         private void panel4_MouseUp(object sender, MouseEventArgs e)
         {
             move = 0;

         }

         private void panel4_MouseMove(object sender, MouseEventArgs e)
         {
             if (move == 1)
             {
                 this.SetDesktopLocation(MousePosition.X - movx, MousePosition.Y - movy);
             }

         }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
