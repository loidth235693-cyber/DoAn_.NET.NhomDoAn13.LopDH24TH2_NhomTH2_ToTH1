namespace QuanLyHocSinh
{
    partial class XemDanhGiaHocSinh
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
            txtNhanXetGVCN = new RichTextBox();
            dgvNhanXetGVBM = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvNhanXetGVBM).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.SteelBlue;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1533, 123);
            lblTitle.TabIndex = 55;
            lblTitle.Text = "ĐÁNH GIÁ HỌC SINH";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNhanXetGVCN
            // 
            txtNhanXetGVCN.Location = new Point(12, 212);
            txtNhanXetGVCN.Name = "txtNhanXetGVCN";
            txtNhanXetGVCN.Size = new Size(1509, 113);
            txtNhanXetGVCN.TabIndex = 56;
            txtNhanXetGVCN.Text = "";
            // 
            // dgvNhanXetGVBM
            // 
            dgvNhanXetGVBM.BackgroundColor = SystemColors.ButtonHighlight;
            dgvNhanXetGVBM.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanXetGVBM.Location = new Point(12, 399);
            dgvNhanXetGVBM.Name = "dgvNhanXetGVBM";
            dgvNhanXetGVBM.RowHeadersWidth = 51;
            dgvNhanXetGVBM.Size = new Size(1509, 188);
            dgvNhanXetGVBM.TabIndex = 57;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(12, 163);
            label1.Name = "label1";
            label1.Size = new Size(166, 23);
            label1.TabIndex = 58;
            label1.Text = "Nhận xét của GVCN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.IndianRed;
            label2.Location = new Point(12, 355);
            label2.Name = "label2";
            label2.Size = new Size(169, 23);
            label2.TabIndex = 59;
            label2.Text = "Nhận xét của GVBM";
            // 
            // XemDanhGiaHocSinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1533, 618);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvNhanXetGVBM);
            Controls.Add(txtNhanXetGVCN);
            Controls.Add(lblTitle);
            Name = "XemDanhGiaHocSinh";
            Text = "XemDanhGiaHocSinh";
            Load += XemDanhGiaHocSinh_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNhanXetGVBM).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private RichTextBox txtNhanXetGVCN;
        private DataGridView dgvNhanXetGVBM;
        private Label label1;
        private Label label2;
    }
}