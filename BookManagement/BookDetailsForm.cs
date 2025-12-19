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
    public partial class BookDetailsForm : UserControl
    {
        private int bookId;

        public BookDetailsForm()
        {
            InitializeComponent();
        }

        public BookDetailsForm(int bookId)
        {
            this.bookId = bookId;
        }

        internal void ShowDialog()
        {
            throw new NotImplementedException();
        }

        private void BookDetailsForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
