namespace QuanLyHocSinh
{
    partial class ChatBot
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
            rtbChatHistory = new RichTextBox();
            label1 = new Label();
            txtInput = new TextBox();
            btnSend = new Button();
            SuspendLayout();
            // 
            // rtbChatHistory
            // 
            rtbChatHistory.BackColor = Color.SeaShell;
            rtbChatHistory.BorderStyle = BorderStyle.FixedSingle;
            rtbChatHistory.Location = new Point(311, 165);
            rtbChatHistory.Name = "rtbChatHistory";
            rtbChatHistory.Size = new Size(382, 207);
            rtbChatHistory.TabIndex = 0;
            rtbChatHistory.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonHighlight;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(298, 395);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 1;
            label1.Text = "Nhập tỉnh thành ";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(432, 392);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(261, 27);
            txtInput.TabIndex = 2;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.MidnightBlue;
            btnSend.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.ForeColor = SystemColors.ButtonHighlight;
            btnSend.Location = new Point(598, 462);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(83, 41);
            btnSend.TabIndex = 3;
            btnSend.Text = "📤Gửi";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // ChatBot
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(166, 222, 255);
            BackgroundImage = Properties.Resources.ảnh;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 641);
            Controls.Add(btnSend);
            Controls.Add(txtInput);
            Controls.Add(label1);
            Controls.Add(rtbChatHistory);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ChatBot";
            Text = "ChatBot";
            TransparencyKey = Color.FromArgb(166, 222, 255);
            Load += ChatBot_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbChatHistory;
        private Label label1;
        private TextBox txtInput;
        private Button btnSend;
    }
}