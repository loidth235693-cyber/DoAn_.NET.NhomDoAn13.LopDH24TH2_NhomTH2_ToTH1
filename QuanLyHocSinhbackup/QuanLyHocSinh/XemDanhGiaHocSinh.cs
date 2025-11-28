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
    public partial class XemDanhGiaHocSinh : Form
    {
        private string maHS;
        private Ketnoi kn;
        public XemDanhGiaHocSinh(string maHocSinh, Ketnoi connection)
        {
            InitializeComponent();
            this.maHS = maHocSinh;
            this.kn = connection;
            this.Text = "Xem Nhận Xét/Đánh Giá Của Giáo Viên";
            LoadNhanXet();
        }

        private void XemDanhGiaHocSinh_Load(object sender, EventArgs e)
        {

        }
        private void LoadNhanXet()
        {
            string sqlGVCN_Info = $@"
        SELECT 
            G.HoTen, 
            H.NhanXet 
        FROM HOCSINH H 
        JOIN LOP L ON H.Lop = L.MaLop 
        LEFT JOIN GiaoVien G ON L.GVCN = G.MaGV -- Tìm GVCN từ bảng LOP
        WHERE H.MaHS = '{maHS}'";
            DataTable dtInfo = kn.LayDuLieu(sqlGVCN_Info);

            if (dtInfo.Rows.Count > 0)
            {
                DataRow r = dtInfo.Rows[0];
                string gvcnName = r["HoTen"]?.ToString() ?? "Chưa phân công";
                string comment = r["NhanXet"]?.ToString() ?? "Chưa có nhận xét tổng hợp.";

                // Gán lên RichTextBox (Hiển thị tên GVCN)
                txtNhanXetGVCN.Text = $"NHẬN XÉT TỔNG QUÁT CỦA GVCN ({gvcnName}):\n\n{comment}";
            }

            // 2. Tải Nhận xét GVBM (Từ GVBM_NhanXet)
            try
            {
                string sqlGVBM = @"
            SELECT 
                gv.HoTen AS GVien,                  -- FIX: Alias không dấu
                mh.TenMon AS MonHoc,                -- FIX: Alias không dấu
                nx.NoiDung AS NoiDung,              -- FIX: Alias không dấu
                nx.NgayTao AS NgayGui               -- FIX: Alias không dấu
            FROM GVBM_NhanXet nx
            JOIN GIAOVIEN gv ON nx.MaGV = gv.MaGV
            JOIN MONHOC mh ON nx.MaMon = mh.MaMon
            WHERE nx.MaHS = @MaHS
            ORDER BY nx.NgayTao DESC";
                DataTable dtGVBM = kn.LayDuLieu(sqlGVBM, new string[] { "@MaHS" }, new object[] { maHS });

                dgvNhanXetGVBM.DataSource = dtGVBM;
                DinhDangBangNhanXetGVBM(dgvNhanXetGVBM);

                if (dtGVBM.Rows.Count == 0)
                {
                    // Nếu không có nhận xét GVBM nào
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhận xét GVBM: " + ex.Message, "Lỗi");
            }
        }

        private void DinhDangBangNhanXetGVBM(DataGridView dgv)
        {
            // Cài đặt cơ bản
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            // 1. FIX: Đặt chế độ Tự động co giãn theo toàn bộ nội dung (AllCells)
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // Đảm bảo hàng (row) co giãn theo nội dung (quan trọng cho cột nội dung dài)
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Định nghĩa tên cột (phải khớp với SQL)
            string colNgayGui = "NgayGui";
            string colGV = "GVien";
            string colMon = "MonHoc";
            string colNoiDung = "NoiDung";

            // 2. Định dạng cột Ngày gửi (NgayGui)
            if (dgv.Columns.Contains(colNgayGui))
            {
                DataGridViewColumn col = dgv.Columns[colNgayGui];
                if (col != null)
                {
                    col.HeaderText = "Ngày đánh giá";
                    col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    // Không set Width cố định, để nó tự co giãn theo AllCells
                }
            }

            // 3. Định dạng cột Giáo viên (GVien)
            if (dgv.Columns.Contains(colGV))
            {
                DataGridViewColumn col = dgv.Columns[colGV];
                if (col != null)
                {
                    col.HeaderText = "Giáo viên";
                    dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    // Không set Width cố định
                }
            }

            // 4. Định dạng cột Môn học
            if (dgv.Columns.Contains(colMon))
            {
                DataGridViewColumn col = dgv.Columns[colMon];
                if (col != null)
                {
                    col.HeaderText = "Môn học";
                    dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    // Không set Width cố định
                }
            }

            // 5. Định dạng cột Nội dung (ƯU TIÊN FILL để chiếm hết khoảng trống còn lại)
            // Cột này sẽ ghi đè lên thiết lập AllCells chung của lưới
            if (dgv.Columns.Contains(colNoiDung))
            {
                DataGridViewColumn col = dgv.Columns[colNoiDung];
                if (col != null)
                {
                    col.HeaderText = "Nội dung nhận xét";
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
        }
    }
}
