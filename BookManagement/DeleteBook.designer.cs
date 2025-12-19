namespace BOOKMANAGEMENT
{
    partial class DeleteBook
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBoxmin = new System.Windows.Forms.PictureBox();
            this.pictureBoxmax = new System.Windows.Forms.PictureBox();
            this.pictureBoxclose = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridViewBooks = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btdelB = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxmin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxmax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxclose)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBooks)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.pictureBoxmin);
            this.panel1.Controls.Add(this.pictureBoxmax);
            this.panel1.Controls.Add(this.pictureBoxclose);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 35);
            this.panel1.TabIndex = 0;
            // 
            // pictureBoxmin
            // 
            this.pictureBoxmin.Image = global::BOOKMANAGEMENT.Properties.Resources.ناقص;
            this.pictureBoxmin.Location = new System.Drawing.Point(689, 3);
            this.pictureBoxmin.Name = "pictureBoxmin";
            this.pictureBoxmin.Size = new System.Drawing.Size(32, 28);
            this.pictureBoxmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxmin.TabIndex = 5;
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
            this.pictureBoxmax.TabIndex = 4;
            this.pictureBoxmax.TabStop = false;
            this.pictureBoxmax.Click += new System.EventHandler(this.pictureBoxmax_Click);
            // 
            // pictureBoxclose
            // 
            this.pictureBoxclose.Image = global::BOOKMANAGEMENT.Properties.Resources.خروج;
            this.pictureBoxclose.Location = new System.Drawing.Point(765, 3);
            this.pictureBoxclose.Name = "pictureBoxclose";
            this.pictureBoxclose.Size = new System.Drawing.Size(32, 28);
            this.pictureBoxclose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxclose.TabIndex = 3;
            this.pictureBoxclose.TabStop = false;
            this.pictureBoxclose.Click += new System.EventHandler(this.pictureBoxclose_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridViewBooks);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 35);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 415);
            this.panel2.TabIndex = 1;
            // 
            // dataGridViewBooks
            // 
            this.dataGridViewBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBooks.Location = new System.Drawing.Point(107, 83);
            this.dataGridViewBooks.Name = "dataGridViewBooks";
            this.dataGridViewBooks.Size = new System.Drawing.Size(581, 209);
            this.dataGridViewBooks.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(217, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(391, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "if you want to delete book chose one and make delete";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Controls.Add(this.btdelB);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 382);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(800, 68);
            this.panel3.TabIndex = 2;
            // 
            // btdelB
            // 
            this.btdelB.Location = new System.Drawing.Point(328, 18);
            this.btdelB.Name = "btdelB";
            this.btdelB.Size = new System.Drawing.Size(143, 38);
            this.btdelB.TabIndex = 0;
            this.btdelB.Text = "Delete Book";
            this.btdelB.UseVisualStyleBackColor = true;
            this.btdelB.Click += new System.EventHandler(this.btdelB_Click);
            // 
            // DeleteBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::BOOKMANAGEMENT.Properties.Resources.خلفية_صافي;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DeleteBook";
            this.Text = "DeleteBook";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxmin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxmax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxclose)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBooks)).EndInit();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btdelB;
        private System.Windows.Forms.PictureBox pictureBoxmin;
        private System.Windows.Forms.PictureBox pictureBoxmax;
        private System.Windows.Forms.PictureBox pictureBoxclose;
        private System.Windows.Forms.DataGridView dataGridViewBooks;
        private System.Windows.Forms.Label label1;
    }
}