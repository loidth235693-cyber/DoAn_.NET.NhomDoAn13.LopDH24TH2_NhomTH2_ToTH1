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
    public partial class DanhGiaGV : Form
    {
        Ketnoi kn = new Ketnoi();

        private string maHS;

        private string maGV; // GV được đánh giá

        private int idDanhGiaCu = -1;// Biến lưu ID đánh giá cũ (nếu có)
        public DanhGiaGV(string maHS, string maGV, string tenGV)
        {
            InitializeComponent();
            this.maHS = maHS;

            this.maGV = maGV;

            this.Text = "Đánh giá Giáo viên: " + tenGV;
        }

        private void DanhGiaGV_Load(object sender, EventArgs e)
        {
            // Kiểm tra xem đã đánh giá chưa để hiện nội dung cũ
            string sql = "SELECT TOP 1 ID, NoiDung FROM DanhGiaGV WHERE MaHS_Gui = @HS AND MaGV_Nhan = @GV ORDER BY NgayGui DESC";
            DataTable dt = kn.LayDuLieu(sql, new string[] { "@HS", "@GV" }, new object[] { this.maHS, this.maGV });

            if (dt.Rows.Count > 0)
            {
                this.idDanhGiaCu = Convert.ToInt32(dt.Rows[0]["ID"]);
                txtNoiDung.Text = dt.Rows[0]["NoiDung"].ToString();
                btnGuiDanhGia.Text = "Cập nhật";
            }
            else
            {
                this.idDanhGiaCu = -1;
                txtNoiDung.Text = "";
                btnGuiDanhGia.Text = "Gửi đánh giá";
            }
        }

        private void btnGuiDanhGia_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNoiDung.Text)) return;

            try
            {
                if (this.idDanhGiaCu != -1) // Cập nhật
                {
                    string sql = "UPDATE DanhGiaGV SET NoiDung = @ND, NgayGui = GETDATE() WHERE ID = @ID";
                    kn.ThucThi(sql, new string[] { "@ND", "@ID" }, new object[] { txtNoiDung.Text, this.idDanhGiaCu });
                }
                else // Thêm mới
                {
                    string sql = "INSERT INTO DanhGiaGV (MaHS_Gui, MaGV_Nhan, NoiDung) VALUES (@HS, @GV, @ND)";
                    kn.ThucThi(sql, new string[] { "@HS", "@GV", "@ND" }, new object[] { this.maHS, this.maGV, txtNoiDung.Text });
                }

                MessageBox.Show("Gửi đánh giá thành công!");
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}
