namespace QuanLyHocSinh
{
    partial class GuiKhieuNai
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
            btnGui = new Button();
            txtNoiDung = new RichTextBox();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // btnGui
            // 
            btnGui.BackColor = Color.Salmon;
            btnGui.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGui.Location = new Point(355, 378);
            btnGui.Name = "btnGui";
            btnGui.Size = new Size(118, 60);
            btnGui.TabIndex = 66;
            btnGui.Text = "📨Gửi khiếu nại";
            btnGui.UseVisualStyleBackColor = false;
            btnGui.Click += btnGui_Click;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Dock = DockStyle.Fill;
            txtNoiDung.Location = new Point(0, 123);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(800, 327);
            txtNoiDung.TabIndex = 65;
            txtNoiDung.Text = "";
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.SteelBlue;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(800, 123);
            lblTitle.TabIndex = 64;
            lblTitle.Text = "GỬI KHIẾU NẠI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GuiKhieuNai
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGui);
            Controls.Add(txtNoiDung);
            Controls.Add(lblTitle);
            Name = "GuiKhieuNai";
            Text = "GuiKhieuNai";
            Load += GuiKhieuNai_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnGui;
        private RichTextBox txtNoiDung;
        private Label lblTitle;
    }
}