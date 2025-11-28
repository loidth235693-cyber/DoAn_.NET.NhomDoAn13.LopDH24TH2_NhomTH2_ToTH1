namespace QuanLyHocSinh
{
    partial class FormDangNhap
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
            btnThoat = new Button();
            lblTitle = new Label();
            btnDangNhap = new Button();
            txtMK = new TextBox();
            txtTDN = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Bottom;
            btnThoat.BackColor = Color.DarkRed;
            btnThoat.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThoat.ForeColor = SystemColors.ButtonHighlight;
            btnThoat.Location = new Point(355, 446);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(182, 56);
            btnThoat.TabIndex = 62;
            btnThoat.Text = "🔙Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click_1;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.SteelBlue;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(882, 123);
            lblTitle.TabIndex = 61;
            lblTitle.Text = "             ĐĂNG NHẬP HỆ THỐNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Anchor = AnchorStyles.Bottom;
            btnDangNhap.BackColor = Color.DarkGreen;
            btnDangNhap.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangNhap.ForeColor = SystemColors.ButtonHighlight;
            btnDangNhap.Location = new Point(355, 366);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(182, 56);
            btnDangNhap.TabIndex = 60;
            btnDangNhap.Text = "\U0001faa7Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // txtMK
            // 
            txtMK.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMK.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMK.Location = new Point(251, 285);
            txtMK.Multiline = true;
            txtMK.Name = "txtMK";
            txtMK.RightToLeft = RightToLeft.No;
            txtMK.Size = new Size(390, 40);
            txtMK.TabIndex = 59;
            txtMK.TextAlign = HorizontalAlignment.Center;
            // 
            // txtTDN
            // 
            txtTDN.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTDN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTDN.Location = new Point(251, 175);
            txtTDN.Multiline = true;
            txtTDN.Name = "txtTDN";
            txtTDN.Size = new Size(389, 42);
            txtTDN.TabIndex = 58;
            txtTDN.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(406, 237);
            label2.Name = "label2";
            label2.Size = new Size(93, 25);
            label2.TabIndex = 57;
            label2.Text = "Mật khẩu";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(377, 132);
            label1.Name = "label1";
            label1.Size = new Size(138, 25);
            label1.TabIndex = 56;
            label1.Text = "Tên đăng nhập";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.SteelBlue;
            pictureBox2.Image = Properties.Resources.logoreal;
            pictureBox2.Location = new Point(191, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(110, 104);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 69;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // FormDangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(882, 509);
            Controls.Add(pictureBox2);
            Controls.Add(btnThoat);
            Controls.Add(lblTitle);
            Controls.Add(btnDangNhap);
            Controls.Add(txtMK);
            Controls.Add(txtTDN);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormDangNhap";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.Manual;
            Text = "Đăng Nhập Hệ Thống Quản Lý Học Sinh";
            Load += FormDangNhap_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnThoat;
        private Label lblTitle;
        private Button btnDangNhap;
        private TextBox txtMK;
        private TextBox txtTDN;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox2;
    }
}