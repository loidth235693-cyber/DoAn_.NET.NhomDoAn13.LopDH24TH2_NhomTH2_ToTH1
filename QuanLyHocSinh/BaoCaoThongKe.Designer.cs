namespace QuanLyHocSinh
{
    partial class BaoCaoThongKe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BaoCaoThongKe));
            lblTitle = new Label();
            cboLoaiBaoCao = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            cboChonLop = new ComboBox();
            label3 = new Label();
            cboChonBieuDo = new ComboBox();
            panelBaoCao = new Panel();
            button1 = new Button();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.SteelBlue;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1632, 107);
            lblTitle.TabIndex = 57;
            lblTitle.Text = "BÁO CÁO THỐNG KÊ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cboLoaiBaoCao
            // 
            cboLoaiBaoCao.Anchor = AnchorStyles.Top;
            cboLoaiBaoCao.FormattingEnabled = true;
            cboLoaiBaoCao.Location = new Point(252, 157);
            cboLoaiBaoCao.Name = "cboLoaiBaoCao";
            cboLoaiBaoCao.Size = new Size(151, 28);
            cboLoaiBaoCao.TabIndex = 58;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(57, 158);
            label1.Name = "label1";
            label1.Size = new Size(152, 23);
            label1.TabIndex = 59;
            label1.Text = "Chọn loại báo cáo";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(561, 158);
            label2.Name = "label2";
            label2.Size = new Size(88, 23);
            label2.TabIndex = 60;
            label2.Text = "Chọn lớp ";
            // 
            // cboChonLop
            // 
            cboChonLop.Anchor = AnchorStyles.Top;
            cboChonLop.FormattingEnabled = true;
            cboChonLop.Location = new Point(690, 157);
            cboChonLop.Name = "cboChonLop";
            cboChonLop.Size = new Size(151, 28);
            cboChonLop.TabIndex = 61;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(1016, 160);
            label3.Name = "label3";
            label3.Size = new Size(117, 23);
            label3.TabIndex = 62;
            label3.Text = "Chọn biểu đồ";
            // 
            // cboChonBieuDo
            // 
            cboChonBieuDo.Anchor = AnchorStyles.Top;
            cboChonBieuDo.FormattingEnabled = true;
            cboChonBieuDo.Location = new Point(1190, 159);
            cboChonBieuDo.Name = "cboChonBieuDo";
            cboChonBieuDo.Size = new Size(181, 28);
            cboChonBieuDo.TabIndex = 63;
            // 
            // panelBaoCao
            // 
            panelBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelBaoCao.Location = new Point(120, 259);
            panelBaoCao.Name = "panelBaoCao";
            panelBaoCao.Size = new Size(1050, 488);
            panelBaoCao.TabIndex = 64;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top;
            button1.BackColor = Color.SandyBrown;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(1470, 145);
            button1.Name = "button1";
            button1.Size = new Size(125, 48);
            button1.TabIndex = 65;
            button1.Text = "🔄 Làm mới";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.Top;
            pictureBox2.BackColor = Color.SteelBlue;
            pictureBox2.Image = Properties.Resources.logoreal;
            pictureBox2.Location = new Point(529, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(110, 104);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 69;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox1.BackColor = Color.SteelBlue;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1483, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(149, 107);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 75;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // BaoCaoThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1632, 791);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            Controls.Add(button1);
            Controls.Add(panelBaoCao);
            Controls.Add(cboChonBieuDo);
            Controls.Add(label3);
            Controls.Add(cboChonLop);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cboLoaiBaoCao);
            Controls.Add(lblTitle);
            Name = "BaoCaoThongKe";
            Text = "BaoCaoThongKe";
            Load += BaoCaoThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private ComboBox cboLoaiBaoCao;
        private Label label1;
        private Label label2;
        private ComboBox cboChonLop;
        private Label label3;
        private ComboBox cboChonBieuDo;
        private Panel panelBaoCao;
        private Button button1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
    }
}