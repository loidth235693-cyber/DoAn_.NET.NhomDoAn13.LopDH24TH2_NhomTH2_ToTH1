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
    public partial class GuiThongBao : Form
    {
        private Ketnoi kn;
        public GuiThongBao(Ketnoi connection)
        {
            InitializeComponent();
            this.kn = connection;
            this.Text = "Gửi Thông Báo từ Nhà trường";
        }

        private void txtNoiDung_TextChanged(object sender, EventArgs e)
        {

        }

        private void GuiThongBao_Load(object sender, EventArgs e)
        {
            cboLoaiThongBao.Items.Add("Thông báo Chung");
            cboLoaiThongBao.Items.Add("Lịch họp / Sự kiện");
            cboLoaiThongBao.Items.Add("Thông báo khác");
            cboLoaiThongBao.SelectedIndex = 0;
        }
        private void DeGuiThongBao(string doiTuongNhan)
        {
            if (string.IsNullOrWhiteSpace(txtTieuDe.Text) || string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tiêu đề và Nội dung.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string loaiTB = cboLoaiThongBao.SelectedItem.ToString();

                // SQL INSERT đã được FIX để khớp với 4 cột mới
                string sql = @"
            INSERT INTO ThongBao (TieuDe, NoiDung, LoaiTB, DoiTuongNhan) 
            VALUES (@TD, @ND, @Loai, @DTN)";

                kn.ThucThi(sql,
                    new string[] { "@TD", "@ND", "@Loai", "@DTN" },
                    new object[] { txtTieuDe.Text, txtNoiDung.Text, loaiTB, doiTuongNhan });

                MessageBox.Show($"Thông báo đã được gửi thành công đến nhóm: {doiTuongNhan}!", "Thành công");

                txtTieuDe.Clear();
                txtNoiDung.Clear();
                cboLoaiThongBao.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi thông báo: " + ex.Message, "Lỗi SQL");
            }
        }

        private void btnGuiGV_Click(object sender, EventArgs e)
        {
            DeGuiThongBao("GV"); // Chỉ gửi cho Giáo viên
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DeGuiThongBao("HS"); // Chỉ gửi cho Học sinh
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DeGuiThongBao("CHUNG"); // Gửi chung cho cả Giáo viên và Học sinh
        }
    }
}

