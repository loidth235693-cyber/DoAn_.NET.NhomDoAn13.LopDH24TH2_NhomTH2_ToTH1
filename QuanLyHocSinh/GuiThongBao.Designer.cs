namespace QuanLyHocSinh
{
    partial class GuiThongBao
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
            txtTieuDe = new TextBox();
            txtNoiDung = new RichTextBox();
            label1 = new Label();
            btnGuiGV = new Button();
            button2 = new Button();
            button3 = new Button();
            cboLoaiThongBao = new ComboBox();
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
            lblTitle.Size = new Size(1655, 107);
            lblTitle.TabIndex = 54;
            lblTitle.Text = "📩GỬI THÔNG BÁO";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTieuDe
            // 
            txtTieuDe.Dock = DockStyle.Top;
            txtTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTieuDe.ForeColor = Color.IndianRed;
            txtTieuDe.Location = new Point(0, 107);
            txtTieuDe.Multiline = true;
            txtTieuDe.Name = "txtTieuDe";
            txtTieuDe.Size = new Size(1655, 126);
            txtTieuDe.TabIndex = 55;
            txtTieuDe.TextAlign = HorizontalAlignment.Center;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Dock = DockStyle.Fill;
            txtNoiDung.Location = new Point(0, 233);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(1655, 490);
            txtNoiDung.TabIndex = 56;
            txtNoiDung.Text = "";
            txtNoiDung.TextChanged += txtNoiDung_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 125);
            label1.Name = "label1";
            label1.Size = new Size(131, 23);
            label1.TabIndex = 57;
            label1.Text = "Loại thông báo";
            // 
            // btnGuiGV
            // 
            btnGuiGV.BackColor = Color.OliveDrab;
            btnGuiGV.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuiGV.ForeColor = SystemColors.ButtonHighlight;
            btnGuiGV.Location = new Point(404, 632);
            btnGuiGV.Name = "btnGuiGV";
            btnGuiGV.Size = new Size(138, 58);
            btnGuiGV.TabIndex = 59;
            btnGuiGV.Text = "Gửi đến GV";
            btnGuiGV.UseVisualStyleBackColor = false;
            btnGuiGV.Click += btnGuiGV_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkGreen;
            button2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Location = new Point(721, 632);
            button2.Name = "button2";
            button2.Size = new Size(138, 58);
            button2.TabIndex = 60;
            button2.Text = "Gửi đến HS";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Maroon;
            button3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ButtonHighlight;
            button3.Location = new Point(1036, 632);
            button3.Name = "button3";
            button3.Size = new Size(145, 58);
            button3.TabIndex = 61;
            button3.Text = "Gửi thông báo chung";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // cboLoaiThongBao
            // 
            cboLoaiThongBao.FormattingEnabled = true;
            cboLoaiThongBao.Location = new Point(173, 124);
            cboLoaiThongBao.Name = "cboLoaiThongBao";
            cboLoaiThongBao.Size = new Size(167, 28);
            cboLoaiThongBao.TabIndex = 58;
            // 
            // GuiThongBao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1655, 723);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnGuiGV);
            Controls.Add(cboLoaiThongBao);
            Controls.Add(label1);
            Controls.Add(txtNoiDung);
            Controls.Add(txtTieuDe);
            Controls.Add(lblTitle);
            Name = "GuiThongBao";
            Text = "GuiThongBao";
            Load += GuiThongBao_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtTieuDe;
        private RichTextBox txtNoiDung;
        private Label label1;
        private Button btnGuiGV;
        private Button button2;
        private Button button3;
        private ComboBox cboLoaiThongBao;
    }
}