namespace QuanLyHocSinh
{
    partial class FormGVNhanXet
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
            btnXacNhan = new Button();
            txtNoiDung = new RichTextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.DarkGreen;
            btnXacNhan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXacNhan.ForeColor = SystemColors.ButtonHighlight;
            btnXacNhan.Location = new Point(356, 405);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(78, 33);
            btnXacNhan.TabIndex = 59;
            btnXacNhan.Text = "Xong";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Dock = DockStyle.Fill;
            txtNoiDung.Location = new Point(0, 123);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(800, 327);
            txtNoiDung.TabIndex = 58;
            txtNoiDung.Text = "";
            // 
            // label1
            // 
            label1.BackColor = Color.SteelBlue;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(800, 123);
            label1.TabIndex = 57;
            label1.Text = "NHẬN XÉT HỌC SINH";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormGVNhanXet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnXacNhan);
            Controls.Add(txtNoiDung);
            Controls.Add(label1);
            Name = "FormGVNhanXet";
            Text = "FormGVNhanXet";
            Load += FormGVNhanXet_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnXacNhan;
        private RichTextBox txtNoiDung;
        private Label label1;
    }
}