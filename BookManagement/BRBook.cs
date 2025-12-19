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
    public partial class BRBook : Form
    {
        public BRBook()
        {
            InitializeComponent();
        }

        private void btnM_Click(object sender, EventArgs e)
        {
            Form borrowbook = new borrowBook();
            borrowbook.Show();
        }

        private void btnmember_Click(object sender, EventArgs e)
        {
            Form returnbook = new ReturnTracking();
            returnbook.Show();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
