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
    public enum SuaDoiMode
    {
        AdminEdit,          // 1. Admin sửa toàn bộ
        GiaoVienEditDiem,   // 2. GVCN sửa Thông tin & Điểm
        GiaoVienEditPhi     // 3. GVCN sửa Khoản phí
    }
    public partial class FormSua : Form
    {
        
        public event Action DuLieuDaCapNhat;
        private string maHS;         // Mã học sinh cần sửa
        private Ketnoi kn;           // Kết nối SQL
        private SuaDoiMode mode;// true = sửa học sinh, false = sửa khoản phí

        // Bảng ánh xạ: Tên TextBox trên Form -> Mã Môn trong CSDL
        // (Bạn kiểm tra lại tên TextBox của bạn có đúng như này không nhé)
        private Dictionary<string, string> mapMonHoc = new Dictionary<string, string>()
        {
            { "txtToan", "MH01" }, { "txtVan", "MH02" }, { "txtAnh", "MH03" },
            { "txtGDCD", "MH04" }, { "txtSu", "MH05" }, { "txtDia", "MH06" },
            { "txtLy", "MH07" }, { "txtHoa", "MH08" }, { "txtSinh", "MH09" },
            { "txtTin", "MH10" }, { "txtCN", "MH11" }
        };

        public FormSua(string maHS, Ketnoi ketNoi, SuaDoiMode mode)
        {
            InitializeComponent();
            this.maHS = maHS;
            this.kn = ketNoi;
            this.mode = mode;
        }

        private void FormSua_Load(object sender, EventArgs e)
        {
            // 1. Cấu hình cột cho các bảng điểm (Vẽ cột bằng code)
            SetupBangDiemChiTiet(dgvHK1);
            SetupBangDiemChiTiet(dgvHK2);
            SetupBangTongKet(dgvTongKet);

            if (cbBHYT.Items.Count == 0)
            {
                cbBHYT.Items.AddRange(new string[] { "3 tháng", "6 tháng", "9 tháng", "12 tháng" });
            }

            // 2. Nạp danh sách cho BHTN
            if (cbBHTN.Items.Count == 0)
            {
                cbBHTN.Items.AddRange(new string[] {
            "Mức 1: 110.000",
            "Mức 2: 165.000",
            "Mức 3: 220.000",
            "Mức 4: 275.000"
        });
            }
            // 2. Tải dữ liệu
            LoadThongTinHocSinh();
            LoadDiemLenLuoi(1, dgvHK1);     // Tải HK1
            LoadDiemLenLuoi(2, dgvHK2);     // Tải HK2
            LoadBangTongKet();              // Tải Tổng kết
            LoadThongTinKhoanPhi();

            // 3. Phân quyền (Ẩn/Hiện/Khóa)
            SetupGiaoDien();
        }
        private void SetupBangDiemChiTiet(DataGridView dgv)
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
                dgv.Columns[cols[i]].DefaultCellStyle.NullValue = string.Empty;
                dgv.Columns[cols[i]].DefaultCellStyle.DataSourceNullValue = DBNull.Value;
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


        private void SetupBangTongKet(DataGridView dgv)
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

            dgv.Columns.Add("TenMon", "Môn Học"); dgv.Columns["TenMon"].DataPropertyName = "TenMon"; dgv.Columns["TenMon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.Columns.Add("TBHK1", "TB HK1"); dgv.Columns["TBHK1"].DataPropertyName = "TB_HK1"; dgv.Columns["TBHK1"].DefaultCellStyle.Format = "N2";
            dgv.Columns.Add("TBHK2", "TB HK2"); dgv.Columns["TBHK2"].DataPropertyName = "TB_HK2"; dgv.Columns["TBHK2"].DefaultCellStyle.Format = "N2";

            dgv.Columns.Add("TBCN", "Cả Năm");
            dgv.Columns["TBCN"].DataPropertyName = "TB_CaNam";
            dgv.Columns["TBCN"].DefaultCellStyle.Format = "N2";
            dgv.Columns["TBCN"].DefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            dgv.Columns["TBCN"].DefaultCellStyle.BackColor = Color.LightYellow;
        }

        // =============================================================
        // 2. TẢI DỮ LIỆU
        // =============================================================
        // --- THAY THẾ HÀM NÀY TRONG FormSua.cs ---
        // --- THAY THẾ HÀM NÀY TRONG FormSua.cs ---
        private void LoadThongTinHocSinh()
        {
            try
            {
                // A. Load Thông tin cá nhân
                string sqlHS = $"SELECT * FROM HOCSINH WHERE MaHS = '{maHS}'";
                DataTable dtHS = kn.LayDuLieu(sqlHS);
                if (dtHS.Rows.Count > 0)
                {
                    DataRow r = dtHS.Rows[0];
                    txtMaHS.Text = r["MaHS"].ToString();
                    txtHoTen.Text = $"{r["Ho"]} {r["TenLot"]} {r["Ten"]}".Replace("  ", " ").Trim();
                    cbLop.Text = r["Lop"].ToString();
                    if (r["GioiTinh"].ToString() == "Nam") radNam.Checked = true; else radNu.Checked = true;
                    if (r["NgaySinh"] != DBNull.Value) dtpNgaySinh.Value = Convert.ToDateTime(r["NgaySinh"]);
                }

                // B. LOAD ĐIỂM (QUAN TRỌNG NHẤT)
                // Dùng LEFT JOIN MONHOC để luôn lấy đủ 11 môn, dù chưa có điểm
                string sqlDiem = $@"
            SELECT m.MaMon, d.DiemCK 
            FROM MONHOC m
            LEFT JOIN DIEM d ON m.MaMon = d.MaMon AND d.MaHS = '{maHS}' AND d.HocKy = 1";
                // Lưu ý: Đang mặc định sửa HK1.

                DataTable dtDiem = kn.LayDuLieu(sqlDiem);

                // Duyệt qua từng môn học
                foreach (DataRow r in dtDiem.Rows)
                {
                    string maMon = r["MaMon"].ToString();
                    string val = r["DiemCK"].ToString();

                    // Tìm TextBox trên Form ứng với môn này
                    foreach (var item in mapMonHoc)
                    {
                        if (item.Value == maMon)
                        {
                            Control[] ctrls = this.Controls.Find(item.Key, true);
                            if (ctrls.Length > 0)
                            {
                                // Lấy giá trị điểm
                               
                                // SỬA ĐOẠN NÀY: Làm tròn trước khi hiển thị
                                if (double.TryParse(val, out double d))
                                {
                                    // "0.##" sẽ hiển thị tối đa 2 số lẻ (vd: 8.5, 8.25, 8)
                                    ctrls[0].Text = d.ToString("0.##");
                                }
                                else
                                {
                                    ctrls[0].Text = "";
                                }
                            }
                            break;
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi load: " + ex.Message); }
        }
        private void LoadDiemLenLuoi(int hocKy, DataGridView dgv)
        {
            try
            {
                    string sql = $@"
                SELECT 
                    m.MaMon, -- <--- BẮT BUỘC PHẢI CÓ CỘT NÀY ĐỂ KHỚP VỚI CỘT ẨN TRONG GRID
                    m.TenMon, 
                    d.DiemTX1, d.DiemTX2, d.DiemTX3, d.DiemTX4, 
                    d.DiemGK, d.DiemCK, 
                    CAST(d.TBM AS DECIMAL(10,2)) AS TBM
                FROM MONHOC m
                LEFT JOIN DIEM d ON m.MaMon = d.MaMon AND d.MaHS = '{this.maHS}' AND d.HocKy = {hocKy}
                WHERE m.MaMon NOT IN ('CC', 'SHCN')
                ORDER BY m.MaMon";

                dgv.DataSource = kn.LayDuLieu(sql);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải điểm: " + ex.Message); }
        }

        private void LoadBangTongKet()
        {
            try
            {
                // SỬA CÂU SQL: Thêm điều kiện kiểm tra phải đủ 2 kỳ mới tính
                string sql = $@"
                    SELECT 
                        m.TenMon, 
                        CAST(d1.TBM AS DECIMAL(10,2)) AS TB_HK1, 
                        CAST(d2.TBM AS DECIMAL(10,2)) AS TB_HK2,
                
                        -- LOGIC MỚI:
                        CASE 
                            -- Chỉ tính khi CẢ 2 KỲ đều đã có điểm (IS NOT NULL)
                            WHEN d1.TBM IS NOT NULL AND d2.TBM IS NOT NULL THEN 
                                 CAST((d1.TBM + d2.TBM * 2) / 3 AS DECIMAL(10,2))
                            -- Ngược lại (thiếu 1 trong 2) thì để trống (NULL)
                            ELSE NULL 
                        END AS TB_CaNam

                    FROM MONHOC m
                    LEFT JOIN DIEM d1 ON m.MaMon = d1.MaMon AND d1.MaHS = '{this.maHS}' AND d1.HocKy = 1
                    LEFT JOIN DIEM d2 ON m.MaMon = d2.MaMon AND d2.MaHS = '{this.maHS}' AND d2.HocKy = 2";

                // Đổ dữ liệu
                dgvTongKet.DataSource = kn.LayDuLieu(sql);

                // Định dạng cột
                if (dgvTongKet.Columns.Contains("TenMon")) dgvTongKet.Columns["TenMon"].HeaderText = "Môn Học";
                if (dgvTongKet.Columns.Contains("TB_HK1")) dgvTongKet.Columns["TB_HK1"].HeaderText = "TB HK1";
                if (dgvTongKet.Columns.Contains("TB_HK2")) dgvTongKet.Columns["TB_HK2"].HeaderText = "TB HK2";
                if (dgvTongKet.Columns.Contains("TB_CaNam"))
                {
                    dgvTongKet.Columns["TB_CaNam"].HeaderText = "Cả Năm";
                    dgvTongKet.Columns["TB_CaNam"].DefaultCellStyle.NullValue = ""; // Để trống nếu NULL
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải bảng tổng kết: " + ex.Message);
            }
        }

        private void LoadThongTinKhoanPhi()
        {
            try
            {
                string sql = $"SELECT * FROM KHOANPHI WHERE MaHS = '{maHS}' AND NamHoc = '2024-2025'";
                DataTable dt = kn.LayDuLieu(sql);

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    // --- 1. XỬ LÝ BHYT ---
                    bool daDongBHYT = (r["DaDong_BHYT"] != DBNull.Value) && Convert.ToBoolean(r["DaDong_BHYT"]);
                    if (daDongBHYT)
                    {
                        radDaBHYT.Checked = true;
                        cbBHYT.Enabled = true;

                        if (r["Thang_BHYT"] != DBNull.Value)
                        {
                            string soThangDB = r["Thang_BHYT"].ToString();
                            // Thuật toán quét: Tìm dòng nào bắt đầu bằng con số này (vd: "6" -> chọn "6 tháng")
                            foreach (var item in cbBHYT.Items)
                            {
                                if (item.ToString().StartsWith(soThangDB))
                                {
                                    cbBHYT.SelectedItem = item;
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        radChuaBHYT.Checked = true;
                        cbBHYT.Enabled = false;
                        cbBHYT.SelectedIndex = -1; // Reset sạch
                    }

                    // --- 2. XỬ LÝ BHTN ---
                    bool daDongBHTN = (r["DaDong_BHTN"] != DBNull.Value) && Convert.ToBoolean(r["DaDong_BHTN"]);
                    if (daDongBHTN)
                    {
                        radDaBHTN.Checked = true;
                        cbBHTN.Enabled = true;

                        if (r["Muc_BHTN"] != DBNull.Value)
                        {
                            int muc = Convert.ToInt32(r["Muc_BHTN"]);
                            // Mức 1 -> Index 0. Kiểm tra an toàn để tránh lỗi out of range
                            if (muc > 0 && muc <= cbBHTN.Items.Count)
                            {
                                cbBHTN.SelectedIndex = muc - 1;
                            }
                        }
                    }
                    else
                    {
                        radChuaBHTN.Checked = true;
                        cbBHTN.Enabled = false;
                        cbBHTN.SelectedIndex = -1; // Reset sạch
                    }

                    // --- 3. NGÀY ĐÓNG (Kiểm tra cột tồn tại để tránh lỗi) ---
                    if (dt.Columns.Contains("NgayDong") && r["NgayDong"] != DBNull.Value)
                    {
                        dtpNgayDong.Value = Convert.ToDateTime(r["NgayDong"]);
                    }
                    else
                    {
                        dtpNgayDong.Value = DateTime.Now;
                    }

                    // --- 4. HỌC PHÍ & TIỀN ---
                    bool hp = r["DaDong_HocPhi"] != DBNull.Value && Convert.ToBoolean(r["DaDong_HocPhi"]);
                    radDa.Checked = hp;
                    radChua.Checked = !hp;

                    // Hiển thị tiền nếu có cột TongTien
                    Control[] c = this.Controls.Find("txtTongTien", true); // Hoặc txtTienDaDong
                    if (c.Length > 0)
                    {
                        if (dt.Columns.Contains("TongTien") && r["TongTien"] != DBNull.Value)
                            c[0].Text = string.Format("{0:N0} VNĐ", r["TongTien"]);
                        else
                            c[0].Text = "";
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi load phí: " + ex.Message); }
        }
        private void SetupGiaoDien()
        {
            // Tùy vào ai đang sửa mà cho phép nhập cái gì
            switch (this.mode)
            {
                case SuaDoiMode.AdminEdit:
                    this.Text = $"Admin sửa: {maHS}";
                    // Admin được sửa tất cả -> Không cần khóa gì
                    break;

                case SuaDoiMode.GiaoVienEditDiem:
                    this.Text = $"GVCN Sửa Điểm: {maHS}";
                    // Khóa phần Phí
                    gbKhoanPhi.Enabled = false;
                    break;

                case SuaDoiMode.GiaoVienEditPhi:
                    this.Text = $"GVCN Sửa Phí: {maHS}";
                    // Khóa phần Thông tin & Điểm
                    gbThongTin.Enabled = false;
                    gbBangDiem.Enabled = false;
                    break;
            }
        }
       
        // 4. LƯU DỮ LIỆU (NÚT XÁC NHẬN)
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Sửa Thông tin (Tên, Lớp...) - Chỉ Admin
                if (mode == SuaDoiMode.AdminEdit || mode == SuaDoiMode.GiaoVienEditDiem)
                {
                    CapNhatThongTinCoBan();
                }

                // 2. Sửa Điểm - Admin hoặc GV
                if (mode == SuaDoiMode.AdminEdit || mode == SuaDoiMode.GiaoVienEditDiem)
                {
                    LuuBangDiem(dgvHK1, 1);
                    LuuBangDiem(dgvHK2, 2);
                    CapNhatXepLoaiHocSinh();
                    CapNhatBangDiem(); // (Nếu bạn có hàm này để xử lý logic riêng)
                    string ndDiem = "Hồ sơ điểm của bạn vừa được cập nhật. Vui lòng kiểm tra lại bảng điểm chi tiết.";
                    GuiThongBaoTuDong(this.maHS, "CẬP NHẬT ĐIỂM HỌC KỲ", ndDiem, "Diem");
                }

                // 3. Sửa Phí - Admin hoặc GV
                if (mode == SuaDoiMode.AdminEdit || mode == SuaDoiMode.GiaoVienEditPhi)
                {
                    CapNhatKhoanPhi();
                    string ndPhi = "Tình trạng khoản phí của bạn vừa được GVCN cập nhật. Vui lòng kiểm tra lại chi tiết phí.";
                    GuiThongBaoTuDong(this.maHS, "CẬP NHẬT KHOẢN PHÍ", ndPhi, "Phi");
                }

                MessageBox.Show("Cập nhật dữ liệu thành công!");

                // Quan trọng: Báo cho Form cha biết để load lại
                DuLieuDaCapNhat?.Invoke();
                
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi XÁC NHẬN: " + ex.Message);
            }
        }
        // --- Các hàm lưu chi tiết ---

        private void LuuBangDiem(DataGridView dgv, int hocKy)
        {
            // 1. ÉP BUỘC LƯỚI NGỪNG NHẬP LIỆU ĐỂ LẤY GIÁ TRỊ MỚI NHẤT
            dgv.EndEdit();
            if (dgv.IsCurrentCellInEditMode) dgv.CommitEdit(DataGridViewDataErrorContexts.Commit);

            int soDongDuocLuu = 0; // Biến đếm để kiểm tra

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                // 2. KIỂM TRA MÃ MÔN (QUAN TRỌNG)
                // Nếu cột MaMon bị rỗng, vòng lặp sẽ bỏ qua -> Điểm không được lưu
                if (row.Cells["MaMon"].Value == null || string.IsNullOrEmpty(row.Cells["MaMon"].Value.ToString()))
                {
                    // Nếu bạn thấy thông báo này hiện lên, nghĩa là hàm Load dữ liệu bị thiếu cột MaMon
                    // MessageBox.Show("Lỗi: Dòng này bị mất Mã Môn, không lưu được!"); 
                    continue;
                }

                string maMon = row.Cells["MaMon"].Value.ToString();

                // Bỏ qua môn rác
                if (maMon == "CC" || maMon == "SHCN") continue;

                // 3. Lấy giá trị điểm
                object GetVal(string colName)
                {
                    if (row.Cells[colName].Value == null) return DBNull.Value;
                    string s = row.Cells[colName].Value.ToString().Trim();
                    if (string.IsNullOrEmpty(s)) return DBNull.Value;
                    if (double.TryParse(s, out double d)) return d;
                    return DBNull.Value;
                }

                string checkSql = $"SELECT COUNT(*) FROM DIEM WHERE MaHS='{this.maHS}' AND MaMon='{maMon}' AND HocKy={hocKy}";
                int tonTai = Convert.ToInt32(kn.LayDuLieu(checkSql).Rows[0][0]);

                string sql = "";
                object[] paramsSql;

                if (tonTai > 0)
                {
                    // UPDATE
                    sql = @"UPDATE DIEM SET 
                    DiemTX1=@p1, DiemTX2=@p2, DiemTX3=@p3, DiemTX4=@p4, 
                    DiemGK=@p5, DiemCK=@p6 
                    WHERE MaHS=@ma AND MaMon=@mon AND HocKy=@hk";
                }
                else
                {
                    // INSERT
                    sql = @"INSERT INTO DIEM (MaHS, MaMon, HocKy, NamHoc, DiemTX1, DiemTX2, DiemTX3, DiemTX4, DiemGK, DiemCK) 
                    VALUES (@ma, @mon, @hk, '2024-2025', @p1, @p2, @p3, @p4, @p5, @p6)";
                }

                // Thực thi
                kn.ThucThi(sql,
                    new string[] { "@p1", "@p2", "@p3", "@p4", "@p5", "@p6", "@ma", "@mon", "@hk" },
                    new object[] {
                GetVal("DiemTX1"), GetVal("DiemTX2"), GetVal("DiemTX3"), GetVal("DiemTX4"),
                GetVal("DiemGK"), GetVal("DiemCK"),
                this.maHS, maMon, hocKy
                    });

                soDongDuocLuu++;
            }

            // Debug: Nếu chạy xong mà số dòng = 0 nghĩa là không có gì được lưu
            // MessageBox.Show($"Đã xử lý xong {soDongDuocLuu} môn học cho HK{hocKy}");
        }

        // --- HÀM GỬI THÔNG BÁO TỰ ĐỘNG (Nâng cấp cho DataGridView) ---
        // FormSua.cs
        private void GuiThongBaoTuDong(string maHS, string tieuDe, string noiDung, string loai)
        {
            try
            {
                // Chèn vào bảng ThongBaoHocSinh
                string sql = @"
            INSERT INTO ThongBaoHocSinh (MaHS, TieuDe, NoiDung, NgayTao, Loai, DaXem) 
            VALUES (@mhs, @td, @nd, GETDATE(), @loai, 0)"; // DaXem = 0 (Chưa đọc)

                kn.ThucThi(sql,
                    new string[] { "@mhs", "@td", "@nd", "@loai" },
                    new object[] { maHS, tieuDe, noiDung, loai });
            }
            catch (Exception ex)
            {
                // Bỏ qua lỗi này để không làm hỏng nút Xác nhận
            }
        }
        private void CapNhatThongTinCoBan()
        {
            // 1. Xử lý tách Họ Tên
            string fullText = txtHoTen.Text.Trim();
            string ho = "", ten = "", tenLot = "";

            if (!string.IsNullOrEmpty(fullText))
            {
                string[] parts = fullText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0) ho = parts[0];
                if (parts.Length > 1) ten = parts[parts.Length - 1];
                if (parts.Length > 2) tenLot = string.Join(" ", parts, 1, parts.Length - 2);
            }

            // 2. CÂU LỆNH UPDATE
            string sql = @"UPDATE HOCSINH 
                   SET Ho = @Ho, 
                       TenLot = @TenLot, 
                       Ten = @Ten, 
                       Lop = @Lop, 
                       GioiTinh = @GioiTinh, 
                       NgaySinh = @NgaySinh 
                   WHERE MaHS = @MaHS";

            // 3. THỰC THI (Dùng kn.ThucThi để tránh lỗi ConnectionString)
            kn.ThucThi(sql,
                new string[] { "@Ho", "@TenLot", "@Ten", "@Lop", "@GioiTinh", "@NgaySinh", "@MaHS" },
                new object[] {
            ho,
            tenLot,
            ten,
            cbLop.Text,
            (radNam.Checked ? "Nam" : "Nữ"),
            dtpNgaySinh.Value,
            this.maHS
                });
        }
        // --- THAY THẾ HÀM NÀY TRONG FormSua.cs ---
        private void CapNhatBangDiem()
        {
            foreach (var item in mapMonHoc)
            {
                string txtName = item.Key;  // Tên TextBox trên form (vd: txtToan)
                string maMon = item.Value;  // Mã môn trong DB (vd: MH01)

                Control[] ctrls = this.Controls.Find(txtName, true);
                if (ctrls.Length > 0)
                {
                    // Hàm lấy giá trị: Trống -> NULL, Có số -> Double
                    object GetVal(string s)
                    {
                        if (string.IsNullOrWhiteSpace(s)) return DBNull.Value; // Gửi NULL
                        return Convert.ToDouble(s);
                    }

                    
                    // Nếu muốn sửa để nhập nhiều cột (TX, GK, CK) thì phải thiết kế lại FormSua dùng DataGridView
                    // Nhưng theo code hiện tại của bạn, giả sử ô đó là Điểm Cuối Kỳ (CK)

                    object valDiem = GetVal(ctrls[0].Text);

                    // Kiểm tra tồn tại
                    string check = $"SELECT COUNT(*) FROM DIEM WHERE MaHS='{maHS}' AND MaMon='{maMon}' AND HocKy=1";
                    if (Convert.ToInt32(kn.LayDuLieu(check).Rows[0][0]) > 0)
                    {
                        // Update (Chỉ update cột DiemCK, giữ nguyên các cột khác nếu có)
                        kn.ThucThi("UPDATE DIEM SET DiemCK=@D WHERE MaHS=@M AND MaMon=@MM AND HocKy=1",
                                   new string[] { "@D", "@M", "@MM" }, new object[] { valDiem, maHS, maMon });
                    }
                    else
                    {
                        // Insert (Nếu chưa có dòng điểm này)
                        kn.ThucThi("INSERT INTO DIEM (MaHS,MaMon,HocKy,NamHoc,DiemCK,DiemGK,DiemTX1) VALUES (@M,@MM,1,'2024-2025',@D, NULL, NULL)",
                                   new string[] { "@M", "@MM", "@D" }, new object[] { maHS, maMon, valDiem });
                    }
                }
            }
        }

        private void CapNhatKhoanPhi()
        {
            // 1. Chuẩn bị dữ liệu BHYT
            object valThang = DBNull.Value;
            if (radDaBHYT.Checked && !string.IsNullOrEmpty(cbBHYT.Text))
            {
                string s = cbBHYT.Text.Replace(" tháng", "").Trim();
                int t;
                if (int.TryParse(s, out t)) valThang = t;
            }

            // 2. Chuẩn bị dữ liệu BHTN
            object valMuc = DBNull.Value;
            if (radDaBHTN.Checked && cbBHTN.SelectedIndex >= 0)
            {
                valMuc = cbBHTN.SelectedIndex + 1; // Mức 1 là index 0
            }

            // 3. SQL UPDATE
            string sql = @"UPDATE KHOANPHI 
                   SET DaDong_HocPhi = @HP, 
                       DaDong_BHYT = @BHYT, 
                       Thang_BHYT = @Thang, 
                       DaDong_BHTN = @BHTN, 
                       Muc_BHTN = @Muc,
                       NgayDong = @Ngay
                   WHERE MaHS = @MaHS AND NamHoc = '2024-2025'";

            // 4. THỰC THI
            kn.ThucThi(sql,
                new string[] { "@HP", "@BHYT", "@Thang", "@BHTN", "@Muc", "@Ngay", "@MaHS" },
                new object[] {
            radDa.Checked,        // True/False tự động chuyển thành 1/0 trong SQL
            radDaBHYT.Checked,
            valThang,
            radDaBHTN.Checked,
            valMuc,
            dtpNgayDong.Value,
            this.maHS
                });
        }
        private void CapNhatXepLoaiHocSinh()
        {
            try
            {
                // 1. Lấy danh sách điểm các môn Văn hóa (trừ CC, SHCN)
                string sql = $@"
            SELECT 
                (ISNULL(d1.TBM, 0) + ISNULL(d2.TBM, 0) * 2) / 3.0 AS TBCN_Mon
            FROM MONHOC m
            LEFT JOIN DIEM d1 ON m.MaMon = d1.MaMon AND d1.MaHS = '{this.maHS}' AND d1.HocKy = 1
            LEFT JOIN DIEM d2 ON m.MaMon = d2.MaMon AND d2.MaHS = '{this.maHS}' AND d2.HocKy = 2
            WHERE m.MaMon NOT IN ('CC', 'SHCN') 
              AND d1.TBM IS NOT NULL AND d2.TBM IS NOT NULL"; // Phải có đủ điểm 2 kỳ mới lấy

                DataTable dtDiem = kn.LayDuLieu(sql);

                object diemCaNam = DBNull.Value;
                object xepLoai = DBNull.Value;

                // 2. Tính trung bình cộng của tất cả các môn đã có điểm
                if (dtDiem.Rows.Count > 0)
                {
                    double tongDiem = 0;
                    foreach (DataRow r in dtDiem.Rows)
                    {
                        tongDiem += Convert.ToDouble(r["TBCN_Mon"]);
                    }

                    // Chia cho số môn thực tế đã có điểm
                    double dtb = Math.Round(tongDiem / dtDiem.Rows.Count, 2);
                    diemCaNam = dtb;

                    // Xếp loại
                    if (dtb >= 9) xepLoai = "Xuất sắc";
                    else if (dtb >= 8) xepLoai = "Giỏi";
                    else if (dtb >= 6.5) xepLoai = "Khá";
                    else if (dtb >= 5) xepLoai = "Trung bình";
                    else xepLoai = "Yếu";
                }

                // 3. Cập nhật con số này vào bảng HOCSINH (Để danh sách bên ngoài hiển thị)
                string sqlUpdate = "UPDATE HOCSINH SET DiemTBCN = @Diem, XepLoai = @XL WHERE MaHS = @Ma";
                kn.ThucThi(sqlUpdate,
                    new string[] { "@Diem", "@XL", "@Ma" },
                    new object[] { diemCaNam, xepLoai ?? DBNull.Value, this.maHS });

            }
            catch (Exception ex) { MessageBox.Show("Lỗi tính xếp loại: " + ex.Message); }
        }

        // Xử lý ẩn hiện ComboBox khi chọn RadioButton
        private void radDaBHYT_CheckedChanged(object sender, EventArgs e)
        {
            if (radDaBHYT.Checked)
            {
                cbBHYT.Enabled = true;
            }
            else
            {
                cbBHYT.Enabled = false;
                cbBHYT.SelectedIndex = -1; // Xóa trắng lựa chọn
                cbBHYT.Text = "";
            }
        }

        private void radDaBHTN_CheckedChanged(object sender, EventArgs e)
        {
            if (radDaBHTN.Checked)
            {
                cbBHTN.Enabled = true;
            }
            else
            {
                cbBHTN.Enabled = false;
                cbBHTN.SelectedIndex = -1; // Xóa trắng lựa chọn
                cbBHTN.Text = "";
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        { 
            this.Close(); 
        }
    }      
}
