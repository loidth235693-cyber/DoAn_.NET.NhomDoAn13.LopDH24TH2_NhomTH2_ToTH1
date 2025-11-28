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
            lblTitle = new Label();
            cboLoaiBaoCao = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            cboChonLop = new ComboBox();
            label3 = new Label();
            cboChonBieuDo = new ComboBox();
            panelBaoCao = new Panel();
            btnLamMoi = new Button();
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
            lblTitle.Size = new Size(1605, 107);
            lblTitle.TabIndex = 57;
            lblTitle.Text = "BÁO CÁO THỐNG KÊ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cboLoaiBaoCao
            // 
            cboLoaiBaoCao.FormattingEnabled = true;
            cboLoaiBaoCao.Location = new Point(252, 157);
            cboLoaiBaoCao.Name = "cboLoaiBaoCao";
            cboLoaiBaoCao.Size = new Size(151, 28);
            cboLoaiBaoCao.TabIndex = 58;
            // 
            // label1
            // 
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
            cboChonLop.FormattingEnabled = true;
            cboChonLop.Location = new Point(690, 157);
            cboChonLop.Name = "cboChonLop";
            cboChonLop.Size = new Size(151, 28);
            cboChonLop.TabIndex = 61;
            // 
            // label3
            // 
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
            cboChonBieuDo.FormattingEnabled = true;
            cboChonBieuDo.Location = new Point(1190, 159);
            cboChonBieuDo.Name = "cboChonBieuDo";
            cboChonBieuDo.Size = new Size(181, 28);
            cboChonBieuDo.TabIndex = 63;
            // 
            // panelBaoCao
            // 
            panelBaoCao.Location = new Point(120, 259);
            panelBaoCao.Name = "panelBaoCao";
            panelBaoCao.Size = new Size(973, 403);
            panelBaoCao.TabIndex = 64;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.SandyBrown;
            btnLamMoi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = SystemColors.ButtonHighlight;
            btnLamMoi.Location = new Point(1470, 145);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(125, 48);
            btnLamMoi.TabIndex = 65;
            btnLamMoi.Text = "🔄 Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += BtnLamMoi_click;
            // 
            // BaoCaoThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1605, 689);
            Controls.Add(btnLamMoi);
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
            Click += BaoCaoThongKe_Load;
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
        private Button btnLamMoi;
    }
}