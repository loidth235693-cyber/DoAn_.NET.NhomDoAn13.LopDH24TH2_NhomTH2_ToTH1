using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QuanLyHocSinh
{
    public partial class FormGVcs : Form
    {
        Ketnoi kn = new Ketnoi();
        private string maGV;
        private string tenGiaoVien;
        private string monGiangDay;
        private string lopChuNhiem;

        // Biến Adapter và DataTable cho chức năng LỚP CHỦ NHIỆM
        private SqlDataAdapter daHocSinh_CN;
        private DataTable dtHocSinh_CN;
        private SqlDataAdapter daKhoanPhi_CN;
        private DataTable dtKhoanPhi_CN;

        // Biến Adapter và DataTable cho chức năng LỚP BỘ MÔN
        private SqlDataAdapter daHocSinh_BM;
        private DataTable dtHocSinh_BM;
        // Ánh xạ Tên Môn (GV dạy) -> Mã Môn (trong CSDL)
        private Dictionary<string, string> mapMonHoc = new Dictionary<string, string>() {
            {"Toán", "MH01"},
            {"Ngữ văn", "MH02"},
            {"Tiếng Anh", "MH03"},
            {"Giáo dục công dân", "MH04"}, // Kiểm tra xem DB là "GDCD" hay "Giáo dục công dân"
            {"GDCD", "MH04"},              // Thêm cả 2 cho chắc
            {"Lịch sử", "MH05"},
            {"Địa lí", "MH06"},
            {"Địa lý", "MH06"},            // Thêm dự phòng
            {"Vật lí", "MH07"},
            {"Vật lý", "MH07"},            // Thêm dự phòng
            {"Hóa học", "MH08"},
            {"Sinh học", "MH09"},
            {"Tin học", "MH10"},
            {"Công nghệ", "MH11"}
        };
        public FormGVcs(string maGV)
        {
            InitializeComponent();
            this.maGV = maGV;
            this.Text = "Hệ Thống Quản Lý Học Sinh - Vai Trò Giáo Viên";
            this.tabBoMon.SelectedIndexChanged += tabBoMon_SelectedIndexChanged;
        }

        private void FormGVcs_Load(object sender, EventArgs e)
        {
            if (!LoadThongTinGiaoVien())
            {
                MessageBox.Show("Không tìm thấy thông tin giáo viên. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // === B. Phân quyền (GVCN hay GVBM) ===
            if (string.IsNullOrEmpty(this.lopChuNhiem))
            {
                // Nếu LÀ GV BỘ MÔN (không chủ nhiệm)
                lớpChủNhiệmToolStripMenuItem.Enabled = false; // Tắt nút "Lớp chủ nhiệm"
                lblGV.Text = $"GV Bộ môn: {this.tenGiaoVien} (Môn: {this.monGiangDay})";
            }
            else
            {
                // Nếu LÀ GV CHỦ NHIỆM
                lớpBộMônToolStripMenuItem.Enabled = true;
                lblGV.Text = $"GVCN: {this.tenGiaoVien} (Lớp: {this.lopChuNhiem})";
            }

            // === C. Ẩn tất cả các Panel khi vừa load ===

            AnTatCaPanel();
            pnlChao.Show();
            CheckForNewNotifications();

            this.cboChonLopDay.SelectedIndexChanged += new EventHandler(this.cboChonLopDay_SelectedIndexChanged);




            // 3. Gọi nạp dữ liệu ngay lập tức cho lớp đầu tiên
            if (cboChonLopDay.Items.Count > 0)
            {
                cboChonLopDay.SelectedIndex = 0;
                LoadData_BoMon_TheoTab(); // Ép chạy lần đầu
            }

        }

        private void AnTatCaPanel()
        {
            // Dùng tên panel bạn đã đặt
            pnlThongTinCaNhan.Hide();
            pnlLopChuNhiem.Hide();
            pnlLopBoMon.Hide();
            pnlThoiKhoaBieu.Hide();
            pnlThongBao.Hide();
            pnlXemDanhGia.Hide();
            pnlChao.Hide();
        }
        private void tabPageKhoanPhi_Click(object sender, EventArgs e)
        {

        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?",
                                          "Xác nhận",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Bước 2: Ẩn Form hiện tại (FormGV) để tránh nhấp nháy
                this.Hide();

                // Bước 3: Khởi tạo lại Form Đăng nhập (Form2)
                FormDangNhap frmLogin = new FormDangNhap();

                // Bước 4: Hiển thị Form Đăng nhập
                frmLogin.Show();

                // (Lưu ý: Không dùng this.Close() ngay ở đây vì nếu FormGV là form chính, 
                // nó sẽ đóng luôn cả app. this.Hide() là an toàn nhất trong trường hợp này).
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát chương trình không?",
                                          "Xác nhận thoát",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // Lệnh này sẽ đóng TOÀN BỘ ứng dụng, kể cả các form đang ẩn
                Application.Exit();
            }
        }




        private string LayTenHocSinh(string maHS)
        {
            try
            {
                string sql = "SELECT Ho, TenLot, Ten FROM HocSinh WHERE MaHS = @MaHS";
                DataTable dt = kn.LayDuLieu(sql, new string[] { "@MaHS" }, new object[] { maHS });
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    return $"{r["Ho"]} {r["TenLot"]} {r["Ten"]}";
                }
            }
            catch { }
            return "Không rõ"; // Trả về nếu không tìm thấy
        }
        // --- THAY THẾ TOÀN BỘ HÀM NÀY ---
        // --- THAY THẾ HÀM NÀY ---



        // Các hàm tiện ích (Helpers)

        private double ToDouble(object value)
        {
            double result;
            if (value == null || value == DBNull.Value || !double.TryParse(value.ToString(), out result))
                return 0;
            return result;
        }

        public class MyMenuRenderer : ToolStripProfessionalRenderer
        {
            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (e.Item.Selected || e.Item.Pressed)
                {
                    // Nền khi hover hoặc chọn
                    e.Graphics.FillRectangle(Brushes.SkyBlue, new Rectangle(Point.Empty, e.Item.Size));
                    e.Item.ForeColor = Color.White; // Chữ trắng khi chọn
                }
                else
                {
                    // Nền bình thường
                    e.Graphics.FillRectangle(Brushes.WhiteSmoke, new Rectangle(Point.Empty, e.Item.Size));
                    e.Item.ForeColor = Color.Black;
                }
            }
        }

        // Chức năng: Lớp bộ moon
        // Setup bảng nhập điểm (HK1, HK2) - Có TX, GK, CK

        // Gọi hàm này khi bấm menu "Lớp Bộ Môn"
        private void lớpBộMônToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

            AnTatCaPanel();
            pnlLopBoMon.Show();

            LoadDataLopBoMon_ComboBox();
            if (cboChonLopDay.SelectedValue != null)
            {
                LoadData_BoMon_TheoTab();
            }


        }
        private void tabBoMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData_BoMon_TheoTab();
        }
        private void cboChonLopDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData_BoMon_TheoTab();
            UpdateLabelTitle();
        }
        //Hiển thị tiêu đề danh sách bộ môn
        private void UpdateLabelTitle()
        {
            // Lấy tên môn học của GV
            string tenMon = this.monGiangDay;

            // Lấy tên lớp đang được chọn từ ComboBox
            string maLopFilter = cboChonLopDay.SelectedValue?.ToString() ?? "ALL";
            string tenLopHienThi = cboChonLopDay.Text; // Lấy TEXT hiển thị (ví dụ: "10A1" hoặc "Tất cả")

            string title = "";

            if (maLopFilter == "ALL")
            {
                // Trường hợp 1: Chọn "Tất cả"
                title = $"DANH SÁCH ĐIỂM MÔN {tenMon.ToUpper()} (TẤT CẢ LỚP)";
            }
            else
            {
                // Trường hợp 2: Chọn một lớp cụ thể
                title = $"DANH SÁCH ĐIỂM MÔN {tenMon.ToUpper()} LỚP {tenLopHienThi}";
            }

            // Cập nhật text cho Label
            // Giả định tên của Label là lblDSBm
            if (lblDSBM != null)
            {
                lblDSBM.Text = title;
            }
        }
        private void LoadDataLopBoMon_ComboBox()
        {
            try
            {
                // 1. Lấy danh sách lớp (Code SQL giữ nguyên)
                string sql = @"
            SELECT MaLop, 
                   CASE WHEN MaLop = @LopCN THEN MaLop + N' (Lớp CN)' ELSE MaLop END AS TenHienThi
            FROM ThoiKhoaBieu 
            WHERE MaGV = @MaGV
            GROUP BY MaLop
            ORDER BY MaLop";

                DataTable dtLopDay = kn.LayDuLieu(sql,
                    new string[] { "@MaGV", "@LopCN" },
                    new object[] { this.maGV, (object)this.lopChuNhiem ?? DBNull.Value });

                // 2. Thêm mục TẤT CẢ
                DataRow drAll = dtLopDay.NewRow();
                drAll["MaLop"] = "ALL";
                drAll["TenHienThi"] = "--- Tất cả học sinh ---";
                dtLopDay.Rows.InsertAt(drAll, 0);

                // === SỬA ĐOẠN NÀY (QUAN TRỌNG) ===

                // Bước 1: Ngắt kết nối dữ liệu cũ (để tránh lỗi)
                cboChonLopDay.DataSource = null;

                // Bước 2: Gán ValueMember và DisplayMember TRƯỚC
                cboChonLopDay.DisplayMember = "TenHienThi";
                cboChonLopDay.ValueMember = "MaLop";

                // Bước 3: Mới gán DataSource (Lúc này nó sẽ tự động kích hoạt sự kiện đúng)
                cboChonLopDay.DataSource = dtLopDay;

                // Bước 4: Chọn mục đầu tiên ("--- Tất cả ---")
                if (cboChonLopDay.Items.Count > 0)
                {
                    cboChonLopDay.SelectedIndex = 0;
                }
                // =================================
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách lớp: " + ex.Message);
            }
        }
        //Lớp bộ môn
        private void SetupGrid_NhapDiem(DataGridView dgv)
        {
            // BẮT BUỘC: Xóa sạch cột cũ và tắt chế độ sinh cột tự động
            dgv.Columns.Clear();
            dgv.AutoGenerateColumns = false;

            // Khởi tạo các thiết lập cơ bản
            dgv.ReadOnly = false;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // 2. CĂN GIỮA TIÊU ĐỀ (MiddleCenter)
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            // 1. CỘT HỌC SINH (3 CỘT)

            // 1a. Mã Học Sinh (Ẩn - Dùng để lưu khi cập nhật)
            dgv.Columns.Add("MaHS", "Mã HS");
            dgv.Columns["MaHS"].DataPropertyName = "MaHS";
            dgv.Columns["MaHS"].Width = 90;
            dgv.Columns["MaHS"].ReadOnly = true;
            dgv.Columns["MaHS"].Visible = true; // <-- BẮT BUỘC HIỂN THỊ

            // 1b. Họ Tên
            dgv.Columns.Add("HoTen", "Họ và Tên");
            dgv.Columns["HoTen"].DataPropertyName = "HoTen";
            dgv.Columns["HoTen"].ReadOnly = true;
            dgv.Columns["HoTen"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["HoTen"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            // 1c. Lớp
            dgv.Columns.Add("Lop", "Lớp");
            dgv.Columns["Lop"].DataPropertyName = "Lop";
            dgv.Columns["Lop"].Width = 100;
            dgv.Columns["Lop"].ReadOnly = true;
            dgv.Columns["Lop"].Visible = true; // <-- BẮT BUỘC HIỂN THỊ

            // 2. CỘT ĐIỂM (6 cột)
            string[] cols = { "DiemTX1", "DiemTX2", "DiemTX3", "DiemTX4", "DiemGK", "DiemCK" };
            string[] headers = { "Điểm TX1", "Điểm TX2", "Điểm TX3", "Điểm TX4", "Điểm GK", "Điểm CK" };

            for (int i = 0; i < cols.Length; i++)
            {
                // Thêm cột và gán DataPropertyName CHÍNH XÁC (Tên cột = Tên trong SQL)
                dgv.Columns.Add(cols[i], headers[i]);
                dgv.Columns[cols[i]].DataPropertyName = cols[i];
                dgv.Columns[cols[i]].Width = 100;
                dgv.Columns[cols[i]].DefaultCellStyle.Format = "0.##";
                dgv.Columns[cols[i]].DefaultCellStyle.NullValue = string.Empty;
            }

            // 3. Trung bình môn
            dgv.Columns.Add("TBM", "Điểm trung bình");
            dgv.Columns["TBM"].DataPropertyName = "TBM";
            dgv.Columns["TBM"].ReadOnly = true;
            dgv.Columns["TBM"].Width = 110;
            dgv.Columns["TBM"].DefaultCellStyle.BackColor = Color.LightYellow;
            dgv.Columns["TBM"].DefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            dgv.Columns["TBM"].DefaultCellStyle.Format = "N2";
        }
        private void tabBoMon_SelectedTabChanged(object sender, TabControlEventArgs e)
        {
            LoadData_BoMon_TheoTab();
        }
        private void SetupGrid_TongKetBM(DataGridView dgv)
        {
            dgv.ReadOnly = true; dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.Columns.Clear();
            dgv.AutoGenerateColumns = false;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // CĂN GIỮA TIÊU ĐỀ (MiddleCenter)
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Columns.Add("MaHS", "Mã HS"); dgv.Columns["MaHS"].Width = 100; dgv.Columns["MaHS"].DataPropertyName = "MaHS";
            dgv.Columns.Add("HoTen", "Họ và Tên"); dgv.Columns["HoTen"].DataPropertyName = "HoTen";
            dgv.Columns["HoTen"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["HoTen"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgv.Columns.Add("Lop", "Lớp"); dgv.Columns["Lop"].Width = 100; dgv.Columns["Lop"].DataPropertyName = "Lop";

            dgv.Columns.Add("TBHK1", "TB HK1"); dgv.Columns["TBHK1"].DataPropertyName = "TB_HK1";
            dgv.Columns.Add("TBHK2", "TB HK2"); dgv.Columns["TBHK2"].DataPropertyName = "TB_HK2";
            dgv.Columns.Add("TBCN", "Cả Năm");
            dgv.Columns["TBCN"].DataPropertyName = "TBCN"; // FIX: Đảm bảo DataPropertyName là TBCN
            dgv.Columns["TBCN"].DefaultCellStyle.Format = "N2";
            dgv.Columns["TBCN"].DefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            dgv.Columns["TBCN"].DefaultCellStyle.BackColor = Color.LightYellow;

            if (!dgv.Columns.Contains("NhanXet"))
            {
                dgv.Columns.Add("NhanXet", "Nhận xét");
                dgv.Columns["NhanXet"].DataPropertyName = "NhanXet";
                dgv.Columns["NhanXet"].ReadOnly = true;
                dgv.Columns["NhanXet"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgv.Columns["NhanXet"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            // --- THÊM CỘT NÚT ĐÁNH GIÁ ---
            if (!dgv.Columns.Contains("btnDanhGiaBM"))
            {
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                btn.Name = "btnDanhGiaBM";
                btn.HeaderText = "Thao tác";
                btn.Text = "📝 Đánh giá";
                btn.UseColumnTextForButtonValue = true;
                btn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                btn.Width = 150;
                dgv.Columns.Add(btn);
            }

        }
        private void LoadData_BoMon_TheoTab()
        {
            if (cboChonLopDay.SelectedValue == null) return;

            string maLopFilter = cboChonLopDay.SelectedValue.ToString();
            string maMon;
            if (!mapMonHoc.TryGetValue(this.monGiangDay, out maMon)) return;

            // 1. Xác định Học kỳ và GridView đang cần (Dùng SelectedIndex)
            int hk = tabBoMon.SelectedIndex + 1;
            DataGridView dgvHienTai = null;

            if (hk == 1) dgvHienTai = dgvHK1_BM;
            else if (hk == 2) dgvHienTai = dgvHK2_BM;
            else dgvHienTai = dgvCaNam_BM; // HK = 3 (Tổng kết)

            if (dgvHienTai == null)
            {
                // Lỗi này xảy ra khi bạn chưa đặt tên DGV chính xác trong Designer
                MessageBox.Show("Lỗi: Không tìm thấy DataGridView. Vui lòng kiểm tra lại tên controls (dgvHK1_BM, v.v.).", "Lỗi Cấu Trúc");
                return;
            }

            // 2. GỌI HÀM TẢI DỮ LIỆU
            if (hk < 3) // Học kỳ 1 và Học kỳ 2
            {
                LoadDiemChiTiet(hk, dgvHienTai, maMon, maLopFilter);
            }
            else
            {
                LoadTongKetNam(dgvHienTai, maMon, maLopFilter);
            }

            // 3. (Tùy chọn) Luôn cập nhật Bảng Tổng kết
            if (hk != 3) LoadTongKetNam(dgvCaNam_BM, maMon, maLopFilter);

            UpdateLabelTitle();
        }
        // CHỮ KÝ HÀM MỚI (CHỈ CÒN 4 THAM SỐ)
        // [CHỮ KÝ ĐÃ ĐƯỢC CHUẨN HÓA]
        private void LoadDiemChiTiet(int hk, DataGridView dgv, string maMon, string maLopFilter)
        {
            // [FIX]: Thêm kiểm tra NULL dứt điểm ngay từ đầu

            if (dgv == null) return;

            try

            {
                // 1. GỌI SETUP ĐỊNH NGHĨA CỘT TRƯỚC (Đây là nơi tạo ra các cột TX1...CK)
                SetupGrid_NhapDiem(dgv);
                // 2. Dựng điều kiện lọc Lớp (Chống lỗi trống trơn khi lọc)
                string dieuKienLop = (maLopFilter != "ALL")
                    ? $" AND hs.Lop = @MaLopFilter "
                    : $" AND hs.Lop IN (SELECT DISTINCT MaLop FROM THOIKHOABIEU WHERE MaGV = @MaGV) ";
                // 3. Câu truy vấn SQL
                string sql = $@"
                     SELECT hs.MaHS, (hs.Ho + ' ' + hs.TenLot + ' ' + hs.Ten) AS HoTen, hs.Lop,
                            d.DiemTX1, d.DiemTX2, d.DiemTX3, d.DiemTX4, d.DiemGK, d.DiemCK, 
                            CAST(d.TBM AS DECIMAL(10,2)) AS TBM
                     FROM HOCSINH hs
                     LEFT JOIN DIEM d ON hs.MaHS = d.MaHS AND d.MaMon = @MaMon AND d.HocKy = @HK
                     WHERE 1=1 {dieuKienLop} 
                     ORDER BY hs.Lop, hs.Ten";
                // 4. Khai báo và thực thi tham số (Sử dụng tham số an toàn)
                List<string> paramNames = new List<string> { "@MaMon", "@HK", "@MaGV" };
                List<object> paramValues = new List<object> { maMon, hk, this.maGV };
                if (maLopFilter != "ALL")
                {
                    paramNames.Add("@MaLopFilter");
                    paramValues.Add(maLopFilter);
                }
                DataTable dt = kn.LayDuLieu(sql, paramNames.ToArray(), paramValues.ToArray());
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải điểm chi tiết HK{hk}: {ex.Message}", "Lỗi Tải Điểm");
            }
        }
        // Đảm bảo phải có maLopFilter ở đây!
        private void LoadTongKetNam(DataGridView dgv, string maMon, string maLopFilter)
        {
            try
            {
                SetupGrid_TongKetBM(dgv);

                string dieuKienLop = "";
                if (maLopFilter != "ALL")
                {
                    dieuKienLop = $" AND hs.Lop = @MaLopFilter ";
                }
                else
                {
                    dieuKienLop = $" AND hs.Lop IN (SELECT DISTINCT MaLop FROM THOIKHOABIEU WHERE MaGV = @MaGV) ";
                }

                string sql = $@"
            SELECT hs.MaHS, (hs.Ho + ' ' + hs.TenLot + ' ' + hs.Ten) AS HoTen, hs.Lop,
                   CAST(d1.TBM AS DECIMAL(10,2)) AS TB_HK1,
                   CAST(d2.TBM AS DECIMAL(10,2)) AS TB_HK2,
                   CASE WHEN d1.TBM IS NOT NULL AND d2.TBM IS NOT NULL THEN 
                         CAST((d1.TBM + d2.TBM * 2) / 3 AS DECIMAL(10,2))
                   ELSE NULL END AS TBCN
            FROM HOCSINH hs
            LEFT JOIN DIEM d1 ON hs.MaHS = d1.MaHS AND d1.MaMon = @MaMon AND d1.HocKy = 1
            LEFT JOIN DIEM d2 ON hs.MaHS = d2.MaHS AND d2.MaMon = @MaMon AND d2.HocKy = 2
            LEFT JOIN GVBM_NhanXet nx ON nx.MaHS = hs.MaHS 
                                    AND nx.MaGV = @MaGV -- Lọc theo GV đang đăng nhập
                                    AND nx.MaMon = @MaMon -- Lọc theo môn đang xem
            WHERE 1=1 {dieuKienLop}
            ORDER BY hs.Lop, hs.Ten";

                // Khai báo và thực thi tham số (Tương tự LoadDiemChiTiet)
                List<string> paramNames = new List<string> { "@MaMon", "@MaGV" };
                List<object> paramValues = new List<object> { maMon, this.maGV };

                if (maLopFilter != "ALL")
                {
                    paramNames.Add("@MaLopFilter");
                    paramValues.Add(maLopFilter);
                }

                dgv.DataSource = kn.LayDuLieu(sql, paramNames.ToArray(), paramValues.ToArray());
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải bảng tổng kết: " + ex.Message); }
        }
        private void btnLuuDiemMonHoc_Click_2(object sender, EventArgs e)
        {
            int tabIndex = tabBoMon.SelectedIndex; // Index 0 = HK1, Index 1 = HK2, Index 2 = Tổng kết
            DataGridView dgvHienTai = null;
            int hocKy = tabIndex + 1;

            // ... (Phần xác định dgvHienTai và kiểm tra Index 2 giữ nguyên) ...
            if (tabIndex == 0)
            {
                dgvHienTai = dgvHK1_BM;
            }
            else if (tabIndex == 1)
            {
                dgvHienTai = dgvHK2_BM;
            }
            else
            {
                MessageBox.Show("Tab Tổng kết chỉ để xem!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maMon;
            if (!mapMonHoc.TryGetValue(this.monGiangDay, out maMon)) return;

            if (dgvHienTai == null) { MessageBox.Show("Lỗi: GridView không tồn tại."); return; }

            // --- CHỐT GIÁ TRỊ LƯỚI ---
            dgvHienTai.EndEdit();
            if (dgvHienTai.IsCurrentCellInEditMode) dgvHienTai.CommitEdit(DataGridViewDataErrorContexts.Commit);

            try
            {
                // [FIX]: Dùng danh sách để lưu trữ tên học sinh đã được cập nhật
                List<string> modifiedStudents = new List<string>();

                foreach (DataGridViewRow row in dgvHienTai.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["MaHS"].Value == null) continue;

                    string maHS = row.Cells["MaHS"].Value.ToString();
                    string hoTen = row.Cells["HoTen"].Value?.ToString() ?? "HS Khuyết Danh"; // Lấy tên học sinh an toàn

                    // Hàm lấy giá trị an toàn (giữ nguyên)
                    object GetVal(string col)
                    {
                        var v = row.Cells[col].Value;
                        if (v == null || string.IsNullOrWhiteSpace(v.ToString())) return DBNull.Value;
                        if (double.TryParse(v.ToString(), out double d)) return d;
                        return DBNull.Value;
                    }

                    // 3. Kiểm tra tồn tại (INSERT vs UPDATE) (giữ nguyên)
                    string check = $"SELECT COUNT(*) FROM DIEM WHERE MaHS='{maHS}' AND MaMon='{maMon}' AND HocKy={hocKy}";
                    int exist = Convert.ToInt32(kn.LayDuLieu(check).Rows[0][0]);

                    string sql = "";
                    bool executed = false;
                    if (exist > 0)
                    {
                        // UPDATE
                        sql = @"UPDATE DIEM SET DiemTX1=@p1, DiemTX2=@p2, DiemTX3=@p3, DiemTX4=@p4, DiemGK=@p5, DiemCK=@p6 
                       WHERE MaHS=@ma AND MaMon=@mon AND HocKy=@hk";
                        // KN.ThucThi là VOID, nên chỉ gọi, KHÔNG gán giá trị
                        kn.ThucThi(sql, new string[] { "@p1", "@p2", "@p3", "@p4", "@p5", "@p6", "@ma", "@mon", "@hk" },
                            new object[] { GetVal("DiemTX1"), GetVal("DiemTX2"), GetVal("DiemTX3"), GetVal("DiemTX4"), GetVal("DiemGK"), GetVal("DiemCK"), maHS, maMon, hocKy });
                        executed = true;
                    }
                    else
                    {
                        // INSERT (Chỉ Insert nếu có ít nhất 1 điểm được nhập)
                        if (GetVal("DiemGK") != DBNull.Value || GetVal("DiemCK") != DBNull.Value || GetVal("DiemTX1") != DBNull.Value)
                        {
                            sql = @"INSERT INTO DIEM (MaHS, MaMon, HocKy, NamHoc, DiemTX1, DiemTX2, DiemTX3, DiemTX4, DiemGK, DiemCK)
                           VALUES (@ma, @mon, @hk, '2024-2025', @p1, @p2, @p3, @p4, @p5, @p6)";
                            kn.ThucThi(sql, new string[] { "@ma", "@mon", "@hk", "@p1", "@p2", "@p3", "@p4", "@p5", "@p6" },
                                new object[] { maHS, maMon, hocKy, GetVal("DiemTX1"), GetVal("DiemTX2"), GetVal("DiemTX3"), GetVal("DiemTX4"), GetVal("DiemGK"), GetVal("DiemCK") });
                            executed = true;
                        }
                    }

                    // Chỉ thêm vào danh sách nếu lệnh SQL thực sự được thực thi
                    if (executed)
                    {
                        modifiedStudents.Add(hoTen);
                    }
                }

                // --- PHẦN HIỂN THỊ THÔNG BÁO (HIỆN TÊN HỌC SINH ĐÃ SỬA) ---
                if (modifiedStudents.Count > 0)
                {
                    MessageBox.Show("✅ Đã cập nhật điểm thành công.", "Hoàn tất lưu điểm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Giữ lại thông báo nếu không có thay đổi nào được ghi nhận
                    MessageBox.Show("🔔 Không có thay đổi nào được ghi nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Tải lại dữ liệu (Quan trọng)
                LoadData_BoMon_TheoTab();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi lưu: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvCaNam_BM_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = dgvCaNam_BM;

            if (e.RowIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "btnDanhGiaBM")
            {
                string maHS = dgv.Rows[e.RowIndex].Cells["MaHS"].Value.ToString();
                string maMon;
                if (!mapMonHoc.TryGetValue(this.monGiangDay, out maMon)) return; // Lấy mã môn GV dạy

                // 1. Lấy nhận xét cũ từ bảng mới
                string sqlGet = "SELECT ID, NoiDung FROM GVBM_NhanXet WHERE MaHS=@HS AND MaGV=@GV AND MaMon=@Mon";
                DataTable dtOld = kn.LayDuLieu(sqlGet, new string[] { "@HS", "@GV", "@Mon" }, new object[] { maHS, this.maGV, maMon });

                string nhanXetCu = (dtOld.Rows.Count > 0) ? dtOld.Rows[0]["NoiDung"].ToString() : "";
                int idCu = (dtOld.Rows.Count > 0) ? Convert.ToInt32(dtOld.Rows[0]["ID"]) : -1;

                // 2. Mở Form nhập liệu
                FormGVNhanXet frm = new FormGVNhanXet(nhanXetCu);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string nhanXetMoi = frm.KetQuaNhanXet;

                    // 3. Logic: UPDATE nếu ID có sẵn, INSERT nếu chưa
                    if (idCu != -1)
                    {
                        string sql = "UPDATE GVBM_NhanXet SET NoiDung = @NX, NgayTao = GETDATE() WHERE ID = @ID";
                        kn.ThucThi(sql, new string[] { "@NX", "@ID" }, new object[] { nhanXetMoi, idCu });
                    }
                    else
                    {
                        string sql = "INSERT INTO GVBM_NhanXet (MaHS, MaGV, MaMon, NoiDung) VALUES (@HS, @GV, @Mon, @ND)";
                        kn.ThucThi(sql, new string[] { "@HS", "@GV", "@Mon", "@ND" }, new object[] { maHS, this.maGV, maMon, nhanXetMoi });
                    }

                    // 4. Cập nhật lưới và thông báo (Nếu thành công)
                    dgv.Rows[e.RowIndex].Cells["NhanXet"].Value = nhanXetMoi;
                    MessageBox.Show("Đã lưu nhận xét!");
                }
            }
        }
        private void lịchGiảngDạyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCaPanel();
            pnlThoiKhoaBieu.Show();
            LoadDataThoiKhoaBieu();
        }
        // Gán sự kiện này vào DataGridView TKB (dgvTKB hoặc dgvTKB_GV)
        private void dgvTKB_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Gộp cột "Buổi" (Index 0)
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;

                // Nếu là dòng cuối cùng của nhóm Sáng (dòng 4) hoặc Chiều (dòng 9) thì vẽ lại đáy
                if (e.RowIndex == 4 || e.RowIndex == 9)
                {
                    e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;
                }

                // Vẽ nền và nội dung
                e.Handled = true;
                e.PaintBackground(e.CellBounds, true);

                // Chỉ vẽ chữ ở dòng giữa của nhóm (Dòng 2 cho Sáng, Dòng 7 cho Chiều)
                if (e.RowIndex == 2 || e.RowIndex == 7)
                {
                    string text = e.FormattedValue.ToString();
                    TextRenderer.DrawText(e.Graphics, text, e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }
        private void LoadDataThoiKhoaBieu()
        {
            lblTKB_GV.Text = $"Thời khóa biểu: {this.tenGiaoVien}";
            try
            {
                // [FIX SQL]: Loại bỏ cột T.Phong khỏi SELECT
                string sql = @"
            SELECT T.Thu, T.Tiet, T.Buoi, T.MaLop, M.TenMon 
            FROM THOIKHOABIEU T
            JOIN MONHOC M ON T.MaMon = M.MaMon
            WHERE T.MaGV = @MaGV";

                DataTable dtData = kn.LayDuLieu(sql, new string[] { "@MaGV" }, new object[] { this.maGV });

                // Cần đảm bảo dgvTKB_GV đã được khởi tạo
                if (dgvTKB_GV == null) return;

                HienThiTKB_GV(dtData, dgvTKB_GV);
                DinhDangTKB_GV(dgvTKB_GV);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải TKB: " + ex.Message); }
        }

        private void HienThiTKB_GV(DataTable dtData, DataGridView dgv)
        {
            dgv.DataSource = null; dgv.Columns.Clear();

            // Khởi tạo cấu trúc bảng (10 dòng: 5 Sáng, 5 Chiều)
            DataTable dtDisplay = new DataTable();
            dtDisplay.Columns.Add("Buổi", typeof(string));
            dtDisplay.Columns.Add("Tiết", typeof(string));
            dtDisplay.Columns.Add("Thứ 2"); dtDisplay.Columns.Add("Thứ 3"); dtDisplay.Columns.Add("Thứ 4");
            dtDisplay.Columns.Add("Thứ 5"); dtDisplay.Columns.Add("Thứ 6"); dtDisplay.Columns.Add("Thứ 7");

            for (int i = 1; i <= 5; i++) dtDisplay.Rows.Add("Sáng", i);
            for (int i = 1; i <= 5; i++) dtDisplay.Rows.Add("Chiều", i);

            foreach (DataRow dr in dtData.Rows)
            {
                try
                {
                    string thu = dr["Thu"].ToString();
                    int tiet = Convert.ToInt32(dr["Tiet"]);
                    string buoi = dr["Buoi"].ToString();

                    // [FIX C#]: Loại bỏ tham chiếu cột "Phong"
                    string noiDung = $"{dr["TenMon"]}\nLớp: {dr["MaLop"]}";

                    int rowIndex = (buoi == "Sáng") ? (tiet - 1) : (tiet + 4);
                    if (rowIndex >= 0 && rowIndex < 10 && dtDisplay.Columns.Contains(thu))
                        dtDisplay.Rows[rowIndex][thu] = noiDung;
                }
                catch { } // Giữ catch để bỏ qua các lỗi định dạng nếu thiếu dữ liệu
            }
            dgv.DataSource = dtDisplay;
        }

        private void DinhDangTKB_GV(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.Fixed3D;

            // Font chữ & Căn giữa
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Header cao và màu mè chút
            dgv.ColumnHeadersHeight = 40;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

            // Kẻ lưới
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.GridColor = Color.Gray;

            // Định dạng cột Buổi và Tiết
            if (dgv.Columns.Contains("Buổi"))
            {
                dgv.Columns["Buổi"].Width = 60;
                dgv.Columns["Buổi"].DefaultCellStyle.BackColor = Color.AliceBlue;
                dgv.Columns["Buổi"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            if (dgv.Columns.Contains("Tiết"))
            {
                dgv.Columns["Tiết"].Width = 40;
                dgv.Columns["Tiết"].DefaultCellStyle.BackColor = Color.AliceBlue;
            }

            // Tự động xuống dòng và giãn ô
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void xemĐánhGiáToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AnTatCaPanel();
            pnlXemDanhGia.Show();

            // Tải dữ liệu ngay khi mở panel
            LoadDataXemDanhGia();
        }
        private void LoadDataXemDanhGia()
        {
            try
            {
                // SỬA SQL: Lấy Ngày, Tên HS, Lớp, Nội dung
                string sql = @"
            SELECT 
                dg.NgayGui,
                (hs.Ho + ' ' + hs.TenLot + ' ' + hs.Ten) AS HoTenHS,
                hs.Lop,
                dg.NoiDung
            FROM DanhGiaGV dg
            JOIN HOCSINH hs ON dg.MaHS_Gui = hs.MaHS
            WHERE dg.MaGV_Nhan = @MaGV
            ORDER BY dg.NgayGui DESC"; // Tin mới nhất hiện lên đầu

                DataTable dt = kn.LayDuLieu(sql, new string[] { "@MaGV" }, new object[] { this.maGV });

                dgvXemDanhGia.DataSource = dt;

                // Gọi hàm trang trí
                SetupGrid_XemDanhGia(dgvXemDanhGia);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải đánh giá: " + ex.Message);
            }
        }
        private void SetupGrid_XemDanhGia(DataGridView dgv)
        {
            // 1. Cấu hình chung
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // QUAN TRỌNG: Tự động giãn chiều cao dòng để hiện hết chữ
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // 2. Header đẹp
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 40;

            // 3. Định dạng từng cột
            if (dgv.Columns.Contains("NgayGui"))
            {
                dgv.Columns["NgayGui"].HeaderText = "Ngày gửi";
                dgv.Columns["NgayGui"].Width = 200;
                dgv.Columns["NgayGui"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgv.Columns["NgayGui"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.Columns["NgayGui"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; // Cố định chiều rộng
            }

            if (dgv.Columns.Contains("HoTenHS"))
            {
                dgv.Columns["HoTenHS"].HeaderText = "Học sinh";
                dgv.Columns["HoTenHS"].Width = 250;
                dgv.Columns["HoTenHS"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                dgv.Columns["HoTenHS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.Columns["HoTenHS"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            }

            if (dgv.Columns.Contains("Lop"))
            {
                dgv.Columns["Lop"].HeaderText = "Lớp";
                dgv.Columns["Lop"].Width = 80;
                dgv.Columns["Lop"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.Columns["Lop"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            }

            if (dgv.Columns.Contains("NoiDung"))
            {
                dgv.Columns["NoiDung"].HeaderText = "Nội dung nhận xét";
                // Cột này để Fill (tự giãn hết phần còn lại)
                dgv.Columns["NoiDung"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgv.Columns["NoiDung"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.Columns["NoiDung"].DefaultCellStyle.Padding = new Padding(5); // Cách lề một chút cho dễ đọc
            }
        }

        private void thôngBáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCaPanel();
            pnlThongBao.Show();
            LoadDataThongBao();
        }
        private void dgvThongBao_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex == dgvThongBao.NewRowIndex)
                return;

            try
            {
                // Lấy giá trị 'DaXem' (bây giờ nó là kiểu INT 0 hoặc 1)
                int daXem = Convert.ToInt32(dgvThongBao.Rows[e.RowIndex].Cells["DaXem"].Value);

                // Nếu 'daXem' là 0 (CHƯA XEM)
                if (daXem == 0)
                {
                    // Đặt Font cho TOÀN BỘ DÒNG này là BOLD
                    e.CellStyle.Font = new Font(dgvThongBao.DefaultCellStyle.Font, FontStyle.Bold);
                }
                else
                {
                    // Đặt Font là REGULAR
                    e.CellStyle.Font = new Font(dgvThongBao.DefaultCellStyle.Font, FontStyle.Regular);
                }
            }
            catch (Exception)
            {
                // Bỏ qua lỗi
            }
        }
        private void LoadDataThongBao()
        {
            try
            {
                // SQL JOIN: Kết nối bảng KhieuNai với HocSinh để lấy tên người gửi
                // Lấy cả thông báo chung và khiếu nại riêng
                string sql = @"
                        -- 1. LẤY THÔNG BÁO CHUNG (Admin gửi)
                        SELECT 
                            ID AS ID_Goc,
                            NULL AS ID_KhieuNai,
                            TieuDe, 
                            NgayDang, 
                            NoiDung, 
                            N'Thông báo chung' AS Loai,
                            NULL AS NguoiGui,
                            1 AS DaXem 
                        FROM ThongBao
                        WHERE DoiTuongNhan = 'GV' OR DoiTuongNhan = 'CHUNG'
                        UNION ALL

                        -- 2. LẤY KHIẾU NẠI TỪ HỌC SINH (Gửi riêng cho GV này)
                        SELECT 
                            NULL AS ID_Goc,
                            kn.ID AS ID_KhieuNai,
                            N'Khiếu nại: ' + kn.LoaiKhieuNai AS TieuDe,
                            kn.NgayGui AS NgayDang, 
                            kn.NoiDung,
                            N'Khiếu nại HS' AS Loai,
                            (hs.Ho + ' ' + hs.TenLot + ' ' + hs.Ten + ' (' + kn.MaHS + ')') AS NguoiGui,
                            CAST(kn.DaXem AS INT) AS DaXem 
                        FROM KhieuNai kn
                        JOIN HOCSINH hs ON kn.MaHS = hs.MaHS
                        WHERE kn.MaGV_Nhan = @MaGV 
                          AND (kn.DaXoaGV = 0 OR kn.DaXoaGV IS NULL) -- Chỉ lấy tin chưa xóa

                        ORDER BY NgayDang DESC";

                DataTable dt = kn.LayDuLieu(sql, new string[] { "@MaGV" }, new object[] { this.maGV });
                dgvThongBao.DataSource = dt;

                // --- ĐỊNH DẠNG LẠI CỘT ---
                SetupGrid_ThongBao(dgvThongBao);
                ApplyConditionalFormatting(dgvThongBao); // Gọi hàm tô màu mới
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải thông báo: " + ex.Message); }
        }

        // Hàm phụ: Trang trí bảng thông báo
        private void SetupGrid_ThongBao(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.RowTemplate.Height = 35;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            // Ẩn các cột ID
            if (dgv.Columns.Contains("ID_Goc")) dgv.Columns["ID_Goc"].Visible = false;
            if (dgv.Columns.Contains("ID_KhieuNai")) dgv.Columns["ID_KhieuNai"].Visible = false;
            if (dgv.Columns.Contains("DaXem")) dgv.Columns["DaXem"].Visible = false;
            if (dgv.Columns.Contains("NoiDung")) dgv.Columns["NoiDung"].Visible = false; // Ẩn nội dung dài, click vào mới hiện

            // Đặt tên cột
            if (dgv.Columns.Contains("NgayDang")) { dgv.Columns["NgayDang"].HeaderText = "Ngày gửi"; dgv.Columns["NgayDang"].Width = 120; }
            if (dgv.Columns.Contains("Loai")) { dgv.Columns["Loai"].HeaderText = "Loại tin"; dgv.Columns["Loai"].Width = 120; }
            if (dgv.Columns.Contains("NguoiGui")) { dgv.Columns["NguoiGui"].HeaderText = "Người gửi"; dgv.Columns["NguoiGui"].Width = 180; }
            if (dgv.Columns.Contains("TieuDe")) { dgv.Columns["TieuDe"].HeaderText = "Tiêu đề"; dgv.Columns["TieuDe"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }


        }
        // Tô đậm tin chưa xem  
        private void ApplyConditionalFormatting(DataGridView dgv)
        {
            Font boldFont = new Font(dgv.DefaultCellStyle.Font, FontStyle.Bold);

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                // Lấy giá trị an toàn (Tránh NullReference)
                object loaiValue = row.Cells["Loai"].Value;
                object daXemValue = row.Cells["DaXem"].Value;

                // Kiểm tra an toàn và thực hiện tô màu
                if (loaiValue != DBNull.Value && loaiValue.ToString() == "Khiếu nại HS" &&
                    daXemValue != DBNull.Value && Convert.ToInt32(daXemValue) == 0)
                {
                    row.DefaultCellStyle.Font = boldFont;
                    row.DefaultCellStyle.ForeColor = Color.Red;
                }
            }
        }
        private void dgvThongBao_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvThongBao.Rows[e.RowIndex];
                string noiDung = row.Cells["NoiDung"].Value.ToString();
                string loai = row.Cells["Loai"].Value.ToString();

                // Hiển thị nội dung
                if (loai == "Khiếu nại HS")
                {
                    string nguoiGui = row.Cells["NguoiGui"].Value.ToString();
                    txtNoiDungThongBao.Text = $"TỪ: {nguoiGui}\r\n\r\nNỘI DUNG:\r\n{noiDung}";

                    // Đánh dấu Đã xem (nếu chưa xem)
                    if (Convert.ToInt32(row.Cells["DaXem"].Value) == 0)
                    {
                        int id = Convert.ToInt32(row.Cells["ID_KhieuNai"].Value);
                        kn.ThucThi("UPDATE KhieuNai SET DaXem = 1 WHERE ID = @ID", new string[] { "@ID" }, new object[] { id });

                        // Cập nhật giao diện (bỏ in đậm)
                        row.DefaultCellStyle.Font = new Font(dgvThongBao.Font, FontStyle.Regular);
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        row.Cells["DaXem"].Value = 1;

                        CheckForNewNotifications(); // Cập nhật lại số thông báo trên menu
                    }
                }
                else // Thông báo chung
                {
                    txtNoiDungThongBao.Text = noiDung;
                }
            }
            catch { }
        }
        //hiển thị thông báo chưa xem trên menu        
        private void CheckForNewNotifications()
        {
            try
            {
                string sql = "SELECT COUNT(*) FROM KhieuNai WHERE MaGV_Nhan = @MaGV AND DaXem = 0";
                DataTable dt = kn.LayDuLieu(sql, new string[] { "@MaGV" }, new object[] { this.maGV });

                int soKhieuNaiMoi = Convert.ToInt32(dt.Rows[0][0]);

                // SỬA TÊN Ở ĐÂY (dùng tên có dấu 'ô' và 'á')
                if (soKhieuNaiMoi > 0)
                {
                    thôngBáoToolStripMenuItem.Text = "🔔 Thông báo 🔴";
                }
                else
                {
                    // SỬA TÊN Ở ĐÂY
                    thôngBáoToolStripMenuItem.Text = "🔔 Thông báo";
                }
            }
            catch (Exception ex)
            {
                // SỬA TÊN Ở ĐÂY
                thôngBáoToolStripMenuItem.Text = "🔔 Thông báo";
            }
        }

        private void btnXoaTB_Click_1(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có chọn dòng nào không
            if (dgvThongBao.CurrentRow == null || dgvThongBao.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn thông báo cần xóa.", "Thông báo");
                return;
            }

            string loai = dgvThongBao.CurrentRow.Cells["Loai"].Value.ToString();
            string tieuDe = dgvThongBao.CurrentRow.Cells["TieuDe"].Value.ToString();

            // 1. Xử lý Xóa KHIẾU NẠI (Xóa mềm - Chỉ ẩn với GV)
            if (loai == "Khiếu nại HS")
            {
                if (MessageBox.Show($"Bạn muốn ẩn khiếu nại '{tieuDe}' khỏi danh sách?\n(Học sinh vẫn xem được trong lịch sử)", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvThongBao.CurrentRow.Cells["ID_KhieuNai"].Value);

                        // SỬA LỆNH SQL: UPDATE thay vì DELETE
                        string sql = "UPDATE KhieuNai SET DaXoaGV = 1 WHERE ID = @ID";
                        kn.ThucThi(sql, new string[] { "@ID" }, new object[] { id });

                        LoadDataThongBao(); // Tải lại danh sách
                        txtNoiDungThongBao.Clear();
                    }
                    catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
                }
            }
            // 2. Xử lý Xóa THÔNG BÁO CHUNG (Của Admin)
            else
            {
                // Thông báo chung thường không cho GV xóa (vì xóa là mất luôn cho mọi người), 
                // hoặc nếu xóa thì phải dùng bảng riêng. 
                // Ở đây tạm thời ta chỉ thông báo là không xóa được.
                MessageBox.Show("Đây là thông báo chung từ hệ thống, bạn không thể xóa.", "Thông báo");
            }
        }

        private void lớpChủNhiệmToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AnTatCaPanel();
            pnlLopChuNhiem.Show();
            LoadDataLopChuNhiem();
            LoadDanhSachKhoanPhiLopCN();

        }
        private void LoadDataLopChuNhiem()
        {
            try
            {
                // Lấy Ho, TenLot, Ten để ghép lại
                string sql = @"
            SELECT 
                MaHS AS [Mã Số],
                Ho AS [Họ], 
                TenLot AS [Tên Lót], 
                Ten AS [Tên], Lop AS [Lớp], GioiTinh AS [Giới tính], NgaySinh AS [Ngày sinh], 
                DiemTBCN AS [Điểm trung bình], XepLoai AS [Xếp loại], TinhTrang [Tình trạng] 
            FROM HOCSINH 
            WHERE Lop = @Lop
            ORDER BY Ten ASC, Ho ASC, TenLot ASC";

                DataTable dt = kn.LayDuLieu(sql, new string[] { "@Lop" }, new object[] { this.lopChuNhiem });

                // Tạo cột ghép Họ Tên (Quan trọng)               
                dgvLopChuNhiem.DataSource = dt;
                DinhDangBangLopCN(dgvLopChuNhiem);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải lớp CN: " + ex.Message); }
        }

        private void DinhDangBangLopCN(DataGridView dgv)
        {
            dgv.ReadOnly = true;

            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.Fixed3D;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.GridColor = Color.Black;

            // Header: Màu xanh đậm thống nhất
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeight = 45;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Dòng: Trắng xen kẽ Xanh nhạt
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255); // AliceBlue

            // Màu khi được chọn: LightSteelBlue (Nhẹ nhàng)
            dgv.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        }
        private void dgvLopChuNhiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex == dgvLopChuNhiem.NewRowIndex) return;

            try
            {
                DataGridViewRow row = dgvLopChuNhiem.Rows[e.RowIndex];

                // 1. ĐỌC DỮ LIỆU CƠ BẢN TỪ CÁC CỘT ĐÃ ALIAS
                string maHS = row.Cells["Mã Số"].Value?.ToString() ?? "";
                string ho = row.Cells["Họ"].Value?.ToString() ?? "";
                string tenLot = row.Cells["Tên Lót"].Value?.ToString() ?? "";
                string ten = row.Cells["Tên"].Value?.ToString() ?? "";
                string lop = row.Cells["Lớp"].Value?.ToString() ?? "";
                string gioiTinh = row.Cells["Giới tính"].Value?.ToString() ?? "";

                // 2. ĐỔ LÊN CÁC TEXTBOX CHI TIẾT
                txtMaHS.Text = maHS;
                txtTen.Text = $"{ho} {tenLot} {ten}".Replace("  ", " ").Trim(); ; // Ghép tên và đổ lên ô Họ và tên

                txtLop.Text = row.Cells["Lớp"].Value.ToString();
                txtGioiTinh.Text = row.Cells["Giới tính"].Value.ToString();

                txtMS.Text = maHS;
                txtHT.Text = $"{ho} {tenLot} {ten}".Replace("  ", " ").Trim();
                txtClass.Text = lop;
                txtGT.Text = gioiTinh;

                if (row.Cells["Ngày sinh"].Value != DBNull.Value)
                {
                    txtNgaySinh.Text = row.Cells["Ngày sinh"].FormattedValue.ToString();
                    txtNS.Text = txtNgaySinh.Text;
                }
                else

                {
                    txtNgaySinh.Text = "";
                    txtNS.Text = "";
                }



                // Lấy tên GVCN (Dùng biến đã load trong Form Load)
                // txtGVCN.Text = this.tenGiaoVien; // Giả sử tên GVCN là tên GV đăng nhập

                // 3. LOAD CHI TIẾT KHOẢN PHÍ VÀ ĐIỂM

                LoadDiemChiTiet_VaoGrid(maHS, 1, dgvHK1);
                LoadDiemChiTiet_VaoGrid(maHS, 2, dgvHK2);
                LoadTongKet_VaoGrid(maHS, dgvTongKet);
                LoadChiTietKhoanPhi_CN(maHS);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị chi tiết (Kiểm tra lại tên TextBox): " + ex.Message, "Lỗi CellClick");
            }
        }
        private void LoadDiemChiTiet_VaoGrid(string maHS, int hk, DataGridView dgv)
        {
            // [THÊM DÒNG NÀY] Nếu lưới chưa được tạo hoặc bị null thì thoát luôn, không làm gì cả
            if (dgv == null) return;

            try
            {
                string sql = $@"
                    SELECT 
                        m.TenMon, 
                        d.DiemTX1, d.DiemTX2, d.DiemTX3, d.DiemTX4, 
                        d.DiemGK, d.DiemCK, 
                        CAST(d.TBM AS DECIMAL(10,2)) AS TBM
                    FROM MONHOC m
                    LEFT JOIN DIEM d ON m.MaMon = d.MaMon AND d.MaHS = '{maHS}' AND d.HocKy = {hk}
                    WHERE m.MaMon NOT IN ('CC', 'SHCN') -- <--- LỌC Ở ĐÂY
                    ORDER BY m.MaMon";

                dgv.DataSource = kn.LayDuLieu(sql);

                // Định dạng lưới nhỏ
                dgv.ReadOnly = true;
                dgv.Columns.Clear();
                dgv.AutoGenerateColumns = false;
                dgv.AllowUserToAddRows = false;
                dgv.RowHeadersVisible = false;
                dgv.ColumnHeadersHeight = 40;
                dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // 1. Mã Môn (Ẩn - Dùng để lưu)
                dgv.Columns.Add("MaMon", "Mã");
                dgv.Columns["MaMon"].DataPropertyName = "MaMon";
                dgv.Columns["MaMon"].Visible = false;

                // 2. Tên Môn (Cố định bên trái)
                dgv.Columns.Add("TenMon", "Môn Học");
                dgv.Columns["TenMon"].DataPropertyName = "TenMon";
                dgv.Columns["TenMon"].Width = 120;
                dgv.Columns["TenMon"].ReadOnly = true; // Không cho sửa tên môn
                dgv.Columns["TenMon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                // 3. Các cột điểm (Cho phép nhập)
                string[] cols = { "DiemTX1", "DiemTX2", "DiemTX3", "DiemTX4", "DiemGK", "DiemCK" };
                string[] headers = { "TX1", "TX2", "TX3", "TX4", "GK", "CK" };

                for (int i = 0; i < cols.Length; i++)
                {
                    dgv.Columns.Add(cols[i], headers[i]);
                    dgv.Columns[cols[i]].DataPropertyName = cols[i];
                    dgv.Columns[cols[i]].Width = 45;
                    dgv.Columns[cols[i]].DefaultCellStyle.Format = "0.##"; // Hiện gọn (vd: 8.5)
                }

                // 4. Trung bình môn (Chỉ xem)
                dgv.Columns.Add("TBM", "T.Bình");
                dgv.Columns["TBM"].DataPropertyName = "TBM";
                dgv.Columns["TBM"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgv.Columns["TBM"].ReadOnly = true;
                dgv.Columns["TBM"].DefaultCellStyle.BackColor = Color.LightYellow;
                dgv.Columns["TBM"].DefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                dgv.Columns["TBM"].DefaultCellStyle.Format = "N2"; // 2 số thập phân
            }
            catch { }
        }
        private void SetupGrid_TongKet(DataGridView dgv)
        {
            // [FIX]: Luôn xóa cột cũ đi để vẽ lại, tránh lỗi nếu cột bị thay đổi cấu trúc
            dgv.ReadOnly = true;
            dgv.Columns.Clear();
            dgv.AutoGenerateColumns = false;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;
            dgv.ColumnHeadersHeight = 35;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.Columns.Add("TenMon", "Môn Học"); dgv.Columns["TenMon"].DataPropertyName = "TenMon"; dgv.Columns["TenMon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.Columns.Add("TBHK1", "TB HK1"); dgv.Columns["TBHK1"].DataPropertyName = "TB_HK1"; dgv.Columns["TBHK1"].DefaultCellStyle.Format = "N2";
            dgv.Columns.Add("TBHK2", "TB HK2"); dgv.Columns["TBHK2"].DataPropertyName = "TB_HK2"; dgv.Columns["TBHK2"].DefaultCellStyle.Format = "N2";

            dgv.Columns.Add("TBCN", "Cả Năm");
            dgv.Columns["TBCN"].DataPropertyName = "TBCN";
            dgv.Columns["TBCN"].DefaultCellStyle.Format = "N2";
            dgv.Columns["TBCN"].DefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            dgv.Columns["TBCN"].DefaultCellStyle.BackColor = Color.LightYellow;
        }
        private void LoadTongKet_VaoGrid(string maHS, DataGridView dgv)
        {
            if (dgv == null) return;
            try
            {
                // 1. [CRITICAL FIX]: GỌI HÀM SETUP TRƯỚC VÀ XÓA ĐOẠN ĐỊNH NGHĨA CỘT THỪA
                dgv.DataSource = null; // Xóa DataSource cũ

                // Đảm bảo cột đã được tạo trước khi đổ data (Hàm Setup sẽ lo việc Columns.Clear() )
                SetupGrid_TongKet(dgv);

                // 2. Lấy dữ liệu (SQL logic giữ nguyên)
                string sql = $@"
            SELECT m.TenMon, 
                   CAST(d1.TBM AS DECIMAL(10,2)) AS TB_HK1, 
                   CAST(d2.TBM AS DECIMAL(10,2)) AS TB_HK2,
                   CASE 
                       WHEN d1.TBM IS NOT NULL AND d2.TBM IS NOT NULL 
                       THEN CAST((d1.TBM + d2.TBM * 2) / 3.0 AS DECIMAL(10,2)) -- SỬ DỤNG 3.0 ĐỂ TRÁNH CHIA SỐ NGUYÊN
                       ELSE NULL 
                   END AS TBCN
            FROM MONHOC m
            LEFT JOIN DIEM d1 ON m.MaMon = d1.MaMon AND d1.MaHS = '{maHS}' AND d1.HocKy = 1
            LEFT JOIN DIEM d2 ON m.MaMon = d2.MaMon AND d2.MaHS = '{maHS}' AND d2.HocKy = 2
            WHERE m.MaMon NOT IN ('CC', 'SHCN')";



                DataTable dt = kn.LayDuLieu(sql);

                // 3. Đổ dữ liệu vào lưới
                dgv.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải bảng tổng kết: " + ex.Message);
            }
        }

        private void btnSuaThongTinHS_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaHS.Text)) return;

            // Mở form sửa với chế độ GVCN
            FormSua frm = new FormSua(txtMaHS.Text, kn, SuaDoiMode.GiaoVienEditDiem);

            frm.DuLieuDaCapNhat += () =>
            {
                // Tải lại dữ liệu sau khi sửa
                LoadDataLopChuNhiem(); // Tải lại danh sách lớn
                                       // Giả lập click lại vào dòng đó để cập nhật chi tiết
                                       // (Hoặc gọi lại các hàm LoadDiemChiTiet_VaoGrid)
            };
            frm.ShowDialog();
        }
        private void btnNhanXetGVCN_Click(object sender, EventArgs e)
        {
            // Giả định bạn đang chọn một học sinh trong dgvLopChuNhiem
            if (dgvLopChuNhiem.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một học sinh trong danh sách để đánh giá.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHS = dgvLopChuNhiem.CurrentRow.Cells["Mã số"].Value.ToString();
            string ho = dgvLopChuNhiem.CurrentRow.Cells["Họ"].Value?.ToString() ?? "";
            string tenLot = dgvLopChuNhiem.CurrentRow.Cells["Tên Lót"].Value?.ToString() ?? "";
            string ten = dgvLopChuNhiem.CurrentRow.Cells["Tên"].Value?.ToString() ?? "";

            // 1. Lấy nhận xét cũ từ CSDL (từ cột NhanXet của bảng HOCSINH)
            string sqlGet = $"SELECT NhanXet FROM HOCSINH WHERE MaHS = '{maHS}'";
            DataTable dt = kn.LayDuLieu(sqlGet);
            string nhanXetCu = (dt.Rows.Count > 0) ? dt.Rows[0]["NhanXet"].ToString() : "";
            string tenHS = $"{ho} {tenLot} {ten}".Replace("  ", " ").Trim();
            // 2. Mở Form nhập liệu (Dùng lại FormGVNhanXet đã dùng cho GVBM)
            FormGVNhanXet frm = new FormGVNhanXet(nhanXetCu);
            frm.Text = $"Nhận xét Hạnh kiểm/Ý thức cho học sinh: {tenHS}";

            if (frm.ShowDialog() == DialogResult.OK)
            {
                // 3. Cập nhật vào CSDL (UPDATE HOCSINH.NhanXet)
                string nhanXetMoi = frm.KetQuaNhanXet;

                // Lưu ý: Chỉ GVCN mới được phép ghi đè vào cột này
                string sqlUpdate = "UPDATE HOCSINH SET NhanXet = @NX WHERE MaHS = @Ma";
                kn.ThucThi(sqlUpdate, new string[] { "@NX", "@Ma" }, new object[] { nhanXetMoi, maHS });

                // 4. Cập nhật lưới hiển thị ngay lập tức (Nếu dgvLopChuNhiem có cột Nhận xét)
                if (dgvLopChuNhiem.Columns.Contains("NhanXet"))
                {
                    dgvLopChuNhiem.CurrentRow.Cells["NhanXet"].Value = nhanXetMoi;
                }

                MessageBox.Show($"✅ Đã cập nhật nhận xét thành công cho học sinh {tenHS}.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        // --- Tab Khoản phí ---
        private void btnCapNhatPhi_Click_1(object sender, EventArgs e)
        {
            // 1. Kiểm tra học sinh đang được chọn trong bảng lớp chủ nhiệm
            if (dgvLopChuNhiem.CurrentRow == null || dgvLopChuNhiem.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn một học sinh trong danh sách chính để sửa khoản phí.", "Thông báo");
                return;
            }

            string maHSDangChon = dgvLopChuNhiem.CurrentRow.Cells["Mã Số"].Value.ToString();

            // 2. Mở FormSua ở chế độ CHỈ SỬA PHÍ (GiaoVienEditPhi)
            FormSua frm = new FormSua(maHSDangChon, this.kn, SuaDoiMode.GiaoVienEditPhi);

            // 3. Đăng ký sự kiện: Tải lại DataGridView sau khi sửa xong
            frm.DuLieuDaCapNhat += () =>
            {
                // Tải lại danh sách lớn để cập nhật cột ĐTB/Xếp loại nếu cần (và phí)
                LoadDataLopChuNhiem();
                LoadDanhSachKhoanPhiLopCN();
            };

            frm.ShowDialog();
        }
        private void LoadChiTietKhoanPhi_CN(string maHS)
        {
            try
            {
                // 1. Lấy dữ liệu từ SQL
                string sql = $"SELECT * FROM KHOANPHI WHERE MaHS = '{maHS}' AND NamHoc = '2024-2025'";
                DataTable dt = kn.LayDuLieu(sql);
                CultureInfo ci = new CultureInfo("vi-VN");
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    // Danh sách để ghép thành câu Ghi chú
                    List<string> noiDungGhiChu = new List<string>();
                    double tongTienTinh = 0;

                    // --- A. HỌC PHÍ ---
                    bool daDongHP = (r["DaDong_HocPhi"] != DBNull.Value && Convert.ToBoolean(r["DaDong_HocPhi"]));
                    double tienHP = (r["HocPhi"] != DBNull.Value) ? Convert.ToDouble(r["HocPhi"]) : 600000;

                    if (daDongHP)
                    {
                        txtHocPhi.Text = "Đã đóng";
                        tongTienTinh += tienHP;
                        noiDungGhiChu.Add("Đã đóng Học phí");
                    }
                    else
                    {
                        txtHocPhi.Text = "Chưa đóng";
                        noiDungGhiChu.Add("Chưa đóng Học phí"); // Ghi rõ
                    }

                    // --- B. BHYT ---
                    bool daDongBHYT = (r["DaDong_BHYT"] != DBNull.Value && Convert.ToBoolean(r["DaDong_BHYT"]));
                    txtBHYT.Text = daDongBHYT ? "Đã đóng" : "Chưa đóng";

                    if (daDongBHYT && r["Thang_BHYT"] != DBNull.Value)
                    {
                        int soThang = Convert.ToInt32(r["Thang_BHYT"]);
                        txtSoThang.Text = soThang + " tháng";

                        noiDungGhiChu.Add($"Đã đóng BHYT ({soThang} tháng)");
                    }
                    else
                    {
                        txtSoThang.Text = "";
                        // SỬA DÒNG NÀY:
                        noiDungGhiChu.Add("Chưa đóng BHYT");
                    }

                    // --- C. BHTN ---
                    bool daDongBHTN = (r["DaDong_BHTN"] != DBNull.Value && Convert.ToBoolean(r["DaDong_BHTN"]));
                    txtBHTN.Text = daDongBHTN ? "Đã đóng" : "Chưa đóng";

                    if (daDongBHTN && r["Muc_BHTN"] != DBNull.Value)
                    {
                        int muc = Convert.ToInt32(r["Muc_BHTN"]);
                        string tenMuc = "Mức " + muc;
                        double tienBHTN = 0;

                        switch (muc)
                        {
                            case 1: tienBHTN = 110000; tenMuc = "Mức 1"; break;
                            case 2: tienBHTN = 165000; tenMuc = "Mức 2"; break;
                            case 3: tienBHTN = 220000; tenMuc = "Mức 3"; break;
                            case 4: tienBHTN = 275000; tenMuc = "Mức 4"; break;
                        }

                        txtLoaiBHTN.Text = tenMuc + $": {tienBHTN.ToString("N0")}";
                        tongTienTinh += tienBHTN;
                        noiDungGhiChu.Add($"Đã đóng BHTN ({tenMuc})");
                    }
                    else
                    {
                        txtLoaiBHTN.Text = "";
                        noiDungGhiChu.Add("Chưa đóng BHTN"); // Ghi rõ
                    }

                    // --- D. TỔNG TIỀN ---
                    if (dt.Columns.Contains("TongTien") && r["TongTien"] != DBNull.Value)
                        txtTongTien.Text = Convert.ToDouble(r["TongTien"]).ToString("c", ci);
                    else
                        txtTongTien.Text = tongTienTinh.ToString("c", ci);

                    // --- E. NGÀY ĐÓNG ---
                    txtNamHoc.Text = r["NamHoc"].ToString();
                    if (r.Table.Columns.Contains("NgayDong") && r["NgayDong"] != DBNull.Value)
                        txtNgayDong.Text = ((DateTime)r["NgayDong"]).ToString("dd/MM/yyyy");
                    else
                        txtNgayDong.Text = "";

                    // --- F. GHI CHÚ (SỬA LẠI THEO Ý BẠN) ---
                    // Ghép các câu lại, ngăn cách bằng dấu chấm phẩy
                    // Ví dụ: "Đã đóng Học phí; Chưa đóng BHYT; Chưa đóng BHTN."
                    txtGhiChu.Text = string.Join("; ", noiDungGhiChu) + ".";
                }
                else
                {
                    // Reset form
                    txtHocPhi.Text = "Chưa đóng";
                    txtTongTien.Text = "0 đ";
                    txtGhiChu.Text = "Chưa đóng Học phí; Chưa đóng BHYT; Chưa đóng BHTN.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải phí: " + ex.Message);
            }
        }


        private void LoadDanhSachKhoanPhiLopCN()
        {
            if (string.IsNullOrEmpty(this.lopChuNhiem))
            {
                dgvKhoanPhi.DataSource = null;
                return;
            }

            try
            {
                string namHoc = "2024-2025";

                // Sửa SQL: Bỏ STT, Tách cột Họ Tên, Dùng alias không dấu cho Ngày đóng, Load Thang_BHYT
                string sql = $@"
                SELECT 
                    hs.MaHS AS [Mã Số],
                    hs.Ho AS [Họ], 
                    hs.TenLot AS [Tên Lót], 
                    hs.Ten AS [Tên], 
                
                    -- [FIX 1]: Tính trực tiếp số tiền (600.000 hoặc 0)
                    (CASE WHEN kp.DaDong_HocPhi = 1 THEN kp.HocPhi ELSE 0 END) AS [Học Phí],
                
                    -- BHYT (Trạng thái và Số tháng)
                    (CASE WHEN kp.DaDong_BHYT = 1 THEN N'Đã đóng' ELSE N'Chưa' END) AS [Đóng BHYT], 
                    kp.Thang_BHYT AS [Số tháng BHYT], -- Cột Số tháng BHYT
                
                    -- BHTN
                    (CASE WHEN kp.DaDong_BHTN = 1 THEN N'Đã đóng' ELSE N'Chưa' END) AS [Đóng BHTN],
                    (CASE 
                        WHEN kp.Muc_BHTN = 1 THEN N'Mức 1: 110.000'
                        WHEN kp.Muc_BHTN = 2 THEN N'Mức 2: 165.000'
                        WHEN kp.Muc_BHTN = 3 THEN N'Mức 3: 220.000'
                        WHEN kp.Muc_BHTN = 4 THEN N'Mức 4: 275.000'
                        ELSE N''
                    END) AS [Mức đóng BHTN],
                
                    kp.NgayDong AS [Ngày đóng],
                    kp.TongTien AS [Tổng Tiền]
                
                FROM HOCSINH hs
                LEFT JOIN KHOANPHI kp ON hs.MaHS = kp.MaHS AND kp.NamHoc = '{namHoc}'
                WHERE hs.Lop = '{this.lopChuNhiem}'
                ORDER BY hs.Ten ASC, hs.TenLot ASC, hs.Ho ASC";

                DataTable dt = kn.LayDuLieu(sql);
                dgvKhoanPhi.DataSource = dt;

                // --- ĐỊNH DẠNG CUỐI CÙNG ---
                DinhDangBangLopCN(dgvKhoanPhi);

                // Định dạng cột (Tiền tệ và Ngày)
                if (dgvKhoanPhi.Columns.Contains("Học Phí")) dgvKhoanPhi.Columns["Học Phí"].DefaultCellStyle.Format = "N0";
                if (dgvKhoanPhi.Columns.Contains("Tổng Tiền")) dgvKhoanPhi.Columns["Tổng Tiền"].DefaultCellStyle.Format = "N0";
                if (dgvKhoanPhi.Columns.Contains("Ngày đóng"))
                {
                    dgvKhoanPhi.Columns["Ngày đóng"].DefaultCellStyle.Format = "dd/MM/yyyy";

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khoản phí: " + ex.Message, "Lỗi");
                dgvKhoanPhi.DataSource = null;
            }
        }
        //THÔNG TIN CÁ NHÂN
        private void thôngTinCáNhânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCaPanel();
            pnlThongTinCaNhan.Show();
            LoadThongTinGiaoVien();
        }
        private bool LoadThongTinGiaoVien()
        {
            try
            {
                // CÂU SQL MỚI:
                // Lấy thông tin từ bảng GiaoVien
                // Đồng thời tìm xem trong bảng LOP, có lớp nào mà GVCN là ông này không?
                string sql = @"
            SELECT 
                G.HoTen, 
                G.MonGiangDay, 
                G.SoDienThoai, 
                G.Email,
                (SELECT TOP 1 MaLop FROM LOP WHERE GVCN = G.MaGV) AS LopChuNhiem
            FROM GiaoVien G
            WHERE G.MaGV = @maGV";

                DataTable dt = kn.LayDuLieu(sql, new string[] { "@maGV" }, new object[] { this.maGV });

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    // 1. XỬ LÝ HỌ TÊN
                    // (Nếu bảng GiaoVien của bạn dùng HoTen gộp thì lấy HoTen)
                    if (dt.Columns.Contains("HoTen"))
                        this.tenGiaoVien = row["HoTen"].ToString();
                    else
                        this.tenGiaoVien = "Giáo viên";

                    // 2. XỬ LÝ MÔN
                    this.monGiangDay = row["MonGiangDay"].ToString();

                    // 3. XỬ LÝ LỚP CHỦ NHIỆM (Lấy từ kết quả subquery ở trên)
                    if (row["LopChuNhiem"] != DBNull.Value && !string.IsNullOrEmpty(row["LopChuNhiem"].ToString()))
                    {
                        this.lopChuNhiem = row["LopChuNhiem"].ToString();
                        txtLopChuNhiem.Text = this.lopChuNhiem;
                    }
                    else
                    {
                        this.lopChuNhiem = ""; // Không tìm thấy lớp nào -> Không chủ nhiệm
                        txtLopChuNhiem.Text = "Không";
                    }

                    // 4. GÁN LÊN GIAO DIỆN
                    txtMaGV.Text = this.maGV;
                    txtHoTen.Text = this.tenGiaoVien;
                    txtMonDay.Text = this.monGiangDay;

                    if (dt.Columns.Contains("SoDienThoai")) txtSoDienThoai.Text = row["SoDienThoai"].ToString();
                    if (dt.Columns.Contains("Email")) txtEmail.Text = row["Email"].ToString();

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin GV: " + ex.Message);
                return false;
            }
        }

        private void btnCapNhatThongTin_Click(object sender, EventArgs e)
        {
            try
            {
                // Dùng tên control txtSoDienThoai của bạn
                string sql = "UPDATE GiaoVien SET SoDienThoai = @SDT, Email = @Email WHERE MaGV = @MaGV";
                kn.ThucThi(sql, new string[] { "@SDT", "@Email", "@MaGV" },
                                new object[] { txtSoDienThoai.Text, txtEmail.Text, this.maGV });
                MessageBox.Show("Cập nhật thông tin cá nhân thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi");
            }
        }
        private void dgvLopChuNhiem_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvLopChuNhiem.CurrentRow == null) return;

            try
            {
                // 1. Lấy MaHS từ cột đầu tiên (hoặc cột Mã Số)
                // Dùng tên [Mã Số] vì bạn đã đặt alias như vậy
                string maHS = dgvLopChuNhiem.Rows[e.RowIndex].Cells["Mã Số"].Value?.ToString();

                if (string.IsNullOrEmpty(maHS)) return;

                // 2. Mở Form Xem Đánh Giá (FormXemNhanXetHS đã tạo ở bước trước)
                // [LƯU Ý]: Đảm bảo FormXemNhanXetHS đã được tạo
                XemDanhGiaHocSinh frm = new XemDanhGiaHocSinh(maHS, this.kn);
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở đánh giá: " + ex.Message, "Lỗi Hệ thống");
            }
        }
        private void pnlLopBoMon_Paint(object sender, PaintEventArgs e)
        {

        }

        private void báoCáoThốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem Form đã tồn tại và đang hiển thị chưa
            // Điều này giúp tránh việc mở nhiều cửa sổ báo cáo cùng lúc
            if (Application.OpenForms["ThongKeBaoCaoForm"] == null)
            {
                // 1. Khởi tạo Form báo cáo
                BaoCaoThongKe baoCaoForm = new BaoCaoThongKe();

                // 2. Gán tên Form (Quan trọng cho việc kiểm tra trùng lặp ở trên)
                baoCaoForm.Name = "ThongKeBaoCaoForm";

                // 3. (Tùy chọn) Thiết lập Form là Form con (MDI Child)
                // Nếu MainForm của bạn là MDI Container (isMdiContainer = true)
                // baoCaoForm.MdiParent = this; 

                // 4. Hiển thị Form
                baoCaoForm.Show();
            }
            else
            {
                // Nếu Form đã mở, đưa nó lên phía trước (Focus)
                Application.OpenForms["BaoCaoThongKe"].Focus();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;

            // Lấy tọa độ góc trên trái của nút so với màn hình
            Point screenPoint = pic.PointToScreen(Point.Empty);

            // Dịch chuyển điểm mục tiêu vào CHÍNH GIỮA nút (chiều ngang)
            screenPoint.X += pic.Width / 2;

            // Gọi Helper
            Helper.ToggleChatbot(screenPoint);
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void thoátToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát ứng dụng không?",
                              "Xác nhận thoát",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // Lệnh này sẽ đóng TOÀN BỘ ứng dụng, kể cả các form đang ẩn
                Application.Exit();
            }
        }

        private void đăngXuấtToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?",
                              "Xác nhận",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Bước 2: Ẩn Form hiện tại (FormGV) để tránh nhấp nháy
                this.Hide();

                // Bước 3: Khởi tạo lại Form Đăng nhập (Form2)
                FormDangNhap frmLogin = new FormDangNhap();

                // Bước 4: Hiển thị Form Đăng nhập
                frmLogin.Show();

                // (Lưu ý: Không dùng this.Close() ngay ở đây vì nếu FormGV là form chính, 
                // nó sẽ đóng luôn cả app. this.Hide() là an toàn nhất trong trường hợp này).
            }
        }
    }
}