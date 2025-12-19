namespace BOOKMANAGEMENT
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        //<param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnViewBook = new System.Windows.Forms.Button();
            this.btnDeleteBook = new System.Windows.Forms.Button();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBoxmin = new System.Windows.Forms.PictureBox();
            this.pictureBoxmax = new System.Windows.Forms.PictureBox();
            this.pBclose = new System.Windows.Forms.PictureBox();
            this.dataGridViewBooks = new System.Windows.Forms.DataGridView();
            this.panel2.SuspendLayout();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxmin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxmax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBclose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBooks)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(163, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(528, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Library Management at Your Fingertrips_Organize, monitor, and take full control";
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = global::BOOKMANAGEMENT.Properties.Resources.خلفية_صافي;
            this.panel2.Controls.Add(this.btnViewBook);
            this.panel2.Controls.Add(this.btnDeleteBook);
            this.panel2.Controls.Add(this.btnAddBook);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 302);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 71);
            this.panel2.TabIndex = 1;
            // 
            // btnViewBook
            // 
            this.btnViewBook.Location = new System.Drawing.Point(334, 18);
            this.btnViewBook.Name = "btnViewBook";
            this.btnViewBook.Size = new System.Drawing.Size(147, 36);
            this.btnViewBook.TabIndex = 6;
            this.btnViewBook.Text = "Show Books";
            this.btnViewBook.UseVisualStyleBackColor = true;
           // this.btnViewBook.Click += new System.EventHandler(this.btnShowBook_Click);
            // 
            // btnDeleteBook
            // 
            this.btnDeleteBook.Location = new System.Drawing.Point(107, 18);
            this.btnDeleteBook.Name = "btnDeleteBook";
            this.btnDeleteBook.Size = new System.Drawing.Size(147, 36);
            this.btnDeleteBook.TabIndex = 6;
            this.btnDeleteBook.Text = "Delete Book";
            this.btnDeleteBook.UseVisualStyleBackColor = true;
            this.btnDeleteBook.Click += new System.EventHandler(this.btnDeleteBook_Click);
            // 
            // btnAddBook
            // 
            this.btnAddBook.Location = new System.Drawing.Point(559, 18);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(147, 36);
            this.btnAddBook.TabIndex = 4;
            this.btnAddBook.Text = "Add Book";
            this.btnAddBook.UseVisualStyleBackColor = true;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackgroundImage = global::BOOKMANAGEMENT.Properties.Resources.خلفية_صافي;
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.pictureBoxmin);
            this.panelHeader.Controls.Add(this.pictureBoxmax);
            this.panelHeader.Controls.Add(this.pBclose);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(800, 47);
            this.panelHeader.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(302, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 30);
            this.label1.TabIndex = 3;
            this.label1.Text = " Infolyx Library\r\n";
            // 
            // pictureBoxmin
            // 
            this.pictureBoxmin.Image = global::BOOKMANAGEMENT.Properties.Resources.ناقص;
            this.pictureBoxmin.Location = new System.Drawing.Point(689, 3);
            this.pictureBoxmin.Name = "pictureBoxmin";
            this.pictureBoxmin.Size = new System.Drawing.Size(32, 28);
            this.pictureBoxmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxmin.TabIndex = 2;
            this.pictureBoxmin.TabStop = false;
            this.pictureBoxmin.Click += new System.EventHandler(this.pictureBoxmin_Click);
            // 
            // pictureBoxmax
            // 
            this.pictureBoxmax.Image = global::BOOKMANAGEMENT.Properties.Resources.اضافة;
            this.pictureBoxmax.Location = new System.Drawing.Point(727, 3);
            this.pictureBoxmax.Name = "pictureBoxmax";
            this.pictureBoxmax.Size = new System.Drawing.Size(32, 28);
            this.pictureBoxmax.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxmax.TabIndex = 1;
            this.pictureBoxmax.TabStop = false;
            this.pictureBoxmax.Click += new System.EventHandler(this.pictureBoxmax_Click);
            // 
            // pBclose
            // 
            this.pBclose.Image = global::BOOKMANAGEMENT.Properties.Resources.خروج;
            this.pBclose.Location = new System.Drawing.Point(765, 3);
            this.pBclose.Name = "pBclose";
            this.pBclose.Size = new System.Drawing.Size(32, 28);
            this.pBclose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBclose.TabIndex = 0;
            this.pBclose.TabStop = false;
            this.pBclose.Click += new System.EventHandler(this.pictureBoxclose_Click);
            // 
            // dataGridViewBooks
            // 
            this.dataGridViewBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBooks.Location = new System.Drawing.Point(120, 107);
            this.dataGridViewBooks.Name = "dataGridViewBooks";
            this.dataGridViewBooks.Size = new System.Drawing.Size(571, 162);
            this.dataGridViewBooks.TabIndex = 3;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 373);
            this.Controls.Add(this.dataGridViewBooks);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainForm";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel2.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxmin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxmax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBclose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBooks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnDeleteBook;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Button btnViewBook;
        private System.Windows.Forms.PictureBox pictureBoxmin;
        private System.Windows.Forms.PictureBox pictureBoxmax;
        private System.Windows.Forms.PictureBox pBclose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridViewBooks;
    }
}