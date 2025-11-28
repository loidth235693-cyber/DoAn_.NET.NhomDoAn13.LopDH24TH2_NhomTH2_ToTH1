namespace QuanLyHocSinh
{
    partial class FormSua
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
            gbThongTin = new GroupBox();
            radNu = new RadioButton();
            radNam = new RadioButton();
            label4 = new Label();
            cbLop = new ComboBox();
            label24 = new Label();
            label2 = new Label();
            txtMaHS = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            label3 = new Label();
            label6 = new Label();
            txtHoTen = new TextBox();
            lblTitle = new Label();
            gbBangDiem = new GroupBox();
            tabDiem = new TabControl();
            tabPageHK1 = new TabPage();
            dgvHK1 = new DataGridView();
            tabPageHK2 = new TabPage();
            dgvHK2 = new DataGridView();
            tabPageTK = new TabPage();
            dgvTongKet = new DataGridView();
            gbKhoanPhi = new GroupBox();
            dtpNgayDong = new DateTimePicker();
            label14 = new Label();
            pnlHocPhi = new Panel();
            label9 = new Label();
            radDa = new RadioButton();
            radChua = new RadioButton();
            pnlBHYT = new Panel();
            label5 = new Label();
            radDaBHYT = new RadioButton();
            radChuaBHYT = new RadioButton();
            label21 = new Label();
            cbBHYT = new ComboBox();
            pnlBHTN = new Panel();
            label8 = new Label();
            radDaBHTN = new RadioButton();
            radChuaBHTN = new RadioButton();
            cbBHTN = new ComboBox();
            label22 = new Label();
            txtTongTien = new TextBox();
            label33 = new Label();
            btnXacNhan = new Button();
            btnThoat = new Button();
            gbThongTin.SuspendLayout();
            gbBangDiem.SuspendLayout();
            tabDiem.SuspendLayout();
            tabPageHK1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHK1).BeginInit();
            tabPageHK2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHK2).BeginInit();
            tabPageTK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTongKet).BeginInit();
            gbKhoanPhi.SuspendLayout();
            pnlHocPhi.SuspendLayout();
            pnlBHYT.SuspendLayout();
            pnlBHTN.SuspendLayout();
            SuspendLayout();
            // 
            // gbThongTin
            // 
            gbThongTin.Controls.Add(radNu);
            gbThongTin.Controls.Add(radNam);
            gbThongTin.Controls.Add(label4);
            gbThongTin.Controls.Add(cbLop);
            gbThongTin.Controls.Add(label24);
            gbThongTin.Controls.Add(label2);
            gbThongTin.Controls.Add(txtMaHS);
            gbThongTin.Controls.Add(dtpNgaySinh);
            gbThongTin.Controls.Add(label3);
            gbThongTin.Controls.Add(label6);
            gbThongTin.Controls.Add(txtHoTen);
            gbThongTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbThongTin.Location = new Point(43, 119);
            gbThongTin.Name = "gbThongTin";
            gbThongTin.Size = new Size(376, 284);
            gbThongTin.TabIndex = 55;
            gbThongTin.TabStop = false;
            gbThongTin.Text = "👤Thông tin";
            // 
            // radNu
            // 
            radNu.AutoSize = true;
            radNu.Location = new Point(120, 249);
            radNu.Name = "radNu";
            radNu.Size = new Size(52, 24);
            radNu.TabIndex = 39;
            radNu.TabStop = true;
            radNu.Text = "Nữ";
            radNu.UseVisualStyleBackColor = true;
            // 
            // radNam
            // 
            radNam.AutoSize = true;
            radNam.Location = new Point(201, 249);
            radNam.Name = "radNam";
            radNam.Size = new Size(64, 24);
            radNam.TabIndex = 38;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            radNam.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 251);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 30;
            label4.Text = "Giới tính";
            // 
            // cbLop
            // 
            cbLop.FormattingEnabled = true;
            cbLop.Items.AddRange(new object[] { "10A1", "10A2", "11A1", "11A2", "12A1", "12A2" });
            cbLop.Location = new Point(120, 149);
            cbLop.Name = "cbLop";
            cbLop.Size = new Size(200, 28);
            cbLop.TabIndex = 57;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(22, 152);
            label24.Name = "label24";
            label24.Size = new Size(35, 20);
            label24.TabIndex = 56;
            label24.Text = "Lớp";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 56);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 28;
            label2.Text = "Mã số";
            // 
            // txtMaHS
            // 
            txtMaHS.Location = new Point(120, 53);
            txtMaHS.Name = "txtMaHS";
            txtMaHS.Size = new Size(200, 27);
            txtMaHS.TabIndex = 33;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(120, 194);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(200, 27);
            dtpNgaySinh.TabIndex = 37;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 105);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 29;
            label3.Text = "Họ và tên";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 199);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 32;
            label6.Text = "Ngày sinh";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(120, 102);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(200, 27);
            txtHoTen.TabIndex = 34;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.SteelBlue;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1659, 107);
            lblTitle.TabIndex = 56;
            lblTitle.Text = "🎓HỆ THỐNG QUẢN LÝ HỌC SINH";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbBangDiem
            // 
            gbBangDiem.Controls.Add(tabDiem);
            gbBangDiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbBangDiem.Location = new Point(460, 119);
            gbBangDiem.Name = "gbBangDiem";
            gbBangDiem.Size = new Size(529, 284);
            gbBangDiem.TabIndex = 57;
            gbBangDiem.TabStop = false;
            gbBangDiem.Text = "Chi tiết điểm";
            // 
            // tabDiem
            // 
            tabDiem.Controls.Add(tabPageHK1);
            tabDiem.Controls.Add(tabPageHK2);
            tabDiem.Controls.Add(tabPageTK);
            tabDiem.Dock = DockStyle.Fill;
            tabDiem.Location = new Point(3, 23);
            tabDiem.Name = "tabDiem";
            tabDiem.SelectedIndex = 0;
            tabDiem.Size = new Size(523, 258);
            tabDiem.TabIndex = 0;
            // 
            // tabPageHK1
            // 
            tabPageHK1.Controls.Add(dgvHK1);
            tabPageHK1.Location = new Point(4, 29);
            tabPageHK1.Name = "tabPageHK1";
            tabPageHK1.Padding = new Padding(3);
            tabPageHK1.Size = new Size(515, 225);
            tabPageHK1.TabIndex = 0;
            tabPageHK1.Text = "Học kỳ I";
            tabPageHK1.UseVisualStyleBackColor = true;
            // 
            // dgvHK1
            // 
            dgvHK1.BackgroundColor = SystemColors.ButtonHighlight;
            dgvHK1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHK1.Dock = DockStyle.Fill;
            dgvHK1.Location = new Point(3, 3);
            dgvHK1.Name = "dgvHK1";
            dgvHK1.RowHeadersWidth = 51;
            dgvHK1.Size = new Size(509, 219);
            dgvHK1.TabIndex = 0;
            // 
            // tabPageHK2
            // 
            tabPageHK2.Controls.Add(dgvHK2);
            tabPageHK2.Location = new Point(4, 29);
            tabPageHK2.Name = "tabPageHK2";
            tabPageHK2.Padding = new Padding(3);
            tabPageHK2.Size = new Size(515, 225);
            tabPageHK2.TabIndex = 1;
            tabPageHK2.Text = "Học kỳ II";
            tabPageHK2.UseVisualStyleBackColor = true;
            // 
            // dgvHK2
            // 
            dgvHK2.BackgroundColor = SystemColors.ButtonHighlight;
            dgvHK2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHK2.Dock = DockStyle.Fill;
            dgvHK2.Location = new Point(3, 3);
            dgvHK2.Name = "dgvHK2";
            dgvHK2.RowHeadersWidth = 51;
            dgvHK2.Size = new Size(509, 219);
            dgvHK2.TabIndex = 0;
            // 
            // tabPageTK
            // 
            tabPageTK.Controls.Add(dgvTongKet);
            tabPageTK.Location = new Point(4, 29);
            tabPageTK.Name = "tabPageTK";
            tabPageTK.Padding = new Padding(3);
            tabPageTK.Size = new Size(515, 225);
            tabPageTK.TabIndex = 2;
            tabPageTK.Text = "Tổng kết năm";
            tabPageTK.UseVisualStyleBackColor = true;
            // 
            // dgvTongKet
            // 
            dgvTongKet.BackgroundColor = SystemColors.ButtonHighlight;
            dgvTongKet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTongKet.Dock = DockStyle.Fill;
            dgvTongKet.Location = new Point(3, 3);
            dgvTongKet.Name = "dgvTongKet";
            dgvTongKet.RowHeadersWidth = 51;
            dgvTongKet.Size = new Size(509, 219);
            dgvTongKet.TabIndex = 0;
            // 
            // gbKhoanPhi
            // 
            gbKhoanPhi.Controls.Add(dtpNgayDong);
            gbKhoanPhi.Controls.Add(label14);
            gbKhoanPhi.Controls.Add(pnlHocPhi);
            gbKhoanPhi.Controls.Add(pnlBHYT);
            gbKhoanPhi.Controls.Add(pnlBHTN);
            gbKhoanPhi.Controls.Add(txtTongTien);
            gbKhoanPhi.Controls.Add(label33);
            gbKhoanPhi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbKhoanPhi.Location = new Point(1029, 119);
            gbKhoanPhi.Name = "gbKhoanPhi";
            gbKhoanPhi.Size = new Size(591, 281);
            gbKhoanPhi.TabIndex = 58;
            gbKhoanPhi.TabStop = false;
            gbKhoanPhi.Text = "Khoản Phí";
            // 
            // dtpNgayDong
            // 
            dtpNgayDong.Location = new Point(138, 234);
            dtpNgayDong.Name = "dtpNgayDong";
            dtpNgayDong.Size = new Size(258, 27);
            dtpNgayDong.TabIndex = 61;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(288, 180);
            label14.Name = "label14";
            label14.Size = new Size(100, 20);
            label14.TabIndex = 60;
            label14.Text = "Tiền đã đóng";
            // 
            // pnlHocPhi
            // 
            pnlHocPhi.Controls.Add(label9);
            pnlHocPhi.Controls.Add(radDa);
            pnlHocPhi.Controls.Add(radChua);
            pnlHocPhi.Location = new Point(23, 173);
            pnlHocPhi.Name = "pnlHocPhi";
            pnlHocPhi.Size = new Size(226, 32);
            pnlHocPhi.TabIndex = 54;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(11, 5);
            label9.Name = "label9";
            label9.Size = new Size(62, 20);
            label9.TabIndex = 45;
            label9.Text = "Học phí";
            // 
            // radDa
            // 
            radDa.AutoSize = true;
            radDa.Location = new Point(101, 3);
            radDa.Name = "radDa";
            radDa.Size = new Size(49, 24);
            radDa.TabIndex = 50;
            radDa.TabStop = true;
            radDa.Text = "Đã";
            radDa.UseVisualStyleBackColor = true;
            // 
            // radChua
            // 
            radChua.AutoSize = true;
            radChua.Location = new Point(160, 3);
            radChua.Name = "radChua";
            radChua.Size = new Size(66, 24);
            radChua.TabIndex = 51;
            radChua.TabStop = true;
            radChua.Text = "Chưa";
            radChua.UseVisualStyleBackColor = true;
            // 
            // pnlBHYT
            // 
            pnlBHYT.Controls.Add(label5);
            pnlBHYT.Controls.Add(radDaBHYT);
            pnlBHYT.Controls.Add(radChuaBHYT);
            pnlBHYT.Controls.Add(label21);
            pnlBHYT.Controls.Add(cbBHYT);
            pnlBHYT.Location = new Point(23, 43);
            pnlBHYT.Name = "pnlBHYT";
            pnlBHYT.Size = new Size(547, 33);
            pnlBHYT.TabIndex = 59;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(0, 3);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 43;
            label5.Text = "BHYT";
            // 
            // radDaBHYT
            // 
            radDaBHYT.AutoSize = true;
            radDaBHYT.Location = new Point(101, 1);
            radDaBHYT.Name = "radDaBHYT";
            radDaBHYT.Size = new Size(49, 24);
            radDaBHYT.TabIndex = 46;
            radDaBHYT.TabStop = true;
            radDaBHYT.Text = "Đã";
            radDaBHYT.UseVisualStyleBackColor = true;
            radDaBHYT.CheckedChanged += radDaBHYT_CheckedChanged;
            // 
            // radChuaBHYT
            // 
            radChuaBHYT.AutoSize = true;
            radChuaBHYT.Location = new Point(152, 1);
            radChuaBHYT.Name = "radChuaBHYT";
            radChuaBHYT.Size = new Size(66, 24);
            radChuaBHYT.TabIndex = 47;
            radChuaBHYT.TabStop = true;
            radChuaBHYT.Text = "Chưa";
            radChuaBHYT.UseVisualStyleBackColor = true;
            radChuaBHYT.CheckedChanged += radDaBHYT_CheckedChanged;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(259, 5);
            label21.Name = "label21";
            label21.Size = new Size(114, 20);
            label21.TabIndex = 52;
            label21.Text = "Số tháng BHYT";
            // 
            // cbBHYT
            // 
            cbBHYT.FormattingEnabled = true;
            cbBHYT.Items.AddRange(new object[] { "3 tháng", "6 tháng", "12 tháng" });
            cbBHYT.Location = new Point(396, 0);
            cbBHYT.Name = "cbBHYT";
            cbBHYT.Size = new Size(151, 28);
            cbBHYT.TabIndex = 54;
            // 
            // pnlBHTN
            // 
            pnlBHTN.Controls.Add(label8);
            pnlBHTN.Controls.Add(radDaBHTN);
            pnlBHTN.Controls.Add(radChuaBHTN);
            pnlBHTN.Controls.Add(cbBHTN);
            pnlBHTN.Controls.Add(label22);
            pnlBHTN.Location = new Point(23, 107);
            pnlBHTN.Name = "pnlBHTN";
            pnlBHTN.Size = new Size(547, 32);
            pnlBHTN.TabIndex = 54;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(3, 6);
            label8.Name = "label8";
            label8.Size = new Size(51, 20);
            label8.TabIndex = 44;
            label8.Text = "BHTN";
            // 
            // radDaBHTN
            // 
            radDaBHTN.AutoSize = true;
            radDaBHTN.Location = new Point(101, 2);
            radDaBHTN.Name = "radDaBHTN";
            radDaBHTN.Size = new Size(49, 24);
            radDaBHTN.TabIndex = 48;
            radDaBHTN.TabStop = true;
            radDaBHTN.Text = "Đã";
            radDaBHTN.UseVisualStyleBackColor = true;
            radDaBHTN.CheckedChanged += radDaBHTN_CheckedChanged;
            // 
            // radChuaBHTN
            // 
            radChuaBHTN.AutoSize = true;
            radChuaBHTN.Location = new Point(152, 4);
            radChuaBHTN.Name = "radChuaBHTN";
            radChuaBHTN.Size = new Size(66, 24);
            radChuaBHTN.TabIndex = 49;
            radChuaBHTN.TabStop = true;
            radChuaBHTN.Text = "Chưa";
            radChuaBHTN.UseVisualStyleBackColor = true;
            radChuaBHTN.CheckedChanged += radDaBHTN_CheckedChanged;
            // 
            // cbBHTN
            // 
            cbBHTN.FormattingEnabled = true;
            cbBHTN.Items.AddRange(new object[] { "Mức 1: 110.000", "Mức 2: 165.000", "Mức 3: 220.000", "Mức 4: 275.000" });
            cbBHTN.Location = new Point(396, 3);
            cbBHTN.Name = "cbBHTN";
            cbBHTN.Size = new Size(151, 28);
            cbBHTN.TabIndex = 55;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(265, 6);
            label22.Name = "label22";
            label22.Size = new Size(84, 20);
            label22.TabIndex = 53;
            label22.Text = "Loại BHTN";
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(419, 173);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.Size = new Size(151, 27);
            txtTongTien.TabIndex = 59;
            txtTongTien.TextAlign = HorizontalAlignment.Center;
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new Point(23, 239);
            label33.Name = "label33";
            label33.Size = new Size(86, 20);
            label33.TabIndex = 60;
            label33.Text = "Ngày đóng";
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.Green;
            btnXacNhan.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXacNhan.ForeColor = SystemColors.ButtonHighlight;
            btnXacNhan.Location = new Point(467, 462);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(130, 57);
            btnXacNhan.TabIndex = 59;
            btnXacNhan.Text = "📤Xác Nhận";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.DarkRed;
            btnThoat.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThoat.ForeColor = SystemColors.ButtonHighlight;
            btnThoat.Location = new Point(865, 462);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(121, 57);
            btnThoat.TabIndex = 60;
            btnThoat.Text = "🔙Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            // 
            // FormSua
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1659, 564);
            Controls.Add(btnThoat);
            Controls.Add(btnXacNhan);
            Controls.Add(gbKhoanPhi);
            Controls.Add(gbBangDiem);
            Controls.Add(lblTitle);
            Controls.Add(gbThongTin);
            Name = "FormSua";
            Text = "FormSua";
            Load += FormSua_Load;
            gbThongTin.ResumeLayout(false);
            gbThongTin.PerformLayout();
            gbBangDiem.ResumeLayout(false);
            tabDiem.ResumeLayout(false);
            tabPageHK1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHK1).EndInit();
            tabPageHK2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHK2).EndInit();
            tabPageTK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTongKet).EndInit();
            gbKhoanPhi.ResumeLayout(false);
            gbKhoanPhi.PerformLayout();
            pnlHocPhi.ResumeLayout(false);
            pnlHocPhi.PerformLayout();
            pnlBHYT.ResumeLayout(false);
            pnlBHYT.PerformLayout();
            pnlBHTN.ResumeLayout(false);
            pnlBHTN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbThongTin;
        private RadioButton radNu;
        private RadioButton radNam;
        private Label label4;
        private ComboBox cbLop;
        private Label label24;
        private Label label2;
        private TextBox txtMaHS;
        private DateTimePicker dtpNgaySinh;
        private Label label3;
        private Label label6;
        private TextBox txtHoTen;
        private Label lblTitle;
        private GroupBox gbBangDiem;
        private TabControl tabDiem;
        private TabPage tabPageHK1;
        private DataGridView dgvHK1;
        private TabPage tabPageHK2;
        private DataGridView dgvHK2;
        private TabPage tabPageTK;
        private DataGridView dgvTongKet;
        private GroupBox gbKhoanPhi;
        private Label label14;
        private Panel pnlHocPhi;
        private Label label9;
        private RadioButton radDa;
        private RadioButton radChua;
        private Panel pnlBHYT;
        private Label label5;
        private RadioButton radDaBHYT;
        private RadioButton radChuaBHYT;
        private Label label21;
        private ComboBox cbBHYT;
        private Panel pnlBHTN;
        private Label label8;
        private RadioButton radDaBHTN;
        private RadioButton radChuaBHTN;
        private ComboBox cbBHTN;
        private Label label22;
        private TextBox txtTongTien;
        private Label label33;
        private Button btnXacNhan;
        private Button btnThoat;
        private DateTimePicker dtpNgayDong;
    }
}