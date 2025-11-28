using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyHocSinh
{
    public partial class FormHocSinh : Form
    {
        private string maHS;
        Ketnoi kn = new Ketnoi();
        private string lopCuaHocSinh;
        public FormHocSinh(string maHS)
        {
            InitializeComponent();
            this.maHS = maHS;
        }

        private void FormHocSinh_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHS)) { this.Close(); return; }

            try
            {
                LoadThongTinHocSinh();
                LoadThongTinKhoanPhi();

                // Load điểm HK1 mặc định
                LoadDiem_TheoKy(1, dgvHK1);

                // Gắn sự kiện chuyển tab (nếu chưa làm trong Designer)
                this.tabHocTap.SelectedIndexChanged += new EventHandler(this.tabHocTap_SelectedIndexChanged);


                AnTatCa();
                pnlChao.Show();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }

        }
        private void AnTatCa()
        {
            // Dùng tên panel bạn đã đặt

            pnlDiem.Hide();
            pnlKhoanPhi.Hide();
            pnlTKB.Hide();
            pnlGVBM.Hide();
            pnlLichSuKN.Hide();
            pnlThongBao.Hide();
            pnlChao.Hide();
        }
        //tạo hàm lấy tên giáo viên chủ nhiệm
        private string LayTenGVCN(string maLop)
        {
            try
            {
                // SỬA SQL: Lấy tên GV từ bảng GIAOVIEN thông qua bảng LOP
                // (Kết nối LOP.GVCN với GiaoVien.MaGV)
                string sql = @"
                    SELECT G.HoTen 
                    FROM GiaoVien G 
                    JOIN LOP L ON G.MaGV = L.GVCN 
                    WHERE L.MaLop = @maLop";

                DataTable dt = kn.LayDuLieu(sql, new string[] { "@maLop" }, new object[] { maLop });

                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0]["HoTen"].ToString();
                }
                return "Chưa phân công";
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }
        private void xemĐiểmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCa();
            pnlDiem.Show();
            pnlDiem.BringToFront();

            // [QUAN TRỌNG] Nạp dữ liệu ngay lập tức cho Tab đang mở
            // Không chờ sự kiện SelectedIndexChanged nữa vì nó hay bị lỗi khi ẩn Panel
            if (tabHocTap.SelectedTab == tabHocTap.TabPages[0])
                LoadDiem_TheoKy(1, dgvHK1);
            else if (tabHocTap.SelectedTab == tabHocTap.TabPages[1])
                LoadDiem_TheoKy(2, dgvHK2);
            else
                LoadDiem_TongKet();
        }
        private void LoadThongTinHocSinh()
        {
            string sql = "SELECT * FROM HocSinh WHERE MaHS = @maHS";
            DataTable dt = kn.LayDuLieu(sql, new string[] { "@maHS" }, new object[] { this.maHS });

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                // Hiển thị tên (dùng label1 như trong ảnh của bạn)
                lblHS.Text = $"Học sinh: {$"{row["Ho"]} {row["TenLot"]} {row["Ten"]}"}";
                txtHoTen.Text = $"{row["Ho"]} {row["TenLot"]} {row["Ten"]}";

                this.lopCuaHocSinh = row["Lop"].ToString();//lấy thời khóa biểu

                // === Tải GroupBox "Thông tin" ===
                txtMaHS.Text = row["MaHS"].ToString();
                txtLop.Text = row["Lop"].ToString();
                txtGioiTinh.Text = row["GioiTinh"].ToString();
                txtLoai.Text = row["XepLoai"].ToString();
                // Định dạng ngày sinh
                string tenGV = LayTenGVCN(this.lopCuaHocSinh);
                // 2. Gán tên vào TextBox
                txtGVCN.Text = tenGV;
                if (row["NgaySinh"] != DBNull.Value)
                {
                    txtNgaySinh.Text = ((DateTime)row["NgaySinh"]).ToString("dd/MM/yyyy");
                }
                //gbTTCN Diem
                txtTen.Text = $"{row["Ho"]} {row["TenLot"]} {row["Ten"]}";
                txtMa.Text = row["MaHS"].ToString();
                txtLopHS.Text = row["Lop"].ToString();
                txtGT.Text = row["GioiTinh"].ToString();
                txtXepLoai.Text = row["XepLoai"].ToString();
                if (row["NgaySinh"] != DBNull.Value)
                {
                    txtDate.Text = ((DateTime)row["NgaySinh"]).ToString("dd/MM/yyyy");
                }
                txtChuNhiem.Text = tenGV;
                //gbThongTinCaNhan BoMon
                txtHT.Text = $"{row["Ho"]} {row["TenLot"]} {row["Ten"]}";
                txtMaSo.Text = row["MaHS"].ToString();
                txtClass.Text = row["Lop"].ToString();
                txtGTinh.Text = row["GioiTinh"].ToString();
                txtXL.Text = row["XepLoai"].ToString();
                if (row["NgaySinh"] != DBNull.Value)
                {
                    txtNS.Text = ((DateTime)row["NgaySinh"]).ToString("dd/MM/yyyy");
                }
                txtGVien.Text = tenGV;
                //gb caNhan TKB
                txtName.Text = $"{row["Ho"]} {row["TenLot"]} {row["Ten"]}";
                txtMSo.Text = row["MaHS"].ToString();
                txtLopHoc.Text = row["Lop"].ToString();
                txtGioiT.Text = row["GioiTinh"].ToString();
                txtHocLuc.Text = row["XepLoai"].ToString();
                if (row["NgaySinh"] != DBNull.Value)
                {
                    txtNgayS.Text = ((DateTime)row["NgaySinh"]).ToString("dd/MM/yyyy");
                }
                txtGVCNhiem.Text = tenGV; // Hiển thị lớp làm giáo viên chủ nhiệm

            }
            else
            {
                MessageBox.Show("Không tìm thấy dữ liệu điểm của học sinh này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // 2. PHẦN HIỂN THỊ ĐIỂM (TAB CONTROL) - CODE MỚI
        // =============================================================

        // Sự kiện khi bấm chuyển Tab
        private void tabHocTap_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tùy vào Tab nào đang mở để load dữ liệu tương ứng
            if (tabHocTap.SelectedTab == tabHocTap.TabPages[0]) // Tab HK1
                LoadDiem_TheoKy(1, dgvHK1);
            else if (tabHocTap.SelectedTab == tabHocTap.TabPages[1]) // Tab HK2
                LoadDiem_TheoKy(2, dgvHK2);
            else // Tab Tổng kết
                LoadDiem_TongKet();
        }

        // Hàm tải điểm chi tiết (HK1, HK2)
        private void LoadDiem_TheoKy(int hk, DataGridView dgv)
        {
            try
            {
                // 1. Gọi hàm định dạng của bạn trước
                SetupGrid_ChiTiet(dgv);

                // 2. Lấy dữ liệu (Tên cột AS ... phải khớp DataPropertyName bạn đã đặt)
                string sql = $@"
            SELECT 
                m.MaMon, -- Cột này để khớp với cột ẩn MaMon của bạn
                m.TenMon, 
                d.DiemTX1, d.DiemTX2, d.DiemTX3, d.DiemTX4, 
                d.DiemGK, d.DiemCK, 
                CAST(d.TBM AS DECIMAL(10,2)) AS TBM
            FROM MONHOC m
            LEFT JOIN DIEM d ON m.MaMon = d.MaMon AND d.MaHS = '{this.maHS}' AND d.HocKy = {hk}
            WHERE m.MaMon NOT IN ('CC', 'SHCN') -- Loại bỏ môn rác
            ORDER BY m.MaMon";

                DataTable dt = kn.LayDuLieu(sql);

                // 3. Gán dữ liệu
                dgv.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải điểm: " + ex.Message); }
        }

        // Hàm tải điểm tổng kết năm
        private void LoadDiem_TongKet()
        {
            try
            {
                // 1. Gọi hàm định dạng của bạn
                SetupGrid_TongKet(dgvCaNam);

                // 2. Lấy dữ liệu tính toán
                string sql = $@"
            SELECT 
                m.TenMon, 
                CAST(d1.TBM AS DECIMAL(10,2)) AS TB_HK1, 
                CAST(d2.TBM AS DECIMAL(10,2)) AS TB_HK2,
                CASE 
                    WHEN d1.TBM IS NOT NULL AND d2.TBM IS NOT NULL THEN 
                        CAST((d1.TBM + d2.TBM * 2) / 3 AS DECIMAL(10,2))
                    ELSE NULL 
                END AS TB_CaNam
            FROM MONHOC m
            LEFT JOIN DIEM d1 ON m.MaMon = d1.MaMon AND d1.MaHS = '{this.maHS}' AND d1.HocKy = 1
            LEFT JOIN DIEM d2 ON m.MaMon = d2.MaMon AND d2.MaHS = '{this.maHS}' AND d2.HocKy = 2
            WHERE m.MaMon NOT IN ('CC', 'SHCN')";

                // 3. Gán dữ liệu
                dgvCaNam.DataSource = kn.LayDuLieu(sql);
            }
            catch { }
        }

        // --- CÁC HÀM TRANG TRÍ GRIDVIEW (CHO ĐẸP) ---

        private void SetupGrid_ChiTiet(DataGridView dgv)
        {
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
            dgv.Columns["TenMon"].Width = 180;
            dgv.Columns["TenMon"].ReadOnly = true; // Không cho sửa tên môn
            dgv.Columns["TenMon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // 3. Các cột điểm (Cho phép nhập)
            string[] cols = { "DiemTX1", "DiemTX2", "DiemTX3", "DiemTX4", "DiemGK", "DiemCK" };
            string[] headers = { "Điểm TX1", "Điểm TX2", "Điểm TX3", "Điểm TX4", "Điểm GK", "Điểm CK" };

            for (int i = 0; i < cols.Length; i++)
            {
                dgv.Columns.Add(cols[i], headers[i]);
                dgv.Columns[cols[i]].DataPropertyName = cols[i];
                dgv.Columns[cols[i]].Width = 100;
                dgv.Columns[cols[i]].DefaultCellStyle.Format = "0.##"; // Hiện gọn (vd: 8.5)
            }

            // 4. Trung bình môn (Chỉ xem)
            dgv.Columns.Add("TBM", "Điểm trunh bình");
            dgv.Columns["TBM"].DataPropertyName = "TBM";
            dgv.Columns["TBM"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgv.Columns["TBM"].ReadOnly = true;
            dgv.Columns["TBM"].DefaultCellStyle.BackColor = Color.LightYellow;
            dgv.Columns["TBM"].DefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            dgv.Columns["TBM"].DefaultCellStyle.Format = "N2"; // 2 số thập phân
        }
        private void SetupGrid_TongKet(DataGridView dgv)
        {
            dgv.Columns.Clear();
            dgv.AutoGenerateColumns = false;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;
            dgv.ColumnHeadersHeight = 35;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.Columns.Add("TenMon", "Môn Học"); dgv.Columns["TenMon"].DataPropertyName = "TenMon"; dgv.Columns["TenMon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns.Add("TBHK1", "Trung bình HK1"); dgv.Columns["TBHK1"].DataPropertyName = "TB_HK1"; dgv.Columns["TBHK1"].DefaultCellStyle.Format = "N2";
            dgv.Columns.Add("TBHK2", "Trung bình HK2"); dgv.Columns["TBHK2"].DataPropertyName = "TB_HK2"; dgv.Columns["TBHK2"].DefaultCellStyle.Format = "N2";

            dgv.Columns.Add("TBCN", "Trung Bình Cả Năm");
            dgv.Columns["TBCN"].DataPropertyName = "TB_CaNam";
            dgv.Columns["TBCN"].DefaultCellStyle.Format = "N2";
            dgv.Columns["TBCN"].DefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            dgv.Columns["TBCN"].DefaultCellStyle.BackColor = Color.LightYellow;
        }


        private void khoảnPhíToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCa();
            pnlKhoanPhi.Show();
        }
        private void LoadThongTinKhoanPhi()
        {
            try
            {
                // 1. Lấy dữ liệu từ SQL
                string sql = "SELECT * FROM KHOANPHI WHERE MaHS = @maHS AND NamHoc = '2024-2025'";
                DataTable dt = kn.LayDuLieu(sql, new string[] { "@maHS" }, new object[] { this.maHS });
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

        private void thờiKhóaBiểuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCa();
            pnlTKB.Show();

            // Gọi hàm tải dữ liệu 
            LoadDataThoiKhoaBieu();
        }
        private void DinhDangTKB(DataGridView dgv)
        {
            // Cấu hình chung
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.Fixed3D;

            // Font chữ & Căn giữa
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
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
        // 1. Hàm lấy dữ liệu (Bỏ T.Phong)
        private void LoadDataThoiKhoaBieu()
        {
            if (string.IsNullOrEmpty(this.lopCuaHocSinh)) return;
            lblTKB.Text = $"Thời khóa biểu lớp: {this.lopCuaHocSinh}";

            try
            {
                string sql = @"
            SELECT T.Thu, T.Tiet, T.Buoi, M.TenMon, G.HoTen AS TenGV
            FROM THOIKHOABIEU T
            JOIN MONHOC M ON T.MaMon = M.MaMon
            JOIN GIAOVIEN G ON T.MaGV = G.MaGV
            WHERE T.MaLop = @MaLop";

                DataTable dtData = kn.LayDuLieu(sql, new string[] { "@MaLop" }, new object[] { this.lopCuaHocSinh });

                HienThiTKB(dtData, dgvTKB);
                DinhDangTKB(dgvTKB);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải TKB: " + ex.Message); }
        }

        // 2. Hàm hiển thị (Bỏ hiện Phòng)
        private void HienThiTKB(DataTable dtData, DataGridView dgv)
        {
            dgv.DataSource = null; dgv.Columns.Clear();

            DataTable dtDisplay = new DataTable();
            dtDisplay.Columns.Add("Buổi", typeof(string));
            dtDisplay.Columns.Add("Tiết", typeof(string));
            dtDisplay.Columns.Add("Thứ 2"); dtDisplay.Columns.Add("Thứ 3"); dtDisplay.Columns.Add("Thứ 4");
            dtDisplay.Columns.Add("Thứ 5"); dtDisplay.Columns.Add("Thứ 6"); dtDisplay.Columns.Add("Thứ 7");

            for (int i = 1; i <= 5; i++) dtDisplay.Rows.Add("Sáng", i.ToString());
            for (int i = 1; i <= 5; i++) dtDisplay.Rows.Add("Chiều", i.ToString());

            foreach (DataRow dr in dtData.Rows)
            {
                try
                {
                    string thu = dr["Thu"].ToString();
                    int tiet = Convert.ToInt32(dr["Tiet"]);
                    string buoi = dr["Buoi"].ToString();

                    // SỬA Ở ĐÂY: Chỉ hiện Tên Môn và Tên GV
                    string noiDung = $"{dr["TenMon"]}\n({dr["TenGV"]})";

                    int rowIndex = (buoi == "Sáng") ? (tiet - 1) : (tiet + 4);

                    if (rowIndex >= 0 && rowIndex < 10 && dtDisplay.Columns.Contains(thu))
                        dtDisplay.Rows[rowIndex][thu] = noiDung;
                }
                catch { }
            }
            dgv.DataSource = dtDisplay;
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

        private void giáoViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCa();
            pnlGVBM.Show();
            LoadDataGVBM();
        }
        private void LoadDataGVBM()
        {
            try
            {
                // SỬA SQL: Thêm điều kiện "AND T.MaMon NOT IN ('CC', 'SHCN')"
                string sql = @"
                    SELECT DISTINCT 
                        G.MaGV, 
                        G.HoTen, 
                        M.TenMon, 
                        G.SoDienThoai, 
                        G.Email,
                        CASE 
                            WHEN G.MaGV = (SELECT GVCN FROM LOP WHERE MaLop = @MaLop) THEN N'GVCN' 
                            ELSE N'' 
                        END AS GhiChu
                    FROM THOIKHOABIEU T
                    JOIN GIAOVIEN G ON T.MaGV = G.MaGV
                    JOIN MONHOC M ON T.MaMon = M.MaMon
                    WHERE T.MaLop = @MaLop
                      AND T.MaMon NOT IN ('CC', 'SHCN') -- <--- LỌC BỎ CHÀO CỜ & SHCN TẠI ĐÂY
                    ORDER BY G.MaGV ASC";

                DataTable dt = kn.LayDuLieu(sql, new string[] { "@MaLop" }, new object[] { this.lopCuaHocSinh });
                dgvGVBM.DataSource = dt;

                DinhDangBangGV(dgvGVBM);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải DS Giáo viên: " + ex.Message); }
        }
        private void DinhDangBangGV(DataGridView dgv)
        {
            // Reset
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 35;

            // Header Xanh
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 40;

            // Cột dữ liệu
            if (dgv.Columns.Contains("MaGV")) { dgv.Columns["MaGV"].HeaderText = "Mã GV"; dgv.Columns["MaGV"].Width = 90; dgv.Columns["MaGV"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; }
            if (dgv.Columns.Contains("HoTen")) { dgv.Columns["HoTen"].HeaderText = "Họ và Tên"; dgv.Columns["HoTen"].Width = 200; dgv.Columns["HoTen"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; }
            if (dgv.Columns.Contains("TenMon")) { dgv.Columns["TenMon"].HeaderText = "Môn Dạy"; dgv.Columns["TenMon"].Width = 140; dgv.Columns["TenMon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; }
            if (dgv.Columns.Contains("SoDienThoai")) { dgv.Columns["SoDienThoai"].HeaderText = "SĐT"; dgv.Columns["SoDienThoai"].Width = 140; dgv.Columns["SoDienThoai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; }

            if (dgv.Columns.Contains("Email")) { dgv.Columns["Email"].HeaderText = "Email"; dgv.Columns["Email"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; }

            // Cột Ghi chú (GVCN)
            if (dgv.Columns.Contains("GhiChu"))
            {
                dgv.Columns["GhiChu"].HeaderText = "Ghi chú";
                dgv.Columns["GhiChu"].Width = 100;
                dgv.Columns["GhiChu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv.Columns["GhiChu"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

            // --- THÊM CỘT NÚT ĐÁNH GIÁ ---
            if (!dgv.Columns.Contains("btnDanhGia"))
            {
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                btn.Name = "btnDanhGia";
                btn.HeaderText = "Thao tác";
                btn.Text = "⭐ Đánh giá";
                btn.UseColumnTextForButtonValue = true;
                btn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                btn.Width = 150;
                dgv.Columns.Add(btn);
            }

            // --- TÔ MÀU GVCN (Vàng) ---
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["GhiChu"].Value?.ToString() == "GVCN")
                {
                    row.Cells["GhiChu"].Style.BackColor = Color.Yellow;
                    row.Cells["GhiChu"].Style.ForeColor = Color.Red;
                }
            }
        }

        private void dgvGVBM_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvGVBM.Columns[e.ColumnIndex].Name == "btnDanhGia")
            {
                string maGV = dgvGVBM.Rows[e.RowIndex].Cells["MaGV"].Value.ToString();
                string tenGV = dgvGVBM.Rows[e.RowIndex].Cells["HoTen"].Value.ToString();

                // Mở Form Đánh Giá
                DanhGiaGV frm = new DanhGiaGV(this.maHS, maGV, tenGV);
                frm.ShowDialog();
            }
        }
        // HÀM LẤY MÃ GVCN (Dùng để gửi khiếu nại)
        private string LayMaGVCN(string maLop)
        {
            try
            {
                // Truy vấn bảng LOP để lấy cột GVCN
                string sql = "SELECT GVCN FROM LOP WHERE MaLop = @MaLop";

                DataTable dt = kn.LayDuLieu(sql, new string[] { "@MaLop" }, new object[] { maLop });

                if (dt.Rows.Count > 0 && dt.Rows[0]["GVCN"] != DBNull.Value)
                {
                    return dt.Rows[0]["GVCN"].ToString(); // Trả về mã GV (VD: GV001)
                }
                return ""; // Không tìm thấy hoặc chưa phân công
            }
            catch (Exception ex)
            {
                // MessageBox.Show("Lỗi lấy GVCN: " + ex.Message); // Bật lên nếu muốn debug
                return "";
            }
        }
        private void btnKhieuNai_Click(object sender, EventArgs e)
        {
            string maGVCN = LayMaGVCN(this.lopCuaHocSinh);

            // Mở form khiếu nại
            // Loại là "Điểm" để GVCN biết đường xử lý
            GuiKhieuNai f = new GuiKhieuNai(this.maHS, maGVCN, "Điểm");
            f.ShowDialog();
        }

        private void lịchSửHoạtĐộngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCa();
            pnlLichSuKN.Show();
            LoadLichSuHoatDong();
        }
        private void LoadLichSuHoatDong()
        {
            try
            {
                string sql = @"
            -- PHẦN 1: KHIẾU NẠI
            SELECT 
                ID AS ID_Goc,
                'KN' AS Loai_Goc,
                NgayGui,
                N'Khiếu nại: ' + ISNULL(LoaiKhieuNai, 'Chung') AS HoatDong,
                NoiDung,
                CASE WHEN DaXem = 1 THEN N'GVCN Đã xem' ELSE N'Chưa xem' END AS TrangThai
            FROM KhieuNai
            WHERE MaHS = @MaHS

            UNION ALL

            -- PHẦN 2: ĐÁNH GIÁ GIÁO VIÊN
            SELECT 
                dg.ID AS ID_Goc,
                'DG' AS Loai_Goc,
                dg.NgayGui,
                N'Đánh giá GV: ' + ISNULL(gv.HoTen, 'Giáo viên') AS HoatDong,
                dg.NoiDung,
                N'Đã gửi' AS TrangThai
            FROM DanhGiaGV dg
            LEFT JOIN GiaoVien gv ON dg.MaGV_Nhan = gv.MaGV
            WHERE dg.MaHS_Gui = @MaHS
            
            ORDER BY NgayGui DESC"; // Mới nhất lên đầu

                DataTable dt = kn.LayDuLieu(sql, new string[] { "@MaHS" }, new object[] { this.maHS });
                dgvLichSuKN.DataSource = dt;

                // --- Cấu hình ComboBox Lọc ---
                if (cboLoc.Items.Count == 0)
                {
                    cboLoc.Items.AddRange(new string[] { "Tất cả", "Khiếu nại", "Đánh giá" });
                    cboLoc.SelectedIndex = 0;
                }

                // Gọi hàm định dạng
                DinhDangBangLichSu(dgvLichSuKN);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử: " + ex.Message);
            }
        }
        private void DinhDangBangLichSu(DataGridView dgv)
        {
            // Cấu hình chung
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;

            // Màu sắc và Font chữ
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.RowTemplate.Height = 35;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            // ẨN CÁC CỘT KỸ THUẬT
            if (dgv.Columns.Contains("ID_Goc")) dgv.Columns["ID_Goc"].Visible = false;
            if (dgv.Columns.Contains("Loai_Goc")) dgv.Columns["Loai_Goc"].Visible = false;

            // Chỉnh độ rộng và tiêu đề
            if (dgv.Columns.Contains("NgayGui"))
            {
                dgv.Columns["NgayGui"].HeaderText = "Ngày gửi";
                dgv.Columns["NgayGui"].Width = 180;
                dgv.Columns["NgayGui"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgv.Columns["NgayGui"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgv.Columns.Contains("HoatDong"))
            {
                dgv.Columns["HoatDong"].HeaderText = "Hoạt động";
                dgv.Columns["HoatDong"].Width = 270;
                dgv.Columns["HoatDong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgv.Columns.Contains("NoiDung"))
            {
                dgv.Columns["NoiDung"].HeaderText = "Nội dung chi tiết";
                dgv.Columns["NoiDung"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgv.Columns["NoiDung"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgv.Columns.Contains("TrangThai"))
            {
                dgv.Columns["TrangThai"].HeaderText = "Trạng thái";
                dgv.Columns["TrangThai"].Width = 120;
                dgv.Columns["TrangThai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        private void dgvLichSuKN_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Tô màu cột Trạng Thái
            if (dgvLichSuKN.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                string status = e.Value.ToString();

                if (status == "Chưa xem")
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dgvLichSuKN.Font, FontStyle.Bold);
                    e.CellStyle.BackColor = Color.MistyRose; // Nền hồng nhạt
                }
                else if (status == "GVCN Đã xem")
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.BackColor = Color.Honeydew; // Nền xanh lá nhạt
                }
                else // Đã gửi (Đánh giá)
                {
                    e.CellStyle.ForeColor = Color.Blue;
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadLichSuHoatDong();
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = dgvLichSuKN.DataSource as DataTable;
            if (dt == null) return;

            string giaTriChon = cboLoc.SelectedItem.ToString();

            // Dùng RowFilter để lọc
            if (giaTriChon == "Tất cả")
            {
                dt.DefaultView.RowFilter = ""; // Hiện hết
            }
            else if (giaTriChon == "Khiếu nại")
            {
                dt.DefaultView.RowFilter = "Loai_Goc = 'KN'";
            }
            else if (giaTriChon == "Đánh giá")
            {
                dt.DefaultView.RowFilter = "Loai_Goc = 'DG'";
            }
        }

        private void btnXoaHoatDong_Click(object sender, EventArgs e)
        {
            if (dgvLichSuKN.CurrentRow == null || dgvLichSuKN.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa.", "Thông báo");
                return;
            }

            // 2. Lấy thông tin từ các cột ẩn (ID_Goc và Loai_Goc)
            // (Đảm bảo hàm LoadLichSuHoatDong của bạn đã SELECT 2 cột này)
            string loaiGoc = dgvLichSuKN.CurrentRow.Cells["Loai_Goc"].Value.ToString(); // "KN" hoặc "DG"
            int idGoc = Convert.ToInt32(dgvLichSuKN.CurrentRow.Cells["ID_Goc"].Value);
            string trangThai = dgvLichSuKN.CurrentRow.Cells["TrangThai"].Value.ToString();

            // === TRƯỜNG HỢP 1: KHIẾU NẠI (KN) ===
            if (loaiGoc == "KN")
            {
                // Kiểm tra: Chỉ được rút lại nếu GVCN chưa xem
                if (trangThai == "GVCN Đã xem")
                {
                    MessageBox.Show("Giáo viên đã xem khiếu nại này, không thể rút lại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn RÚT LẠI khiếu nại này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        string sql = "DELETE FROM KhieuNai WHERE ID = @ID";
                        kn.ThucThi(sql, new string[] { "@ID" }, new object[] { idGoc });

                        MessageBox.Show("Đã rút lại khiếu nại.");
                        LoadLichSuHoatDong(); // Tải lại bảng
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
            // === TRƯỜNG HỢP 2: ĐÁNH GIÁ (DG) ===
            else if (loaiGoc == "DG")
            {
                // Đánh giá thì xóa thoải mái
                if (MessageBox.Show("Bạn có chắc muốn XÓA đánh giá này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        string sql = "DELETE FROM DanhGiaGV WHERE ID = @ID";
                        kn.ThucThi(sql, new string[] { "@ID" }, new object[] { idGoc });

                        MessageBox.Show("Đã xóa đánh giá.");
                        LoadLichSuHoatDong(); // Tải lại bảng
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }

        private void btnXemNhanXet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHS) || kn == null)
            {
                MessageBox.Show("Không thể xem nhận xét. Vui lòng kiểm tra lại thông tin học sinh.", "Lỗi");
                return;
            }

            // Mở FormXemNhanXetHS và truyền Mã HS cùng với đối tượng kết nối
            XemDanhGiaHocSinh frm = new XemDanhGiaHocSinh(this.maHS, this.kn);
            frm.ShowDialog();
        }

        private void btnKNPhi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.lopCuaHocSinh))
            {
                MessageBox.Show("Không thể xác định lớp của bạn để gửi khiếu nại.", "Lỗi Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 1. Lấy mã GVCN của lớp học sinh này
            string maGVCN = LayMaGVCN(this.lopCuaHocSinh);

            if (string.IsNullOrEmpty(maGVCN))
            {
                MessageBox.Show("Không tìm thấy thông tin Giáo viên Chủ nhiệm để gửi khiếu nại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Mở form pop-up GuiKhieuNai
            // Tham số: Mã HS, Mã GVCN nhận, Loại khiếu nại ("Học phí")
            try
            {
                GuiKhieuNai f = new GuiKhieuNai(this.maHS, maGVCN, "Học phí");
                f.ShowDialog();

                // (Tùy chọn) Tải lại trạng thái thông báo phí sau khi form gửi xong
                // HienThiThongBaoTuGV(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form khiếu nại: " + ex.Message, "Lỗi Hệ thống");
            }
        }

        private void thôngBáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCa();
            pnlThongBao.Show();
            LoadThongBaoChoHS();
        }
        private void LoadThongBaoChoHS()
        {
            try
            {
                string maLopHocSinh = this.lopCuaHocSinh;
                // -------------------------------------------------------------
                // Bước 1: HỢP NHẤT DỮ LIỆU TỪ 2 BẢNG (UNION ALL)
                // Cần đảm bảo các cột kết quả (ID, TieuDe, NoiDung, NgayTao, Loai, DaXem) giống nhau
                // -------------------------------------------------------------
                string sql = $@"
                    -- 1. LẤY THÔNG BÁO CÁ NHÂN (Thay đổi điểm, phí, v.v. - có DaXem)
                    SELECT 
                        ID AS NotificationID, TieuDe, NoiDung, NgayTao, Loai, DaXem,
                        N'TBHS' AS SourceTable
                    FROM ThongBaoHocSinh TBHS
                    WHERE MaHS = @MaHS
                    AND NOT EXISTS (
                        SELECT 1 FROM ThongBao_DaXoa tbdx 
                        WHERE tbdx.ID_TB = TBHS.ID AND tbdx.MaHS = @MaHS
                    )
                    UNION ALL

                    -- 2. LẤY THÔNG BÁO CHUNG TỪ NHÀ TRƯỜNG (FIX LỌC TẠI ĐÂY)
                    SELECT 
                        tb.ID AS NotificationID, tb.TieuDe, tb.NoiDung, tb.NgayDang AS NgayTao, 
                        N'Thông báo chung' AS Loai, 
                        1 AS DaXem, 
                        N'TB' AS SourceTable
                    FROM ThongBao tb
                    -- LỌC BẰNG CÁC GIÁ TRỊ TỪ ADMIN: 'HS', 'CHUNG', hoặc Mã Lớp
                    WHERE tb.DoiTuongNhan = 'HS'               -- Gửi riêng cho nhóm Học sinh
                       OR tb.DoiTuongNhan = 'CHUNG'            -- Gửi cho tất cả mọi người (GV + HS)
                       OR tb.DoiTuongNhan = @MaLop             -- Gửi cho Lớp cụ thể
                    AND NOT EXISTS (
                        SELECT 1 FROM ThongBao_DaXoa tbdx 
                        WHERE tbdx.ID_TB = tb.ID AND tbdx.MaHS = @MaHS
                    )
                    ORDER BY NgayTao DESC";

                // Sử dụng MaHS và MaLop làm tham số cho query
                string[] parameters = new string[] { "@MaHS", "@MaLop" };
                object[] values = new object[] { this.maHS, maLopHocSinh };

                DataTable dt = kn.LayDuLieu(sql, parameters, values);
                dgvThongBao.DataSource = dt;

                // Định dạng và kiểm tra chuông báo
                SetupGridThongBaoHS(dgvThongBao);
                CheckForNewNotifications();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông báo: " + ex.Message, "Lỗi");
            }
        }
        private void dgvThongBaoHS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvThongBao.Rows[e.RowIndex];
                int idThongBao = Convert.ToInt32(row.Cells["ID"].Value);
                string noiDung = row.Cells["NoiDung"].Value.ToString();
                string loai = row.Cells["Loai"].Value.ToString();

                bool daXem = Convert.ToBoolean(row.Cells["DaXem"].Value);

                // --- ĐÁNH DẤU LÀ ĐÃ ĐỌC ---
                if (loai != "Thông báo chung" && !daXem) // Chỉ đánh dấu đã đọc cho tin cá nhân
                {
                    // Update DB
                    string sql = "UPDATE ThongBaoHocSinh SET DaXem = 1 WHERE ID = @ID";
                    kn.ThucThi(sql, new string[] { "@ID" }, new object[] { idThongBao });

                    // Update Grid Display
                    row.DefaultCellStyle.Font = new Font(dgvThongBao.DefaultCellStyle.Font, FontStyle.Regular);
                    row.Cells["DaXem"].Value = true;

                    CheckForNewNotifications(); // Update the bell icon
                }
            }
            catch { }
        }
        private void CheckForNewNotifications()
        {
            // Hàm này phải được gọi khi Form tải và sau khi đọc tin nhắn
            // HÀM NÀY CHỈ KIỂM TRA BẢNG ThongBaoHocSinh (Thông báo cá nhân)
            try
            {
                string sql = "SELECT COUNT(*) FROM ThongBaoHocSinh WHERE MaHS = @MaHS AND DaXem = 0";
                DataTable dt = kn.LayDuLieu(sql, new string[] { "@MaHS" }, new object[] { this.maHS });

                int soTinMoi = Convert.ToInt32(dt.Rows[0][0]);

                // Giả định Menu Item có tên là 'thongBaoToolStripMenuItem'
                if (soTinMoi > 0)
                {
                    thôngBáoToolStripMenuItem.Text = $"🔔 Thông báo ({soTinMoi}) 🔴";
                }
                else
                {
                    thôngBáoToolStripMenuItem.Text = "🔔 Thông báo";
                }
            }
            catch { /* Bỏ qua lỗi */ }
        }
        private void SetupGridThongBaoHS(DataGridView dgv)
        {
            // Hàm này bạn đã có mẫu từ FormGV.cs, chỉ cần đảm bảo nó định dạng các cột sau:
            // ID (Ẩn), TieuDe, NgayTao, Loai, DaXem (Ẩn)
            dgv.ReadOnly = true;
            dgv.Columns["NotificationID"].Visible = false;
            dgv.Columns["SourceTable"].Visible = false;
            dgv.Columns["DaXem"].Visible = false;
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
            dgv.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            if (dgv.Columns.Contains("NgayTao")) { dgv.Columns["NgayTao"].HeaderText = "Ngày gửi"; dgv.Columns["NgayTao"].Width = 120; }
            if (dgv.Columns.Contains("Loai")) { dgv.Columns["Loai"].HeaderText = "Loại tin"; dgv.Columns["Loai"].Width = 120; }
            if (dgv.Columns.Contains("NguoiGui")) { dgv.Columns["NguoiGui"].HeaderText = "Người gửi"; dgv.Columns["NguoiGui"].Width = 180; }
            if (dgv.Columns.Contains("NoiDung")) { dgv.Columns["NoiDung"].HeaderText = "Nội dung"; dgv.Columns["NoiDung"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; }
            if (dgv.Columns.Contains("TieuDe")) { dgv.Columns["TieuDe"].HeaderText = "Tiêu đề"; dgv.Columns["TieuDe"].Width = 200; }

            // Logic tô đậm dòng chưa đọc sẽ nằm trong hàm LoadThongBaoChoHS hoặc CellFormatting
            // (Tham khảo mẫu tô đậm từ FormGVcs.cs)
        }

        private void btnXoaTB_Click(object sender, EventArgs e)
        {
            if (dgvThongBao.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một thông báo để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvThongBao.SelectedRows[0];

            // FIX 1: Đọc ID từ cột chung NotificationID
            object idToDelete = selectedRow.Cells["NotificationID"].Value;

            // FIX 2: Đọc nguồn gốc tin nhắn
            string sourceTable = selectedRow.Cells["SourceTable"].Value?.ToString();
            string maHS = this.maHS;
            string sqlDelete = "";

            if (sourceTable == "TB") // Thông báo chung từ Admin (Xóa mềm vào bảng phụ)
            {
                sqlDelete = "INSERT INTO ThongBao_DaXoa (ID_TB, MaHS) VALUES (@ID_TB, @MaHS)";
            }
            else if (sourceTable == "TBHS") // Thông báo cá nhân (Điểm/Phí)
            {
                // Xóa thông báo cá nhân (Xóa mềm vào bảng phụ)
                sqlDelete = "INSERT INTO ThongBao_DaXoa (ID_TB, MaHS) VALUES (@ID_TB, @MaHS)";
            }
            else
            {
                MessageBox.Show("Lỗi: Không xác định được loại thông báo để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa thông báo này khỏi danh sách?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    kn.ThucThi(sqlDelete, new string[] { "@ID_TB", "@MaHS" }, new object[] { idToDelete, maHS });

                    MessageBox.Show("Thông báo đã được xóa khỏi danh sách của bạn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadThongBaoChoHS();
                }
            }
            catch (Exception ex)
            {
                // Bắt lỗi trùng khóa chính (Xóa 2 lần)
                if (ex.Message.Contains("PRIMARY KEY") || ex.Message.Contains("duplicate key"))
                {
                    MessageBox.Show("Thông báo này đã được bạn xóa trước đó.", "Lỗi Xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi khi xóa thông báo: " + ex.Message, "Lỗi Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ChatBot_Click(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;

            // Lấy tọa độ góc trên trái của nút so với màn hình
            Point screenPoint = pic.PointToScreen(Point.Empty);

            // Dịch chuyển điểm mục tiêu vào CHÍNH GIỮA nút (chiều ngang)
            screenPoint.X += pic.Width / 2;

            // Gọi Helper
            Helper.ToggleChatbot(screenPoint);
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát úng dụng không?",
                              "Xác nhận thoát",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // Lệnh này sẽ đóng TOÀN BỘ ứng dụng, kể cả các form đang ẩn
                Application.Exit();
            }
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
    }
}
