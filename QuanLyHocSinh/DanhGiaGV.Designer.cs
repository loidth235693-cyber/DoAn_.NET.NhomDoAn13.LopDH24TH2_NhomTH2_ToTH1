namespace QuanLyHocSinh
{
    partial class DanhGiaGV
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
            label1 = new Label();
            btnGuiDanhGia = new Button();
            txtNoiDung = new RichTextBox();
            SuspendLayout();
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
            label1.TabIndex = 56;
            label1.Text = "ĐÁNH GIÁ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGuiDanhGia
            // 
            btnGuiDanhGia.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuiDanhGia.Location = new Point(346, 362);
            btnGuiDanhGia.Name = "btnGuiDanhGia";
            btnGuiDanhGia.Size = new Size(110, 63);
            btnGuiDanhGia.TabIndex = 58;
            btnGuiDanhGia.Text = "Gửi đánh giá";
            btnGuiDanhGia.UseVisualStyleBackColor = true;
            btnGuiDanhGia.Click += btnGuiDanhGia_Click;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Dock = DockStyle.Fill;
            txtNoiDung.Location = new Point(0, 123);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(800, 327);
            txtNoiDung.TabIndex = 57;
            txtNoiDung.Text = "";
            // 
            // DanhGiaGV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGuiDanhGia);
            Controls.Add(txtNoiDung);
            Controls.Add(label1);
            Name = "DanhGiaGV";
            Text = "DanhGiaGV";
            Load += DanhGiaGV_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnGuiDanhGia;
        private RichTextBox txtNoiDung;
    }
}