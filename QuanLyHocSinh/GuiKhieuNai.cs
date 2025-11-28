using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyHocSinh
{
    public partial class GuiKhieuNai : Form
    {
        Ketnoi kn = new Ketnoi();
        private string maHS;
        private string maGVCN;
        private string loaiKhieuNai;
        public GuiKhieuNai(string maHS, string maGVCN, string loaiKhieuNai)
        {
            InitializeComponent();
            this.maHS = maHS;
            this.maGVCN = maGVCN;
            this.loaiKhieuNai = loaiKhieuNai;
            this.Text = "Gửi khiếu nại về: " + loaiKhieuNai;
        }

        private void GuiKhieuNai_Load(object sender, EventArgs e)
        {
            txtNoiDung.Text = "Vui lòng gõ nội dung khiếu nại vào đây...";
            txtNoiDung.SelectAll(); // Tự động tô đen (chọn) toàn bộ chữ
            txtNoiDung.Focus();
        }

        private void btnGui_Click(object sender, EventArgs e)
        {
            string noiDung = txtNoiDung.Text;
            if (string.IsNullOrWhiteSpace(noiDung) || noiDung == "Em vui lòng gõ nội dung khiếu nại vào đây...")
            {
                MessageBox.Show("Nội dung không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 3. INSERT vào bảng KhieuNai
                string sql = @"INSERT INTO KhieuNai (MaHS, MaGV_Nhan, LoaiKhieuNai, NoiDung)
                               VALUES (@MaHS, @MaGV_Nhan, @LoaiKhieuNai, @NoiDung)";

                kn.ThucThi(sql, new string[] { "@MaHS", "@MaGV_Nhan", "@LoaiKhieuNai", "@NoiDung" },
                                new object[] { this.maHS, this.maGVCN, this.loaiKhieuNai, noiDung });

                MessageBox.Show("Đã gửi khiếu nại thành công!", "Thông báo");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi: " + ex.Message);
            }
        }
    }
}
