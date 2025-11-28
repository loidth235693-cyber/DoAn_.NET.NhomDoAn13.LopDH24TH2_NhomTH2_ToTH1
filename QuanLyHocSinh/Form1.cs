using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using OfficeOpenXml;
namespace QuanLyHocSinh
{
    public partial class Form1 : Form
    {
        Ketnoi kn = new Ketnoi();

        // Biến trạng thái
        private string cheDoHienThi = "HocSinh"; // "HocSinh", "Diem", "KhoanPhi"
        private string maHSDangChon = "";
        private bool dangTimKiem = false;
        private List<string> ketQuaMaHS = new List<string>(); // Lưu danh sách MaHS tìm được
        private bool dangTaiDuLieu = false;// Tránh sự kiện lặp vô hạn khi thay đổi dữ liệu trong DataGridView

        private DataTable dtGiaoVienBackup; // Lưu dữ liệu GV xóa gần nhất
        private bool coDuLieuHoanTacGV = false; // Cờ kiểm tra có thể hoàn tác không
        private SqlDataAdapter daGiaoVien;
        private DataTable dtGiaoVien;

        // Biến cho Hoàn tác
        private DataTable dtBackup_HocSinh;//giữ dữ liệu dshs
        private DataTable dtBackup_Diem;      //điểm
        private DataTable dtBackup_KhoanPhi;//ds khoản phí
        private bool coDuLieuHoanTac = false;

        // Dùng để đổi tên cột MH01 -> Toán
        Dictionary<string, string> tenMonHoc = new Dictionary<string, string>() {
        {"MH01", "Toán"}, {"MH02", "Ngữ văn"}, {"MH03", "Tiếng Anh"},
        {"MH04", "GDCD"}, {"MH05", "Lịch sử"}, {"MH06", "Địa lí"},
        {"MH07", "Vật lí"}, {"MH08", "Hóa học"}, {"MH09", "Sinh học"},
        {"MH10", "Tin học"}, {"MH11", "Công nghệ"}
        };

        private Dictionary<string, string> dicTenMon = new Dictionary<string, string>();
        public Form1()
        {
            System.Drawing.Icon.FromHandle(Properties.Resources.logoreal.GetHicon());

            InitializeComponent();

            LayDanhSachTenMon(); // Nạp tên môn học vào bộ nhớ
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            ChuyenCheDo("HocSinh");
            LoadDanhSachHocSinh();
            LoadComboBoxLop();
            // Tải danh sách lớp vào ComboBox
            cboCotTimKiem.Items.Clear();
            cboCotTimKiem.Items.AddRange(new string[] {
                "Mã học sinh", "Họ", "Tên lót", "Tên", "Lớp", "Giới tính", "Xếp loại",
                "Đã đóng BHYT", "Số tháng BHYT", "Đã đóng BHTN", "Loại BHTN"
                });
            cboCotTimKiem.SelectedIndex = 0;
            SetupBangDiemChiTiet(dgvHK1);
            SetupBangDiemChiTiet(dgvHK2);
            SetupBangTongKet(dgvTongKet);
            LoadDiemLenLuoi(maHSDangChon, 1, dgvHK1);
            LoadDiemLenLuoi(maHSDangChon, 2, dgvHK2);
            //ban đầu tắt 2 cbo
            cbBHYT.Enabled = false;
            cbBHTN.Enabled = false;
            //cho phép nhập
            SetCheDoNhap();
            //nạp dữ liệu cb
            cbBHYT.Items.Clear();
            cbBHYT.Items.AddRange(new string[] { "3 tháng", "6 tháng", "12 tháng" });

            cbBHTN.Items.Clear();
            cbBHTN.Items.AddRange(new string[] {
                "Mức 1: 110.000", "Mức 2: 165.000", "Mức 3: 220.000", "Mức 4: 275.000"
                });
            if (dgvDSHocSinh.Rows.Count > 0)
            {
                dgvDSHocSinh.ClearSelection(); // Xóa bất kỳ lựa chọn nào
                dgvDSHocSinh.CurrentCell = null; // Bỏ focus khỏi ô hiện tại
            }
            pnlThongTinHocSinh.Dock = DockStyle.Fill;
            // [FIX 2: Xóa trắng vùng chi tiết khi mới load]
            ResetChiTietArea();
        }
        private void radDaBHYT_CheckedChanged(object sender, EventArgs e)
        {
            // NẾU ĐANG TẢI DỮ LIỆU TỪ SQL -> KHÔNG LÀM GÌ CẢ (ĐỂ YÊN CHO NÓ HIỆN)
            if (dangTaiDuLieu) return;

            // Logic cũ của bạn giữ nguyên
            if (radDaBHYT.Checked)
            {
                cbBHYT.Enabled = true;
            }
            else
            {
                cbBHYT.Enabled = false;
                cbBHYT.SelectedIndex = -1;
                cbBHYT.Text = "";
            }
        }

        private void radDaBHTN_CheckedChanged(object sender, EventArgs e)
        {
            // NẾU ĐANG TẢI DỮ LIỆU -> DỪNG LẠI
            if (dangTaiDuLieu) return;

            // Logic cũ giữ nguyên
            if (radDaBHTN.Checked)
            {
                cbBHTN.Enabled = true;
            }
            else
            {
                cbBHTN.Enabled = false;
                cbBHTN.SelectedIndex = -1;
                cbBHTN.Text = "";
            }
        }
        private void LayDanhSachTenMon()
        {
            try
            {
                DataTable dt = kn.LayDuLieu("SELECT MaMon, TenMon FROM MONHOC");
                foreach (DataRow r in dt.Rows)
                {
                    if (!dicTenMon.ContainsKey(r["MaMon"].ToString()))
                        dicTenMon.Add(r["MaMon"].ToString(), r["TenMon"].ToString());
                }
            }
            catch { }
        }
        private void LoadDanhSachHocSinh()
        {
            try
            {
                // Lấy dữ liệu hiển thị lên Grid
                string sql = @"SELECT MaHS, Ho, TenLot, Ten, GioiTinh, NgaySinh, Lop, DiemTBCN, XepLoai, TinhTrang 
                       FROM HOCSINH 
                       ORDER BY Lop ASC, Ten ASC, Ho ASC, TenLot ASC";

                DataTable dt = kn.LayDuLieu(sql);
                dgvDSHocSinh.DataSource = dt;

                // Định dạng bảng
                DinhDangBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
            }
        }
        
        private void DinhDangBang()
        {
            // 1. CẤU HÌNH CHUNG (MÀU SẮC & ĐƯỜNG KẺ)
            dgvDSHocSinh.ReadOnly = true;

            dgvDSHocSinh.AllowUserToAddRows = false;
            dgvDSHocSinh.RowHeadersVisible = false;
            dgvDSHocSinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDSHocSinh.BackgroundColor = Color.White;
            dgvDSHocSinh.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dgvDSHocSinh.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvDSHocSinh.GridColor = Color.Black;

            // Header: Màu xanh đậm thống nhất
            dgvDSHocSinh.EnableHeadersVisualStyles = false;
            dgvDSHocSinh.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvDSHocSinh.ColumnHeadersHeight = 45;
            dgvDSHocSinh.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dgvDSHocSinh.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvDSHocSinh.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvDSHocSinh.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Dòng: Trắng xen kẽ Xanh nhạt
            dgvDSHocSinh.DefaultCellStyle.BackColor = Color.White;
            dgvDSHocSinh.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255); // AliceBlue

            // Màu khi được chọn: LightSteelBlue (Nhẹ nhàng)
            dgvDSHocSinh.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvDSHocSinh.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvDSHocSinh.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // 2. ĐẶT TÊN CỘT TIẾNG VIỆT (CHUNG)
            var cols = dgvDSHocSinh.Columns;

            if (cols.Contains("MaHS")) { cols["MaHS"].HeaderText = "Mã Số"; cols["MaHS"].Width = 80; }
            if (cols.Contains("Ho")) { cols["Ho"].HeaderText = "Họ"; cols["Ho"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; }
            if (cols.Contains("TenLot")) cols["TenLot"].HeaderText = "Tên Lót";
            if (cols.Contains("Ten")) { cols["Ten"].HeaderText = "Tên"; cols["Ten"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; }
            if (cols.Contains("Lop")) cols["Lop"].HeaderText = "Lớp";
            if (cols.Contains("GioiTinh")) cols["GioiTinh"].HeaderText = "Giới Tính";
            if (cols.Contains("NgaySinh")) cols["NgaySinh"].HeaderText = "Ngày Sinh";
            if (cols.Contains("TinhTrang")) cols["TinhTrang"].HeaderText = "Tình Trạng";

            // 3. XỬ LÝ THỨ TỰ CỘT & TÊN RIÊNG
            List<string> thuTuCot = new List<string>();

            if (cheDoHienThi == "HocSinh")
            {
                thuTuCot.AddRange(new string[] { "MaHS", "Ho", "TenLot", "Ten", "Lop", "GioiTinh", "NgaySinh" });

                if (cols.Contains("DiemTBCN"))
                {
                    cols["DiemTBCN"].HeaderText = "ĐTB Năm";
                    cols["DiemTBCN"].DefaultCellStyle.Format = "N2";
                    cols["DiemTBCN"].DefaultCellStyle.ForeColor = Color.Red;
                    thuTuCot.Add("DiemTBCN");
                }
                if (cols.Contains("XepLoai")) { cols["XepLoai"].HeaderText = "Xếp Loại"; thuTuCot.Add("XepLoai"); }
                if (cols.Contains("TinhTrang")) thuTuCot.Add("TinhTrang");
            }
            else if (cheDoHienThi == "Diem")
            {
                thuTuCot.AddRange(new string[] { "MaHS", "Ho", "TenLot", "Ten", "Lop" });
                foreach (var item in tenMonHoc)
                {
                    if (cols.Contains(item.Key))
                    {
                        cols[item.Key].HeaderText = item.Value;
                        cols[item.Key].DefaultCellStyle.Format = "N2";
                        thuTuCot.Add(item.Key);
                    }
                }
                if (cols.Contains("DiemTongKet"))
                {
                    cols["DiemTongKet"].HeaderText = "Điểm Trung Bình";
                    cols["DiemTongKet"].DefaultCellStyle.Format = "N2";
                    cols["DiemTongKet"].DefaultCellStyle.ForeColor = Color.Red;
                    cols["DiemTongKet"].DefaultCellStyle.Font = new Font(dgvDSHocSinh.Font, FontStyle.Bold);
                    thuTuCot.Add("DiemTongKet");
                }
                if (cols.Contains("XepLoai")) { cols["XepLoai"].HeaderText = "Xếp Loại"; thuTuCot.Add("XepLoai"); }
            }
            else if (cheDoHienThi == "KhoanPhi")
            {
                thuTuCot.AddRange(new string[] { "MaHS", "Ho", "TenLot", "Ten", "Lop" });

                // ĐỔI TÊN CỘT PHÍ (Có dấu đầy đủ)
                if (cols.Contains("HocPhi")) { cols["HocPhi"].HeaderText = "Học Phí"; cols["HocPhi"].DefaultCellStyle.Format = "N0"; thuTuCot.Add("HocPhi"); }

                if (cols.Contains("DaDong_BHYT")) { cols["DaDong_BHYT"].HeaderText = "Đóng BHYT"; thuTuCot.Add("DaDong_BHYT"); }
                if (cols.Contains("Thang_BHYT")) { cols["Thang_BHYT"].HeaderText = "Số Tháng BHYT"; thuTuCot.Add("Thang_BHYT"); }

                if (cols.Contains("DaDong_BHTN")) { cols["DaDong_BHTN"].HeaderText = "Đóng BHTN"; thuTuCot.Add("DaDong_BHTN"); }
                if (cols.Contains("Muc_BHTN")) { cols["Muc_BHTN"].HeaderText = "Mức Đóng BHTN"; thuTuCot.Add("Muc_BHTN"); }
                if (cols.Contains("NgayDong"))
                {
                    cols["NgayDong"].HeaderText = "Ngày Đóng";
                    cols["NgayDong"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    thuTuCot.Add("NgayDong");
                }
                if (cols.Contains("TongTien"))
                {
                    cols["TongTien"].HeaderText = "Tổng Tiền";
                    cols["TongTien"].DefaultCellStyle.Format = "N0";
                    cols["TongTien"].DefaultCellStyle.ForeColor = Color.Blue;
                    cols["TongTien"].DefaultCellStyle.Font = new Font(dgvDSHocSinh.Font, FontStyle.Bold);
                    thuTuCot.Add("TongTien");
                }
            }

            // 4. ÁP DỤNG THỨ TỰ
            int index = 0;
            foreach (string tenCot in thuTuCot)
            {
                if (cols.Contains(tenCot))
                {
                    cols[tenCot].DisplayIndex = index++;
                }
            }
        }
        // 2. HÀM TẢI COMBOBOX LỚP
        private void LoadComboBoxLop()
        {
            try
            {
                string sql = "SELECT MaLop FROM LOP";
                DataTable dt = kn.LayDuLieu(sql);
                cbLop.DataSource = dt;
                cbLop.DisplayMember = "MaLop";
                cbLop.ValueMember = "MaLop";
                cbLop.SelectedIndex = -1;
            }
            catch { }
        }
        // Hàm phụ trợ: Duyệt GridView và Insert vào bảng DIEM
        // --- HÀM NÀY DÙNG ĐỂ LƯU ĐIỂM TỪ LƯỚI VÀO SQL ---
        private void LuuDiemTuBang(DataGridView dgv, int hocKy)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Lấy Mã Môn (Cột này đã bị ẩn nhưng vẫn lấy được giá trị)
                if (row.Cells["MaMon"].Value == null) continue; // Bỏ qua nếu lỗi
                string maMon = row.Cells["MaMon"].Value.ToString();

                // Hàm con để lấy giá trị số (nếu trống thì trả về 0)
                object GetVal(string colName)
                {
                    var val = row.Cells[colName].Value;
                    if (val == null || string.IsNullOrWhiteSpace(val.ToString())) return 0;
                    return Convert.ToDouble(val);
                }

                // Câu lệnh INSERT (Vì đây là học sinh mới, chắc chắn chưa có điểm -> Luôn Insert)
                string sql = @"INSERT INTO DIEM (MaHS, MaMon, HocKy, NamHoc, DiemTX1, DiemTX2, DiemTX3, DiemTX4, DiemGK, DiemCK) 
                       VALUES (@Ma, @Mon, @HK, '2024-2025', @T1, @T2, @T3, @T4, @GK, @CK)";

                kn.ThucThi(sql,
                    new string[] { "@Ma", "@Mon", "@HK", "@T1", "@T2", "@T3", "@T4", "@GK", "@CK" },
                    new object[] {
                txtMaHS.Text, maMon, hocKy,
                GetVal("DiemTX1"), GetVal("DiemTX2"), GetVal("DiemTX3"), GetVal("DiemTX4"),
                GetVal("DiemGK"), GetVal("DiemCK")
                    });
            }
        }
        // 3. CHỨC NĂNG THÊM (Thêm trực tiếp + Tạo điểm rỗng)
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập liệu
            if (string.IsNullOrEmpty(txtMaHS.Text)) return;

            try
            {
                // 1. Thêm vào bảng HOCSINH
                string[] parts = txtHoTen.Text.Trim().Split(' ');
                string ho = parts[0];
                string ten = parts[parts.Length - 1];
                string tenLot = parts.Length > 2 ? string.Join(" ", parts, 1, parts.Length - 2) : "";

                string sqlHS = "INSERT INTO HOCSINH (MaHS, Ho, TenLot, Ten, GioiTinh, NgaySinh, Lop, TinhTrang) VALUES (@Ma, @Ho, @Lot, @Ten, @GT, @NS, @Lop, N'Đang học')";
                kn.ThucThi(sqlHS,
                    new string[] { "@Ma", "@Ho", "@Lot", "@Ten", "@GT", "@NS", "@Lop" },
                    new object[] { txtMaHS.Text, ho, tenLot, ten, (radNam.Checked ? "Nam" : "Nữ"), dtpNgaySinh.Value, cbLop.Text });

                // 2. TẠO BẢNG ĐIỂM RỖNG (ĐỂ NULL)
                // Vì đã chạy lệnh SQL ở Bước 1, nên bây giờ code này sẽ CHẠY NGON LÀNH
                DataTable dtMon = kn.LayDuLieu("SELECT MaMon FROM MONHOC");

                // Câu lệnh Insert giá trị NULL (CSDL bây giờ đã cho phép)
                string sqlDiem = @"INSERT INTO DIEM (MaHS, MaMon, HocKy, NamHoc, DiemGK, DiemCK, DiemTX1, DiemTX2, DiemTX3, DiemTX4) 
                           VALUES (@Ma, @Mon, @HK, '2024-2025', NULL, NULL, NULL, NULL, NULL, NULL)";

                foreach (DataRow r in dtMon.Rows)
                {
                    string mm = r["MaMon"].ToString();
                    // Tạo 2 học kỳ rỗng cho mỗi môn
                    kn.ThucThi(sqlDiem, new string[] { "@Ma", "@Mon", "@HK" }, new object[] { txtMaHS.Text, mm, 1 });
                    kn.ThucThi(sqlDiem, new string[] { "@Ma", "@Mon", "@HK" }, new object[] { txtMaHS.Text, mm, 2 });
                }

                // 3. Tạo Phí Rỗng (Giữ nguyên 0 vì tiền nong thì nên là 0 thay vì null)
                // --- 3. TẠO KHOẢN PHÍ (ĐÃ SỬA LỖI CHECK CONSTRAINT) ---

                // A. Xử lý Học phí (DaDong_HocPhi: 1 hoặc 0)
                // --- PHẦN 3 CỦA NÚT THÊM (Form1.cs) ---

                // A. Xử lý Học phí
                int trangThaiHocPhi = radDa.Checked ? 1 : 0;

                // B. Xử lý BHYT (Gửi NULL nếu chưa đóng)
                int dongBHYT = radDaBHYT.Checked ? 1 : 0;
                object valThangBHYT = DBNull.Value;
                if (dongBHYT == 1 && !string.IsNullOrEmpty(cbBHYT.Text))
                {
                    string s = cbBHYT.Text.Replace(" tháng", "").Trim();
                    int t;
                    if (int.TryParse(s, out t)) valThangBHYT = t;
                }

                // C. Xử lý BHTN (Gửi NULL nếu chưa đóng)
                int dongBHTN = radDaBHTN.Checked ? 1 : 0;
                object valMucBHTN = DBNull.Value;
                if (dongBHTN == 1 && cbBHTN.SelectedIndex >= 0)
                {
                    valMucBHTN = cbBHTN.SelectedIndex + 1;
                }

                // D. CÂU LỆNH INSERT (ĐÃ BỔ SUNG NGAYDONG)
                string sqlPhi = @"INSERT INTO KHOANPHI (MaHS, NamHoc, DaDong_HocPhi, DaDong_BHYT, Thang_BHYT, DaDong_BHTN, Muc_BHTN, NgayDong) 
                  VALUES (@Ma, '2024-2025', @DaDongHP, @BHYT, @Thang, @BHTN, @Muc, @Ngay)";

                kn.ThucThi(sqlPhi,
                    new string[] { "@Ma", "@DaDongHP", "@BHYT", "@Thang", "@BHTN", "@Muc", "@Ngay" },
                    new object[] {
                    txtMaHS.Text,
                    trangThaiHocPhi,
                    dongBHYT,
                    valThangBHYT,
                    dongBHTN,
                    valMucBHTN,
                    dtpNgayDong.Value // <-- Lưu giá trị từ DateTimePicker trên Form1
                                }
                            );

                MessageBox.Show("Thêm thành công!");
                LoadDanhSachHocSinh(); // Tải lại bảng, các ô điểm sẽ trắng tinh

                btnCapMK_Click(sender, e); // đã đổi thành hủy Reset form để nhập tiếp
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }

        }
        //4. CHỨC NĂNG SỬA(Mở FormSua)
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDSHocSinh.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn học sinh cần sửa!");
                return;
            }

            // Lấy Mã HS đang chọn
            string maHS = dgvDSHocSinh.CurrentRow.Cells["MaHS"].Value.ToString();

            // Mở Form Sửa
            FormSua frm = new FormSua(maHS, kn, SuaDoiMode.AdminEdit);

            // KHI FORM SỬA ĐÓNG LẠI -> CHẠY LỆNH NÀY
            frm.DuLieuDaCapNhat += () =>
            {
                // 1. Tải lại danh sách lưới (Grid)
                LoadDataToGridView();

                // 2. Tải lại thông tin chi tiết lên các ô nhập liệu (QUAN TRỌNG)
                // Nếu không có dòng này, Grid đổi nhưng các ô ở trên vẫn hiện cái cũ
                LoadThongTinChiTietHocSinh(maHS);
                LoadKhoanPhiLenForm(maHS);
                LoadDiemLenLuoi(maHS, 1, dgvHK1);
                LoadDiemLenLuoi(maHS, 2, dgvHK2);
                LoadBangTongKet(maHS);
            };

            frm.ShowDialog();
        }

        private void ResetBangNhapDiem(DataGridView dgv)
        {
            // 1. Ngắt kết nối nguồn dữ liệu cũ (nếu có)
            dgv.DataSource = null;
            dgv.Rows.Clear();

            try
            {
                // 2. Lấy danh sách Môn học từ CSDL
                DataTable dtMon = kn.LayDuLieu("SELECT MaMon, TenMon FROM MONHOC WHERE MaMon NOT IN ('CC', 'SHCN')");

                // 3. Duyệt từng môn và thêm dòng mới vào lưới (Điểm để rỗng "")
                foreach (DataRow r in dtMon.Rows)
                {
                    // Cấu trúc dòng thêm vào phải khớp với thứ tự cột bạn đã Setup
                    // (MaMon, TenMon, TX1, TX2, TX3, TX4, GK, CK)
                    dgv.Rows.Add(r["MaMon"], r["TenMon"], "", "", "", "", "", "");
                }
            }
            catch (Exception ex)
            {
                // Ẩn lỗi nếu chưa có môn học
            }
        }
        private void btnCapMK_Click(object sender, EventArgs e) //đã đổi thành nút hủy và hàm hủy
        {
            txtMaHS.Clear();
            txtHoTen.Clear();
            txtTongTien.Clear();
            cbLop.SelectedIndex = -1;
            radNam.Checked = false;
            radNu.Checked = false;
            dtpNgaySinh.Value = DateTime.Now;

            // reset các radio/combobox BHYT/BHTN/học phí nếu cần
            radDa.Checked = false;
            radChua.Checked = false;
            radDaBHYT.Checked = false;
            radChuaBHYT.Checked = false;
            cbBHYT.SelectedIndex = -1;
            radDaBHTN.Checked = false;
            radChuaBHTN.Checked = false;
            cbBHTN.SelectedIndex = -1;

            ResetBangNhapDiem(dgvHK1);
            ResetBangNhapDiem(dgvHK2);

            // Xóa bảng tổng kết cuối năm
            dgvTongKet.DataSource = null;
            dgvTongKet.Rows.Clear();

            // 3. Reset biến theo dõi (để hệ thống hiểu là đang chuẩn bị Thêm mới chứ không phải Sửa)
            maHSDangChon = "";
            SetCheDoNhap();
            // Reset focus về ô Mã HS để nhập luôn cho tiện
            txtMaHS.Focus();

        }

        private void dgvDSHocSinh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        // --- SỰ KIỆN CLICK VÀO DANH SÁCH (Đổ dữ liệu lên trên) ---

        // Hàm bật chế độ CHỈ XEM (Khóa nhập liệu)
        // Hàm bật chế độ CHỈ XEM (Giao diện đẹp hơn)
        private void SetCheDoXem()
        {
            // 1. Với TEXTBOX: Dùng ReadOnly = true và ép nền màu Trắng
            // (Mặc định ReadOnly nó hơi xám, ta ép màu trắng cho dễ đọc)
            SetTextBoxReadOnly(txtMaHS, true);
            SetTextBoxReadOnly(txtHoTen, true);

            // Ô tiền luôn luôn chỉ đọc
            Control[] c = this.Controls.Find("txtTienDaDong", true);
            if (c.Length > 0) SetTextBoxReadOnly((TextBox)c[0], true);


            // 2. Với RADIO BUTTON: Tắt AutoCheck
            // (Giúp nút vẫn hiện màu đen rõ ràng nhưng click vào không nhảy)
            radNam.AutoCheck = false;
            radNu.AutoCheck = false;
            radDa.AutoCheck = false;
            radChua.AutoCheck = false;
            radDaBHYT.AutoCheck = false;
            radChuaBHYT.AutoCheck = false;
            radDaBHTN.AutoCheck = false;
            radChuaBHTN.AutoCheck = false;


            // 3. Với COMBOBOX & DATE: Bắt buộc dùng Enabled = false
            // (Vì Winform không hỗ trợ ReadOnly cho mấy cái này)
            cbLop.Enabled = false;
            dtpNgaySinh.Enabled = false;

            cbBHYT.Enabled = false;
            cbBHTN.Enabled = false;
            dtpNgayDong.Enabled = false;

            // Khóa nút Thêm
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        // Hàm phụ trợ để set TextBox đẹp
        private void SetTextBoxReadOnly(TextBox txt, bool isReadOnly)
        {
            txt.ReadOnly = isReadOnly;
            if (isReadOnly)
            {
                txt.BackColor = Color.White; // Nền trắng
                txt.ForeColor = Color.Black; // Chữ đen
                txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; // Viền đơn giản
            }
            else
            {
                txt.BackColor = SystemColors.Window; // Màu mặc định
                txt.ForeColor = SystemColors.WindowText;
                txt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D; // Viền 3D mặc định
            }
        }
        // Hàm bật chế độ NHẬP LIỆU
        private void SetCheDoNhap()
        {
            // 1. Mở TextBox
            SetTextBoxReadOnly(txtMaHS, false);
            SetTextBoxReadOnly(txtHoTen, false);

            // Riêng ô tiền vẫn luôn khóa (nhưng vẫn giữ nền trắng cho đẹp)
            Control[] c = this.Controls.Find("txtTienDaDong", true);
            if (c.Length > 0)
            {
                SetTextBoxReadOnly((TextBox)c[0], true);
                c[0].Text = "";
            }

            // 2. Mở Radio Button (Bật lại AutoCheck)
            radNam.AutoCheck = true;
            radNu.AutoCheck = true;

            radDa.AutoCheck = true;
            radChua.AutoCheck = true;

            radDaBHYT.AutoCheck = true;
            radChuaBHYT.AutoCheck = true;

            radDaBHTN.AutoCheck = true;
            radChuaBHTN.AutoCheck = true;

            // 3. Mở ComboBox & Date
            cbLop.Enabled = true;
            dtpNgaySinh.Enabled = true;

            // Lưu ý: Mấy cái này mở hay không tùy thuộc vào RadioButton (sự kiện CheckedChanged sẽ lo)
            // Nên ở đây ta cứ để theo logic của RadioButton, hoặc reset về false chờ sự kiện kích hoạt
            cbBHYT.Enabled = radDaBHYT.Checked;
            cbBHTN.Enabled = radDaBHTN.Checked;
            dtpNgayDong.Enabled = true;

            // Nút bấm
            btnThem.Enabled = true;
            btnSua.Enabled = false; // Đang nhập mới thì không sửa/xóa
            btnXoa.Enabled = false;

            txtMaHS.Focus();
        }
        private void dgvDSHocSinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDSHocSinh.Rows[e.RowIndex].Cells["MaHS"].Value == null)
            {
                ResetChiTietArea();
                return;
            }

            try
            {
                // 1. Lấy Mã HS (Cột này luôn tồn tại dù ở chế độ nào)
                DataGridViewRow row = dgvDSHocSinh.Rows[e.RowIndex];

                // Kiểm tra xem cột MaHS có tồn tại không để tránh lỗi
                string maHS = "";
                if (dgvDSHocSinh.Columns.Contains("MaHS"))
                    maHS = row.Cells["MaHS"].Value.ToString();
                else return; // Nếu không có mã thì thoát

                maHSDangChon = maHS; // Lưu lại để dùng cho nút Sửa/Xóa

                // 2. Truy vấn CSDL để lấy thông tin chi tiết (Thay vì lấy từ lưới)
                LoadThongTinChiTietHocSinh(maHS);

                // 3. Tải Điểm lên bảng trên
                LoadDiemLenLuoi(maHS, 1, dgvHK1);
                LoadDiemLenLuoi(maHS, 2, dgvHK2);
                LoadBangTongKet(maHS);

                // 4. Tải Phí lên các ô nhập
                LoadKhoanPhiLenForm(maHS);
                SetCheDoXem();
            }
            catch (Exception ex)
            {
                // Không hiện lỗi để tránh spam messagebox khi click nhầm
                Console.WriteLine(ex.Message);
            }
        }

        // Hàm phụ trợ: Lấy thông tin từ DB đổ vào TextBox
        private void LoadThongTinChiTietHocSinh(string maHS)
        {
            string sql = $"SELECT * FROM HOCSINH WHERE MaHS = '{maHS}'";
            DataTable dt = kn.LayDuLieu(sql);
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                txtMaHS.Text = r["MaHS"].ToString();
                txtHoTen.Text = $"{r["Ho"]} {r["TenLot"]} {r["Ten"]}".Replace("  ", " ").Trim();

                // Gán an toàn cho ComboBox Lớp
                if (cbLop.Items.Count > 0) cbLop.Text = r["Lop"].ToString();

                // Gán ngày sinh
                if (r["NgaySinh"] != DBNull.Value)
                    dtpNgaySinh.Value = Convert.ToDateTime(r["NgaySinh"]);

                // Gán giới tính
                if (r["GioiTinh"].ToString() == "Nam") radNam.Checked = true;
                else radNu.Checked = true;
            }
        }
        // Các hàm tiện ích
        private void ClearForm()
        {
            txtMaHS.Clear();
            txtHoTen.Clear();
            cbLop.SelectedIndex = -1;
            radNam.Checked = true;
            dtpNgaySinh.Value = DateTime.Now;
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dgvDSHocSinh.CurrentRow == null) return;
            string maHS = dgvDSHocSinh.CurrentRow.Cells["MaHS"].Value.ToString();

            if (MessageBox.Show($"Xóa học sinh {maHS} và các thông tin liên quan?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    // --- 1. SAO LƯU DỮ LIỆU TRƯỚC KHI XÓA (QUAN TRỌNG) ---
                    dtBackup_HocSinh = kn.LayDuLieu($"SELECT * FROM HOCSINH WHERE MaHS = '{maHS}'");
                    dtBackup_Diem = kn.LayDuLieu($"SELECT * FROM DIEM WHERE MaHS = '{maHS}'");
                    dtBackup_KhoanPhi = kn.LayDuLieu($"SELECT * FROM KHOANPHI WHERE MaHS = '{maHS}'");

                    coDuLieuHoanTac = true;

                    // --- 2. TIẾN HÀNH XÓA ---
                    kn.ThucThi($"DELETE FROM DanhGiaGV WHERE MaHS_Gui = '{maHS}'");
                    kn.ThucThi($"DELETE FROM KhieuNai WHERE MaHS = '{maHS}'");
                    kn.ThucThi($"DELETE FROM ThongBaoHocSinh WHERE MaHS = '{maHS}'");
                    kn.ThucThi($"DELETE FROM DIEM WHERE MaHS = '{maHS}'");
                    kn.ThucThi($"DELETE FROM KHOANPHI WHERE MaHS = '{maHS}'");
                    kn.ThucThi($"DELETE FROM TAIKHOAN WHERE TenDangNhap = '{maHS}'");
                    kn.ThucThi($"DELETE FROM HOCSINH WHERE MaHS = '{maHS}'");

                    MessageBox.Show("Đã xóa. Bạn có thể Hoàn tác nếu muốn.");

                    // Reset giao diện
                    LoadDataToGridView();
                    btnCapMK_Click(sender, e);//đổi nút không đổi tên được
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xóa: " + ex.Message); }
            }
        }

        private void btnHoanTac_Click(object sender, EventArgs e)
        {
            if (!coDuLieuHoanTac || dtBackup_HocSinh == null || dtBackup_HocSinh.Rows.Count == 0) return;

            try
            {
                // --- 1. KHÔI PHỤC HỌC SINH ---
                DataRow rHS = dtBackup_HocSinh.Rows[0];
                string maHS = rHS["MaHS"].ToString();

                string sqlHS = @"INSERT INTO HOCSINH (MaHS, Ho, TenLot, Ten, GioiTinh, NgaySinh, Lop, TinhTrang) 
                         VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)";

                kn.ThucThi(sqlHS,
                    new string[] { "@p1", "@p2", "@p3", "@p4", "@p5", "@p6", "@p7", "@p8" },
                    new object[] { rHS["MaHS"], rHS["Ho"], rHS["TenLot"], rHS["Ten"], rHS["GioiTinh"], rHS["NgaySinh"], rHS["Lop"], rHS["TinhTrang"] });

                // --- 2. KHÔI PHỤC KHOẢN PHÍ (Insert lại đúng dữ liệu cũ) ---
                if (dtBackup_KhoanPhi.Rows.Count > 0)
                {
                    DataRow rKP = dtBackup_KhoanPhi.Rows[0];
                    string sqlPhi = @"INSERT INTO KHOANPHI (MaHS, NamHoc, DaDong_HocPhi, DaDong_BHYT, Thang_BHYT, DaDong_BHTN, Muc_BHTN, NgayDong) 
                              VALUES (@Ma, @Nam, @HP, @BHYT, @Thang, @BHTN, @Muc, @Ngay)";

                    kn.ThucThi(sqlPhi,
                        new string[] { "@Ma", "@Nam", "@HP", "@BHYT", "@Thang", "@BHTN", "@Muc", "@Ngay" },
                        new object[] {
                    rKP["MaHS"], rKP["NamHoc"],
                    rKP["DaDong_HocPhi"], rKP["DaDong_BHYT"],
                    rKP["Thang_BHYT"], rKP["DaDong_BHTN"],
                    rKP["Muc_BHTN"], rKP["NgayDong"]
                        });
                }

                // --- 3. KHÔI PHỤC ĐIỂM (Duyệt qua từng dòng điểm cũ để Insert lại) ---
                if (dtBackup_Diem.Rows.Count > 0)
                {
                    string sqlDiem = @"INSERT INTO DIEM (MaHS, MaMon, HocKy, NamHoc, DiemTX1, DiemTX2, DiemTX3, DiemTX4, DiemGK, DiemCK) 
                               VALUES (@Ma, @Mon, @HK, @Nam, @T1, @T2, @T3, @T4, @GK, @CK)";

                    foreach (DataRow rD in dtBackup_Diem.Rows)
                    {
                        kn.ThucThi(sqlDiem,
                            new string[] { "@Ma", "@Mon", "@HK", "@Nam", "@T1", "@T2", "@T3", "@T4", "@GK", "@CK" },
                            new object[] {
                        rD["MaHS"], rD["MaMon"], rD["HocKy"], rD["NamHoc"],
                        rD["DiemTX1"], rD["DiemTX2"], rD["DiemTX3"], rD["DiemTX4"],
                        rD["DiemGK"], rD["DiemCK"]
                            });
                    }
                }

                // --- 4. HOÀN TẤT ---
                MessageBox.Show("Đã khôi phục hoàn toàn dữ liệu (Hồ sơ, Điểm, Phí).");
                LoadDataToGridView();
                coDuLieuHoanTac = false; // Reset cờ
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hoàn tác: " + ex.Message);
            }
        }
        private void LoadComboBoxTimKiem()
        {
            cboCotTimKiem.Items.Clear();
            cboCotTimKiem.Items.AddRange(new string[] { "Mã Số", "Họ Tên", "Lớp" });
            cboCotTimKiem.SelectedIndex = 0;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTuKhoa.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa)) return;

            string cot = cboCotTimKiem.SelectedItem.ToString();
            string sql = ""; // Câu lệnh lấy MaHS

            // A. NHÓM TÌM TRONG BẢNG [HOCSINH]
            if (cot == "Mã học sinh") sql = $"SELECT MaHS FROM HOCSINH WHERE MaHS LIKE '%{tuKhoa}%'";
            else if (cot == "Họ") sql = $"SELECT MaHS FROM HOCSINH WHERE Ho LIKE N'%{tuKhoa}%'";
            else if (cot == "Tên lót") sql = $"SELECT MaHS FROM HOCSINH WHERE TenLot LIKE N'%{tuKhoa}%'";
            else if (cot == "Tên") sql = $"SELECT MaHS FROM HOCSINH WHERE Ten LIKE N'%{tuKhoa}%'";
            else if (cot == "Lớp") sql = $"SELECT MaHS FROM HOCSINH WHERE Lop LIKE '%{tuKhoa}%'";
            else if (cot == "Giới tính") sql = $"SELECT MaHS FROM HOCSINH WHERE GioiTinh = N'{tuKhoa}'"; // So khớp chính xác
            else if (cot == "Xếp loại") sql = $"SELECT MaHS FROM HOCSINH WHERE XepLoai = N'{tuKhoa}'";

            // B. NHÓM TÌM TRONG BẢNG [KHOANPHI] (JOIN ĐỂ LẤY MAHS)
            else
            {
                // Xử lý chuyển đổi "Đã đóng" -> 1, "Chưa" -> 0
                int trangThai = (tuKhoa.ToLower().Contains("đã") || tuKhoa.Contains("1") || tuKhoa.ToLower() == "có") ? 1 : 0;

                if (cot == "Đã đóng BHYT")
                    sql = $"SELECT MaHS FROM KHOANPHI WHERE DaDong_BHYT = {trangThai}";

                else if (cot == "Đã đóng BHTN")
                    sql = $"SELECT MaHS FROM KHOANPHI WHERE DaDong_BHTN = {trangThai}";

                else if (cot == "Số tháng BHYT")
                {
                    // Kiểm tra xem nhập số hay chữ
                    if (int.TryParse(tuKhoa, out int thang))
                        sql = $"SELECT MaHS FROM KHOANPHI WHERE Thang_BHYT = {thang}";
                    else
                        MessageBox.Show("Vui lòng nhập số tháng!");
                }
                else if (cot == "Loại BHTN")
                {
                    // Lấy số mức (Ví dụ nhập "Mức 1" -> lấy số 1)
                    string soMuc = System.Text.RegularExpressions.Regex.Match(tuKhoa, @"\d+").Value;
                    if (string.IsNullOrEmpty(soMuc)) soMuc = tuKhoa; // Nếu người dùng chỉ nhập số "1"

                    sql = $"SELECT MaHS FROM KHOANPHI WHERE Muc_BHTN = {soMuc}";
                }
            }

            // --- THỰC THI TÌM KIẾM ---
            if (!string.IsNullOrEmpty(sql))
            {
                DataTable dtResult = kn.LayDuLieu(sql);

                if (dtResult.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả nào!");
                    return;
                }

                // Lưu danh sách MaHS vào bộ nhớ đệm
                ketQuaMaHS.Clear();
                foreach (DataRow r in dtResult.Rows)
                {
                    ketQuaMaHS.Add(r["MaHS"].ToString());
                }

                // Kích hoạt chế độ tìm kiếm và tải lại bảng
                dangTimKiem = true;
                LoadDataToGridView(); // Hàm này sẽ tự lọc theo ketQuaMaHS (như code trước tôi gửi)

                MessageBox.Show($"Tìm thấy {ketQuaMaHS.Count} kết quả.");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            if (cboCotTimKiem.Items.Count > 0) cboCotTimKiem.SelectedIndex = 0; // Trả về dòng đầu tiên (ví dụ: Mã HS)

            // 2. Tắt chế độ tìm kiếm
            dangTimKiem = false;
            ketQuaMaHS.Clear(); // Xóa danh sách đệm

            // 3. Tải lại danh sách chính (Full dữ liệu)
            LoadDataToGridView();
            MessageBox.Show("Đã làm mới danh sách.");
        }
        private void ChuyenCheDo(string mode)
        {
            cheDoHienThi = mode;
            //Không reset biến 'dangTimKiem' ở đây!
            // Để nếu đang tìm kiếm thì nó vẫn giữ nguyên trạng thái true.

            // 3. Gọi hàm tải dữ liệu
            // Hàm này (đã sửa ở bước trước) sẽ tự kiểm tra:
            // Nếu dangTimKiem = true -> Nó sẽ lọc theo danh sách mã HS đã tìm thấy.
            // Nếu dangTimKiem = false -> Nó tải toàn bộ.
            LoadDataToGridView();
        }
        private void danhSáchHọcSinhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChuyenCheDo("HocSinh");
        }

        private void danhSáchĐiểmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChuyenCheDo("Diem");
        }

        private void khoảnPhíToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChuyenCheDo("KhoanPhi");
        }


        private void KhoiTaoBangNhapDiem(DataGridView dgv)
        {
            // 1. Ngắt kết nối dữ liệu cũ (Quan trọng để tránh lỗi "Cannot clear this list")
            dgv.DataSource = null;
            dgv.Rows.Clear();

            try
            {
                // 2. Lấy danh sách môn từ CSDL
                DataTable dtMon = kn.LayDuLieu("SELECT MaMon, TenMon FROM MONHOC");

                foreach (DataRow r in dtMon.Rows)
                {
                    // 3. Thêm dòng mới: Mã môn, Tên môn, các điểm để trống
                    // Lưu ý: Đảm bảo bạn đã SetupBangDiemChiTiet() trước đó để có cột
                    dgv.Rows.Add(r["MaMon"], r["TenMon"], "", "", "", "", "", "");
                }
            }
            catch { }
        }
        private void LoadDataToGridView()
        {
            try
            {
                string sql = "";

                // --- PHẦN 1: CÂU SQL GỐC (TUYỆT ĐỐI KHÔNG ĐƯỢC CÓ "ORDER BY" Ở ĐÂY) ---
                if (cheDoHienThi == "HocSinh")
                {
                    // Chế độ 1: Thông tin cơ bản
                    // Lưu ý: Tôi đã bỏ ORDER BY ở dòng này đi để tránh lỗi
                    sql = @"SELECT MaHS, Ho, TenLot, Ten, GioiTinh, NgaySinh, Lop, DiemTBCN, XepLoai, TinhTrang 
                    FROM HOCSINH";
                }
                else if (cheDoHienThi == "KhoanPhi")
                {
                    // Thêm kp.NgayDong vào câu SELECT
                    sql = @"SELECT hs.MaHS, hs.Ho, hs.TenLot, hs.Ten, hs.Lop, 
                           kp.HocPhi, 
                           CASE WHEN kp.DaDong_BHYT = 1 THEN N'Đã đóng' ELSE N'Chưa' END AS DaDong_BHYT,
                           kp.Thang_BHYT, 
                           CASE WHEN kp.DaDong_BHTN = 1 THEN N'Đã đóng' ELSE N'Chưa' END AS DaDong_BHTN,
                           CASE 
                               WHEN kp.Muc_BHTN = 1 THEN N'Mức 1: 110.000'
                               WHEN kp.Muc_BHTN = 2 THEN N'Mức 2: 165.000'
                               WHEN kp.Muc_BHTN = 3 THEN N'Mức 3: 220.000'
                               WHEN kp.Muc_BHTN = 4 THEN N'Mức 4: 275.000'
                               ELSE ''
                           END AS Muc_BHTN,
                           kp.NgayDong, -- <--- ĐÃ THÊM CỘT NÀY
                           kp.TongTien
                    FROM KHOANPHI kp 
                    JOIN HOCSINH hs ON kp.MaHS = hs.MaHS";
                }
                else if (cheDoHienThi == "Diem")
                {
                    // SỬA SQL: TỰ TÍNH TOÁN ĐIỂM CẢ NĂM THEO HỆ SỐ 
                    // (HK1 + HK2*2) / 3
                    // Thay vì lấy cột có sẵn, ta tính trực tiếp từ bảng DIEM để đảm bảo chính xác
                    sql = @"
                        SELECT * FROM (
                            SELECT 
                                hs.MaHS, hs.Ho, hs.TenLot, hs.Ten, hs.Lop, 
                                hs.DiemTBCN AS [DiemTongKet], 
                                hs.XepLoai,
                                T.MaMon, 
                                T.DiemMon
                            FROM HOCSINH hs 
                            LEFT JOIN (
                                 -- Subquery: Tính ĐTB Năm cho từng môn
                                 SELECT 
                                    MaHS, MaMon,
                                    CAST(
                                        CASE 
                                            -- Chỉ tính khi CÓ ĐỦ điểm HK1 và HK2
                                            WHEN MAX(CASE WHEN HocKy = 1 THEN TBM END) IS NOT NULL 
                                             AND MAX(CASE WHEN HocKy = 2 THEN TBM END) IS NOT NULL 
                                            THEN 
                                                (MAX(CASE WHEN HocKy = 1 THEN TBM END) + 
                                                 MAX(CASE WHEN HocKy = 2 THEN TBM END) * 2) / 3.0
                                            ELSE NULL 
                                        END 
                                    AS DECIMAL(10, 2)) AS DiemMon
                                 FROM DIEM
                                 WHERE MaMon NOT IN ('CC', 'SHCN') -- Bỏ môn rác
                                 GROUP BY MaHS, MaMon
                            ) T ON hs.MaHS = T.MaHS
                        ) AS SourceTable
                        PIVOT (
                            MAX(DiemMon) 
                            FOR MaMon IN ([MH01], [MH02], [MH03], [MH04], [MH05], [MH06], [MH07], [MH08], [MH09], [MH10], [MH11])
                        ) AS PivotTable";
                }

                // --- PHẦN 2: LỌC TÌM KIẾM (NẾU CÓ) ---
                if (dangTimKiem && ketQuaMaHS.Count > 0)
                {
                    // Tạo chuỗi ID để lọc
                    string listID = "'" + string.Join("','", ketQuaMaHS) + "'";

                    // Lồng câu lệnh vào trong. Lúc này câu lệnh gốc KHÔNG CÓ ORDER BY nên sẽ không lỗi
                    sql = $"SELECT * FROM ({sql}) AS TempTable WHERE MaHS IN ({listID})";
                }

                // --- PHẦN 3: SẮP XẾP (CHỈ ĐƯỢC ĐẶT Ở CUỐI CÙNG) ---
                // Chỉ sắp xếp khi đang ở chế độ xem danh sách Học Sinh cho đẹp
                sql += " ORDER BY Ten ASC, Ho ASC, TenLot ASC, Lop ASC";

                // --- PHẦN 4: THỰC THI ---
                DataTable dt = kn.LayDuLieu(sql);
                dgvDSHocSinh.DataSource = dt;

                // Định dạng lại bảng
                DinhDangBang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        // Hàm này vẽ ra các ô trống để nhập điểm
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

        // 2. Hàm tạo cột cho bảng Tổng Kết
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
        // --- HÀM TẢI ĐIỂM CHI TIẾT (Dùng cho HK1 và HK2) ---
        private void LoadDiemLenLuoi(string maHS, int hocKy, DataGridView dgv)
        {
            try
            {
                // Lấy MONHOC làm gốc, ghép với DIEM
                string sql = $@"
            SELECT 
                m.MaMon, 
                m.TenMon, 
                d.DiemTX1, d.DiemTX2, d.DiemTX3, d.DiemTX4, 
                d.DiemGK, d.DiemCK, 
                d.TBM
            FROM MONHOC m
            LEFT JOIN DIEM d ON m.MaMon = d.MaMon AND d.MaHS = '{maHS}' AND d.HocKy = {hocKy}
            WHERE m.MaMon NOT IN ('CC', 'SHCN')
            ORDER BY m.MaMon"; // Sắp xếp môn

                DataTable dt = kn.LayDuLieu(sql);
                dgv.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải điểm: " + ex.Message); }
        }

        // --- HÀM TẢI BẢNG TỔNG KẾT NĂM ---
        // TRONG FORM1.CS
        private void LoadBangTongKet(string maHS)
        {
            try
            {
                // SỬA CÂU SQL: Thêm điều kiện CASE WHEN để kiểm tra đủ 2 kỳ
                string sql = $@"
                    SELECT 
                        m.TenMon, 
                        CAST(d1.TBM AS DECIMAL(10,2)) AS TB_HK1, 
                        CAST(d2.TBM AS DECIMAL(10,2)) AS TB_HK2, 
                
                        -- LOGIC MỚI: Phải có cả HK1 và HK2 (IS NOT NULL) mới được tính
                        CASE 
                            WHEN d1.TBM IS NOT NULL AND d2.TBM IS NOT NULL THEN 
                                 CAST((d1.TBM + d2.TBM * 2) / 3 AS DECIMAL(10,2))
                            ELSE NULL -- Nếu thiếu 1 trong 2 thì để trống
                        END AS TB_CaNam

                    FROM MONHOC m
                    LEFT JOIN DIEM d1 ON m.MaMon = d1.MaMon AND d1.MaHS = '{maHS}' AND d1.HocKy = 1
                    LEFT JOIN DIEM d2 ON m.MaMon = d2.MaMon AND d2.MaHS = '{maHS}' AND d2.HocKy = 2
                    WHERE m.MaMon NOT IN ('CC', 'SHCN')";

                dgvTongKet.DataSource = kn.LayDuLieu(sql);

                // Định dạng lại tên cột (nếu cần)
                if (dgvTongKet.Columns.Contains("TenMon")) dgvTongKet.Columns["TenMon"].HeaderText = "Môn Học";
                if (dgvTongKet.Columns.Contains("TB_HK1")) dgvTongKet.Columns["TB_HK1"].HeaderText = "TB HK1";
                if (dgvTongKet.Columns.Contains("TB_HK2")) dgvTongKet.Columns["TB_HK2"].HeaderText = "TB HK2";
                if (dgvTongKet.Columns.Contains("TB_CaNam"))
                {
                    dgvTongKet.Columns["TB_CaNam"].HeaderText = "Cả Năm";
                    // Đảm bảo giá trị NULL hiện là ô trống
                    dgvTongKet.Columns["TB_CaNam"].DefaultCellStyle.NullValue = "";
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải tổng kết: " + ex.Message); }
        }

        // --- HÀM TẢI KHOẢN PHÍ ---
        // --- HÀM LOAD KHOẢN PHÍ (Form1.cs) ---
        private void LoadKhoanPhiLenForm(string maHS)
        {
            // 1. BẬT CỜ: Báo hiệu "Code đang làm việc, cấm sự kiện phá đám"
            dangTaiDuLieu = true;

            try
            {
                string sql = $"SELECT * FROM KHOANPHI WHERE MaHS = '{maHS}' AND NamHoc = '2024-2025'";
                DataTable dt = kn.LayDuLieu(sql);

                Control[] txtTien = this.Controls.Find("txtTongTien", true);

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];

                    // --- XỬ LÝ BHYT ---
                    bool daDongBHYT = (r["DaDong_BHYT"] != DBNull.Value) && Convert.ToBoolean(r["DaDong_BHYT"]);

                    radDaBHYT.Checked = daDongBHYT;
                    radChuaBHYT.Checked = !daDongBHYT;

                    // Vì ta đã chặn sự kiện, ta phải tự tay Bật/Tắt Enabled
                    cbBHYT.Enabled = daDongBHYT;

                    if (daDongBHYT && r["Thang_BHYT"] != DBNull.Value)
                    {
                        // Gán thẳng Text
                        cbBHYT.Text = r["Thang_BHYT"].ToString() + " tháng";
                    }
                    else
                    {
                        cbBHYT.SelectedIndex = -1;
                        cbBHYT.Text = "";
                    }

                    // --- XỬ LÝ BHTN ---
                    bool daDongBHTN = (r["DaDong_BHTN"] != DBNull.Value) && Convert.ToBoolean(r["DaDong_BHTN"]);

                    radDaBHTN.Checked = daDongBHTN;
                    radChuaBHTN.Checked = !daDongBHTN;

                    // Tự tay Bật/Tắt
                    cbBHTN.Enabled = daDongBHTN;

                    if (daDongBHTN && r["Muc_BHTN"] != DBNull.Value)
                    {
                        int muc = Convert.ToInt32(r["Muc_BHTN"]);
                        if (muc > 0 && muc <= cbBHTN.Items.Count)
                            cbBHTN.SelectedIndex = muc - 1;
                        else
                            cbBHTN.Text = "Mức " + muc;
                    }
                    else
                    {
                        cbBHTN.SelectedIndex = -1;
                        cbBHTN.Text = "";
                    }

                    // --- HỌC PHÍ & NGÀY ĐÓNG ---
                    bool daDongHP = (r["DaDong_HocPhi"] != DBNull.Value) && Convert.ToBoolean(r["DaDong_HocPhi"]);
                    radDa.Checked = daDongHP;
                    radChua.Checked = !daDongHP;

                    if (dt.Columns.Contains("NgayDong") && r["NgayDong"] != DBNull.Value)
                        dtpNgayDong.Value = Convert.ToDateTime(r["NgayDong"]);
                    else
                        dtpNgayDong.Value = DateTime.Now;

                    // --- TỔNG TIỀN ---
                    if (txtTien.Length > 0)
                    {
                        if (dgvDSHocSinh.CurrentRow != null && dgvDSHocSinh.Columns.Contains("TongTien"))
                            txtTien[0].Text = dgvDSHocSinh.CurrentRow.Cells["TongTien"].FormattedValue.ToString();
                        else if (dt.Columns.Contains("TongTien") && r["TongTien"] != DBNull.Value)
                            txtTien[0].Text = string.Format("{0:N0} VNĐ", r["TongTien"]);
                        else
                            txtTien[0].Text = "0 VNĐ";
                    }
                }
                else
                {
                    // Reset form
                    radChua.Checked = true;
                    radChuaBHYT.Checked = true;
                    radChuaBHTN.Checked = true;
                    cbBHYT.Text = ""; cbBHTN.Text = "";
                    cbBHYT.Enabled = false; cbBHTN.Enabled = false;
                    dtpNgayDong.Value = DateTime.Now;
                    if (txtTien.Length > 0) txtTien[0].Text = "";
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi load phí: " + ex.Message); }
            finally
            {
                // 3. TẮT CỜ: "Code làm xong rồi, giờ người dùng bấm thoải mái"
                dangTaiDuLieu = false;
            }
        }
        private void cboCotTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCotTimKiem.SelectedItem == null) return;

            string cot = cboCotTimKiem.SelectedItem.ToString();

            // Cấu hình chế độ gợi ý
            txtTuKhoa.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtTuKhoa.AutoCompleteSource = AutoCompleteSource.CustomSource;
            var source = new AutoCompleteStringCollection();

            txtTuKhoa.Clear(); // Xóa ô tìm kiếm cũ

            try
            {
                // Xử lý từng trường hợp để nạp dữ liệu gợi ý
                switch (cot)
                {
                    case "Giới tính":
                        source.AddRange(new string[] { "Nam", "Nữ" });
                        break;

                    case "Lớp":
                        // Lấy danh sách lớp thực tế từ CSDL
                        DataTable dtLop = kn.LayDuLieu("SELECT DISTINCT Lop FROM HOCSINH");
                        foreach (DataRow r in dtLop.Rows) source.Add(r["Lop"].ToString());
                        break;

                    case "Xếp loại":
                        source.AddRange(new string[] { "Xuất sắc", "Giỏi", "Khá", "Trung bình", "Yếu", "Kém" });
                        break;

                    case "Đã đóng BHYT":
                    case "Đã đóng BHTN":
                        source.AddRange(new string[] { "Đã đóng", "Chưa đóng" });
                        break;

                    case "Loại BHTN":
                        source.AddRange(new string[] { "1", "2", "3", "4" }); // Hoặc "Mức 1", "Mức 2" tùy bạn muốn nhập
                        break;

                    case "Số tháng BHYT":
                        source.AddRange(new string[] { "3", "6", "9", "12" });
                        break;

                    // Với Họ, Tên, Mã HS: Có thể load từ DB nhưng nếu dữ liệu lớn thì nên để trống cho người dùng tự nhập
                    case "Tên":
                        DataTable dtTen = kn.LayDuLieu("SELECT DISTINCT Ten FROM HOCSINH");
                        foreach (DataRow r in dtTen.Rows) source.Add(r["Ten"].ToString());
                        break;
                }
            }
            catch { } // Bỏ qua lỗi nếu DB chưa có dữ liệu

            txtTuKhoa.AutoCompleteCustomSource = source;
        }
        // Form1.cs

        private void dgvDSHocSinh_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDSHocSinh.CurrentRow == null) return;

            try
            {
                // 1. Lấy MaHS từ cột MaHS (hoặc Mã Số)
                // Lưới Admin thường lấy tên cột gốc MaHS
                string maHS = dgvDSHocSinh.Rows[e.RowIndex].Cells["MaHS"].Value?.ToString();

                if (string.IsNullOrEmpty(maHS))
                    maHS = dgvDSHocSinh.Rows[e.RowIndex].Cells["Mã Số"].Value?.ToString();

                if (string.IsNullOrEmpty(maHS)) return;

                // 2. Mở Form Xem Đánh Giá
                // [LƯU Ý]: Đảm bảo biến kn đã được khai báo và khởi tạo trong Form1
                XemDanhGiaHocSinh frm = new XemDanhGiaHocSinh(maHS, this.kn);
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở đánh giá: " + ex.Message, "Lỗi Hệ thống");
            }
        }
        private void AnTatCaPanel()
        {
            // Dùng tên panel bạn đã đặt

            pnlThongTinHocSinh.Hide();
            pnlGiaoVien.Hide();
            pnlHoatDong.Hide();
        }
        private void chứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCaPanel(); // Giả định hàm này tồn tại
            pnlThongTinHocSinh.Show(); // Giả định đây là Panel chứa thông tin chi tiết

            // 2. Kiểm tra xem đã có học sinh nào được chọn trong lưới danh sách chưa
            if (dgvDSHocSinh.CurrentRow == null || dgvDSHocSinh.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn một học sinh trong danh sách bên dưới để xem thông tin chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // 3. Lấy Mã HS của dòng đang chọn (Cần đảm bảo cột này tồn tại)
                string maHSDangChon = dgvDSHocSinh.CurrentRow.Cells["MaHS"].Value.ToString();

                // 4. Khởi tạo cấu trúc lưới điểm chi tiết (Bắt buộc phải chạy trước khi load data)
                SetupBangDiemChiTiet(dgvHK1);
                SetupBangDiemChiTiet(dgvHK2);
                SetupBangTongKet(dgvTongKet);

                // 5. Tải dữ liệu chi tiết vào các control (TextBoxes, RadioButtons, ComboBoxes)
                LoadThongTinChiTietHocSinh(maHSDangChon);
                LoadKhoanPhiLenForm(maHSDangChon);

                // 6. Tải Điểm vào các lưới nhỏ
                LoadDiemLenLuoi(maHSDangChon, 1, dgvHK1); // Tải HK1
                LoadDiemLenLuoi(maHSDangChon, 2, dgvHK2); // Tải HK2
                LoadBangTongKet(maHSDangChon); // Tải Tổng kết
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết học sinh: " + ex.Message, "Lỗi Hệ thống");
            }
        }
        private void ResetChiTietArea()
        {
            // Xóa các TextBox chính
            txtMaHS.Clear();
            txtHoTen.Clear();
            txtTongTien.Clear();
            cbLop.SelectedIndex = -1;
            radNam.Checked = false;
            radNu.Checked = false;
            dtpNgaySinh.Value = DateTime.Now;

            // reset các radio/combobox BHYT/BHTN/học phí nếu cần
            radDa.Checked = false;
            radChua.Checked = false;
            radDaBHYT.Checked = false;
            radChuaBHYT.Checked = false;
            cbBHYT.SelectedIndex = -1;
            radDaBHTN.Checked = false;
            radChuaBHTN.Checked = false;
            cbBHTN.SelectedIndex = -1;

            // Reset các RadioButton về trạng thái ban đầu (ví dụ: Nam/Nữ về False)            

            // Reset các ô phí và điểm
            // (Bạn cần thêm code để reset tất cả các ô phí, radiobutton, combobox...)
            Control[] tienDaDong = this.Controls.Find("txtTienDaDong", true);
            if (tienDaDong.Length > 0) ((TextBox)tienDaDong[0]).Text = "0 VNĐ";

            // Xóa sạch dữ liệu trong các DataGridView chi tiết
            dgvHK1.DataSource = null;
            dgvHK2.DataSource = null;
            dgvTongKet.DataSource = null;
        }

        private void thôngTinGiáoViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCaPanel();
            pnlGiaoVien.Show();
            LoadComboBoxesGiaoVien();
            LoadDSLopCNVaoComboBox();  // Tải danh sách lớp (cho ComboBox Lớp Chủ Nhiệm)
            LoadDSMonVaoComboBox();

            LoadDataGiaoVien();

            if (cboMonDay.Items.Count > 0)
                cboMonDay.SelectedIndex = 0;
            cboLopChuNhiem.SelectedIndex = 0;
        }
        private void LoadDataGiaoVien()
        {
            try
            {
                // SQL: Lấy tất cả thông tin GV và LopChuNhiem (qua bảng LOP)
                string sql = @"
            SELECT 
                G.MaGV, 
                G.HoTen,
                G.NgaySinh,
                G.GioiTinh,               
                ISNULL(M.TenMon, G.MonGiangDay) AS TenMonHienThi,
                L.MaLop AS LopChuNhiemHienThi,
                G.SoDienThoai, 
                G.Email                               
            FROM GiaoVien G
            LEFT JOIN MONHOC M ON G.MonGiangDay = M.MaMon 
            LEFT JOIN LOP L ON G.MaGV = L.GVCN  -- LEFT JOIN để hiển thị cả GV không chủ nhiệm
            ORDER BY G.MaGV ASC"; // Sắp xếp theo mã GV

                daGiaoVien = new SqlDataAdapter(sql, kn.GetConnection());
                dtGiaoVien = new DataTable();

                // 2. Tự động sinh lệnh UPDATE/INSERT/DELETE
                new SqlCommandBuilder(daGiaoVien);
                daGiaoVien.Fill(dtGiaoVien);

                // 3. Bind và Format
                dgvGiaoVien.DataSource = dtGiaoVien;
                DinhDangGVTable(dgvGiaoVien);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách giáo viên: " + ex.Message);
            }
        }
        private void DinhDangGVTable(DataGridView dgv)
        {
            // FIX 1: Cho phép sửa trực tiếp TRÊN LƯỚI
            dgvGiaoVien.ReadOnly = false;
            dgv.AllowUserToAddRows = true; // Cho phép thêm mới từ dòng trống dưới cùng
            dgv.RowHeadersVisible = false;
            dgvGiaoVien.BackgroundColor = Color.White;
            dgvGiaoVien.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dgvGiaoVien.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvGiaoVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaoVien.GridColor = Color.Black;

            // Header: Màu xanh đậm thống nhất
            dgvGiaoVien.EnableHeadersVisualStyles = false;
            dgvGiaoVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvGiaoVien.ColumnHeadersHeight = 45;
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Dòng: Trắng xen kẽ Xanh nhạt
            dgvGiaoVien.DefaultCellStyle.BackColor = Color.White;
            dgvGiaoVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255); // AliceBlue

            // Màu khi được chọn: LightSteelBlue (Nhẹ nhàng)
            dgvGiaoVien.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvGiaoVien.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvGiaoVien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            // Đổi tên cột và thiết lập thuộc tính
            var cols = dgv.Columns;

            // MÃ GV: KHÔNG THỂ SỬA (FIXED)
            if (cols.Contains("MaGV")) { cols["MaGV"].HeaderText = "Mã GV"; cols["MaGV"].ReadOnly = true; }

            // TÊN GV: CÓ THỂ SỬA
            if (cols.Contains("HoTen")) cols["HoTen"].HeaderText = "Họ và Tên";
            if (cols.Contains("GioiTinh")) cols["GioiTinh"].HeaderText = "Giới tính";
            if (cols.Contains("NgaySinh")) cols["NgaySinh"].HeaderText = "Ngày Sinh";
            if (cols.Contains("SDT")) cols["SDT"].HeaderText = "SĐT";


            // CÁC CỘT JOIN (CHỈ ĐỂ XEM)
            if (cols.Contains("TenMonHienThi")) { cols["TenMonHienThi"].HeaderText = "Môn Giảng Dạy "; }
            if (cols.Contains("LopChuNhiemHienThi")) { cols["LopChuNhiemHienThi"].HeaderText = "Lớp Chủ Nhiệm"; }

            // TỰ ĐỘNG GIÃN CỘT           
        }
        // Nạp dữ liệu môn học và lớp vào các ComboBox
        private void LoadComboBoxesGiaoVien()
        {
            // Lấy danh sách Môn học (trừ CC/SHCN)
            string sqlMon = "SELECT MaMon, TenMon FROM MONHOC WHERE MaMon NOT IN ('CC', 'SHCN')";
            DataTable dtMon = kn.LayDuLieu(sqlMon);
            cboMonDay.DataSource = dtMon;
            cboMonDay.DisplayMember = "TenMon";
            cboMonDay.ValueMember = "MaMon";
            cboMonDay.SelectedIndex = -1; // Chọn không gì cả

            // Lấy danh sách Lớp (cho việc chủ nhiệm)
            string sqlLop = "SELECT MaLop FROM LOP ORDER BY MaLop";
            DataTable dtLop = kn.LayDuLieu(sqlLop);

            // Thêm dòng NULL (Không chủ nhiệm) vào đầu
            DataRow drNull = dtLop.NewRow();
            drNull["MaLop"] = DBNull.Value;
            dtLop.Rows.InsertAt(drNull, 0);

            cboLopChuNhiem.DataSource = dtLop;
            cboLopChuNhiem.DisplayMember = "MaLop";
            cboLopChuNhiem.ValueMember = "MaLop";
            cboLopChuNhiem.SelectedIndex = 0; // Chọn dòng "Không chủ nhiệm" (NULL)
        }
        private void CapNhatLopChuNhiem(string maGV, object maLop)
        {
            if (maLop == DBNull.Value || maLop == null) return;

            try
            {
                // 1. Gán GVCN mới cho MaLop đã chọn
                string sql = "UPDATE LOP SET GVCN = @MaGV WHERE MaLop = @MaLop";
                kn.ThucThi(sql, new string[] { "@MaGV", "@MaLop" }, new object[] { maGV, maLop });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật lớp chủ nhiệm: " + ex.Message, "Lỗi SQL");
            }
        }
        private void btnThemGV_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaGV.Text) || string.IsNullOrEmpty(txtTenGV.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã GV và Họ và tên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboMonDay.SelectedValue == null || cboMonDay.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Vui lòng chọn Môn dạy hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Tách tên và chuẩn hóa dữ liệu           
            try
            {
                // 1. Dữ liệu chuẩn bị
                string maGV = txtMaGV.Text;
                string fullText = txtTenGV.Text.Trim(); // Lấy tên đầy đủ
                string gioiTinh = radGVNam.Checked ? "Nam" : "Nữ";
                string maMon = cboMonDay.SelectedValue.ToString();
                object lopCN = cboLopChuNhiem.SelectedValue;

                object ngaySinh = dtpNgaySinh.Value;
                // 2. SQL INSERT: Chỉ INSERT vào MaGV, HoTen, các cột khác
                // Gửi DBNull.Value vào Ho, TenLot, Ten
                string sql = @"INSERT INTO GiaoVien (MaGV, HoTen, GioiTinh, NgaySinh, MonGiangDay, SoDienThoai, Email) 
                       VALUES (@MaGV, @HoTen, @GT, @NS, @Mon, @SDT, @Email)";

                kn.ThucThi(sql, new string[] { "@MaGV", "@HoTen", "@GT", "@NS", "@Mon", "@SDT", "@Email" },
                           new object[] {
                       maGV, fullText, gioiTinh, ngaySinh, maMon,
                       txtSDT.Text, txtEmail.Text
                           });
                if (lopCN != null && lopCN != DBNull.Value)
                {
                    CapNhatLopChuNhiem(maGV, lopCN); // Gọi hàm gán GVCN
                }

                MessageBox.Show("Thêm giáo viên thành công!", "Thành công");
                LoadDataGiaoVien(); // Tải lại danh sách
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm GV: " + ex.Message, "Lỗi SQL");
            }
        }
        // Đảm bảo bạn có hàm này trong Form Admin (hoặc Form Quản Lý Giáo Viên)
        private void LoadDSLopCNVaoComboBox()
        {
            try
            {
                string sql = "SELECT MaLop, TenLop FROM LOP ORDER BY MaLop";

                // Bạn cần một DataTable để lưu dữ liệu này
                DataTable dtLop = kn.LayDuLieu(sql);

                // Thêm một dòng trống/null để cho phép giáo viên KHÔNG chủ nhiệm lớp nào
                DataRow dr = dtLop.NewRow();
                dr["MaLop"] = DBNull.Value; // Hoặc một giá trị đặc biệt như ""
                dr["TenLop"] = "--- Không Chủ nhiệm ---";
                dtLop.Rows.InsertAt(dr, 0);

                cboLopChuNhiem.DataSource = dtLop;
                cboLopChuNhiem.DisplayMember = "TenLop";
                cboLopChuNhiem.ValueMember = "MaLop";
                cboLopChuNhiem.SelectedIndex = 0; // Chọn dòng "Không Chủ nhiệm" ban đầu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách lớp: " + ex.Message);
            }
        }
        private void LoadDSMonVaoComboBox()
        {
            try
            {
                // 1. Lấy MaMon và TenMon từ bảng MONHOC
                string sql = "SELECT MaMon, TenMon FROM MONHOC ORDER BY MaMon";
                // Sử dụng hàm LayDuLieu đã được sửa
                DataTable dtMon = kn.LayDuLieu(sql);

                // 2. (Tùy chọn) Thêm dòng trống cho trường hợp chưa phân công môn
                if (dtMon.Rows.Count == 0)
                {
                    MessageBox.Show("Lỗi: Bảng MONHOC đang trống! Vui lòng chạy lại script tạo dữ liệu TKB.", "Lỗi Dữ Liệu Gốc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Thêm dòng trống cho trường hợp chưa phân công môn
                DataRow dr = dtMon.NewRow();
                dr["MaMon"] = DBNull.Value;
                dr["TenMon"] = "--- Chọn Môn ---";
                dtMon.Rows.InsertAt(dr, 0);

                // 3. Thiết lập DataBinding
                cboMonDay.DataSource = dtMon;
                cboMonDay.DisplayMember = "TenMon";
                cboMonDay.ValueMember = "MaMon";
                cboMonDay.SelectedIndex = 0; // Chọn dòng mặc định
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách môn học: " + ex.Message, "Lỗi SQL");
            }
        }
        // Gọi LoadDSLopVaoComboBox() trong Form_Load
        private void dgvGiaoVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvGiaoVien.CurrentRow == null || dgvGiaoVien.CurrentRow.IsNewRow) return;

            try
            {
                DataGridViewRow row = dgvGiaoVien.Rows[e.RowIndex];

                // 1. Load các thông tin cơ bản
                txtMaGV.Text = row.Cells["MaGV"].Value?.ToString() ?? "";
                txtTenGV.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";

                // 2. Load Ngày Sinh và Giới tính (Giữ nguyên)
                string gioiTinh = row.Cells["GioiTinh"].Value?.ToString() ?? "";
                radGVNam.Checked = (gioiTinh == "Nam");
                radGVNu.Checked = (gioiTinh == "Nữ");

                if (row.Cells["NgaySinh"].Value != DBNull.Value)
                    dtpNSGV.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                else
                    dtpNSGV.Value = DateTime.Now;

                // 3. Load Môn giảng dạy           
                string maMonDay = row.Cells["TenMonHienThi"].Value?.ToString() ?? "";
                if (cboMonDay.DataSource != null)
                {
                    // Nếu có ID, chọn item tương ứng
                    if (!string.IsNullOrEmpty(maMonDay))
                    {
                        // Chọn bằng ValueMember (MaMon)
                        cboMonDay.SelectedValue = maMonDay;
                    }
                    else
                    {
                        // Gán về dòng trống/mặc định (index 0 là "Chưa phân công")
                        cboMonDay.SelectedIndex = 0;
                    }
                }

                // 4. FIX LỖI: Load Lớp Chủ Nhiệm vào ComboBox
                string maLopChuNhiem = row.Cells["LopChuNhiemHienThi"].Value?.ToString() ?? "";

                // Thử chọn MaLop trong ComboBox
                // Vì DataGridView trả về MaLop (VD: 10A1), ta dùng SelectedValue
                if (!string.IsNullOrEmpty(maLopChuNhiem))
                {
                    // Nếu maLopChuNhiem là NULL hoặc "" thì nó sẽ chọn dòng "Không Chủ nhiệm"
                    cboLopChuNhiem.SelectedValue = maLopChuNhiem;
                }
                else
                {
                    // Gán về dòng trống/mặc định
                    cboLopChuNhiem.SelectedIndex = 0;
                }

                btnLuuGV.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết giáo viên: " + ex.Message, "Lỗi");
            }
        }
        private void btnLuuGV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaGV.Text))
            {
                MessageBox.Show("Vui lòng chọn giáo viên cần sửa.", "Lỗi");
                return;
            }

            // Lấy tất cả dữ liệu cần thiết trước khi UPDATE
            string maGV = txtMaGV.Text;
            string hoTen = txtTenGV.Text.Trim();
            string gioiTinh = radGVNam.Checked ? "Nam" : "Nữ";
            string maMon = cboMonDay.SelectedValue?.ToString() ?? "";

            // Lấy MaLop MỚI được chọn (sẽ là DBNull.Value nếu chọn "Không Chủ nhiệm")
            object maLopMoiObj = cboLopChuNhiem.SelectedValue;
            string maLopMoi = (maLopMoiObj == null || maLopMoiObj == DBNull.Value) ? "" : maLopMoiObj.ToString();

            try
            {
                // 1. CẬP NHẬT THÔNG TIN CÁ NHÂN (Bảng GiaoVien)
                string sqlUpdateGV = @"
            UPDATE GiaoVien 
            SET HoTen = @HoTen, 
                NgaySinh = @NgaySinh, 
                GioiTinh = @GioiTinh, 
                MonGiangDay = @Mon,
                SoDienThoai = @SDT, 
                Email = @Email
            WHERE MaGV = @MaGV";

                kn.ThucThi(sqlUpdateGV,
                           new string[] { "@HoTen", "@NgaySinh", "@GioiTinh", "@Mon", "@SDT", "@Email", "@MaGV" },
                           new object[] {
                       hoTen, dtpNSGV.Value, gioiTinh, maMon,
                       txtSDT.Text, txtEmail.Text, maGV
                           });

                // 2. CẬP NHẬT LỚP CHỦ NHIỆM (Bảng LOP)

                // B1. Xóa GVCN khỏi LỚP CŨ (Nơi giáo viên này đang làm chủ nhiệm)
                // Chúng ta phải xóa GVCN này khỏi LỚP CŨ nếu lớp đó KHÁC lớp mới
                string sqlClearOldCN = @"
            UPDATE LOP
            SET GVCN = NULL
            WHERE GVCN = @MaGV_Old AND MaLop <> @MaLopMoi";

                kn.ThucThi(sqlClearOldCN, new string[] { "@MaGV_Old", "@MaLopMoi" }, new object[] { maGV, maLopMoi });

                // B2. Gán GVCN cho LỚP MỚI (nếu có lớp được chọn)
                if (!string.IsNullOrEmpty(maLopMoi))
                {
                    string sqlUpdateLOP = @"
                UPDATE LOP 
                SET GVCN = @MaGV
                WHERE MaLop = @MaLopMoi";

                    kn.ThucThi(sqlUpdateLOP, new string[] { "@MaGV", "@MaLopMoi" }, new object[] { maGV, maLopMoi });
                }


                MessageBox.Show("Cập nhật thông tin giáo viên thành công!", "Thành công");
                LoadDataGiaoVien(); // Tải lại DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu thông tin: " + ex.Message, "Lỗi SQL");
            }
        }

        private void btnHuyGV_Click(object sender, EventArgs e)
        {
            txtMaGV.Clear();
            txtTenGV.Clear();
            cboLopChuNhiem.SelectedIndex = -1;
            radGVNam.Checked = false;
            radGVNu.Checked = false;
            dtpNSGV.Value = DateTime.Now;
            txtSDT.Clear();
            txtEmail.Clear();
            // reset các radio/combobox BHYT/BHTN/học phí nếu cần           
            cboMonDay.SelectedIndex = -1;
        }

        private void btnXoaGV_Click(object sender, EventArgs e)
        {
            if (dgvGiaoVien.CurrentRow == null || dgvGiaoVien.CurrentRow.IsNewRow) return;

            string maGV = dgvGiaoVien.CurrentRow.Cells["MaGV"].Value.ToString();
            string tenGV = dgvGiaoVien.CurrentRow.Cells["HoTen"].Value.ToString();

            if (MessageBox.Show($"Xóa vĩnh viễn giáo viên {tenGV} ({maGV}) và toàn bộ dữ liệu liên quan?",
                                "Xác nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    // 1. SAO LƯU DỮ LIỆU CẦN THIẾT (Backup cho Hoàn tác)
                    dtGiaoVienBackup = kn.LayDuLieu($@"SELECT MaGV, HoTen, GioiTinh, NgaySinh, MonGiangDay, SoDienThoai, Email 
                                                  FROM GiaoVien WHERE MaGV = '{maGV}'");

                    // FIX LỖI: THÊM CỘT LOPCHUNHIEMCU VÔ ĐIỀU KIỆN
                    if (!dtGiaoVienBackup.Columns.Contains("LopChuNhiemCu"))
                    {
                        dtGiaoVienBackup.Columns.Add("LopChuNhiemCu", typeof(string));
                    }

                    // Tìm MaLopCN cũ
                    DataTable dtLopCN = kn.LayDuLieu($"SELECT MaLop FROM LOP WHERE GVCN = '{maGV}'");
                    if (dtLopCN.Rows.Count > 0)
                    {
                        // Gán giá trị nếu GV này là chủ nhiệm
                        dtGiaoVienBackup.Rows[0]["LopChuNhiemCu"] = dtLopCN.Rows[0]["MaLop"];
                    }
                    // Nếu không phải chủ nhiệm, cột vẫn tồn tại và giá trị là DBNull

                    // 2. CASCADING DELETE (Xóa dữ liệu phụ thuộc)

                    kn.ThucThi($"UPDATE LOP SET GVCN = NULL WHERE GVCN = '{maGV}'"); // Clear FK link
                    kn.ThucThi($"DELETE FROM GVBM_NhanXet WHERE MaGV = '{maGV}'");
                    kn.ThucThi($"DELETE FROM THOIKHOABIEU WHERE MaGV = '{maGV}'");
                    kn.ThucThi($"DELETE FROM TAIKHOAN WHERE MaLienKet = '{maGV}'");

                    // Xóa record chính
                    kn.ThucThi($"DELETE FROM GiaoVien WHERE MaGV = '{maGV}'");

                    MessageBox.Show("Đã xóa giáo viên thành công! Dữ liệu đã được sao lưu.", "Thành công");

                    // 3. Tải lại lưới và set cờ
                    LoadDataGiaoVien();
                    coDuLieuHoanTacGV = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message, "Lỗi SQL");
                    coDuLieuHoanTacGV = false;
                }
            }
        }

        private void btnHoanTacGV_Click(object sender, EventArgs e)
        {
            if (!coDuLieuHoanTacGV || dtGiaoVienBackup == null || dtGiaoVienBackup.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu giáo viên nào để hoàn tác.", "Thông báo");
                return;
            }

            try
            {
                DataRow rGV = dtGiaoVienBackup.Rows[0];
                string maGV = rGV["MaGV"].ToString();

                // 1. Khôi phục bảng GIAOVIEN
                string sqlGV = @"INSERT INTO GiaoVien (MaGV, HoTen, GioiTinh, NgaySinh, MonGiangDay, SoDienThoai, Email) 
                         VALUES (@MaGV, @HoTen, @GT, @NS, @Mon, @SDT, @Email)";

                kn.ThucThi(sqlGV,
                    new string[] { "@MaGV", "@HoTen", "@GT", "@NS", "@Mon", "@SDT", "@Email" },
                    new object[] { maGV, rGV["HoTen"], rGV["GioiTinh"], rGV["NgaySinh"], rGV["MonGiangDay"], rGV["SoDienThoai"], rGV["Email"] });

                // 2. Khôi phục nhiệm vụ Chủ nhiệm (nếu có)
                // FIX LỖI: Lấy giá trị an toàn từ cột LopChuNhiemCu
                string lopCNCu = DBNull.Value.Equals(rGV["LopChuNhiemCu"]) ? "" : rGV["LopChuNhiemCu"].ToString();

                if (!string.IsNullOrEmpty(lopCNCu))
                {
                    // Gán lại GVCN cho lớp cũ
                    string sqlLop = "UPDATE LOP SET GVCN = @MaGV WHERE MaLop = @MaLop";
                    kn.ThucThi(sqlLop, new string[] { "@MaGV", "@MaLop" }, new object[] { maGV, lopCNCu });
                }

                MessageBox.Show($"Đã hoàn tác khôi phục giáo viên {maGV}.", "Thành công");

                // 3. Tải lại và Reset cờ
                LoadDataGiaoVien();
                coDuLieuHoanTacGV = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hoàn tác: " + ex.Message, "Lỗi SQL");
            }
        }
        //Hoạt động
        private void hoạtĐộngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnTatCaPanel();
            pnlHoatDong.Show();
            LoadThongBaoDaGui();

        }

        private void LoadThongBaoDaGui()
        {
            try
            {
                // Lệnh SQL chỉ lấy các cột cần thiết, sắp xếp theo ngày đăng mới nhất
                string sql = "SELECT ID, TieuDe, NoiDung, NgayDang, LoaiTB, DoiTuongNhan FROM ThongBao ORDER BY NgayDang DESC";

                DataTable dt = kn.LayDuLieu(sql);
                dgvHoatDong.DataSource = dt;

                DinhDangDGVThongBao(dgvHoatDong); // Sử dụng hàm định dạng chỉ cho Thông báo

                // Cập nhật tên nút Xóa thành Thu hồi
                btnXoaHoatDong.Text = "🗑️ Thu hồi Thông báo";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách thông báo đã gửi: " + ex.Message);
            }
        }
        private void btnGuiThongBao_Click(object sender, EventArgs e)
        {
            if (kn == null)
            {
                MessageBox.Show("Lỗi: Không tìm thấy kết nối CSDL.", "Lỗi");
                return;
            }

            try
            {
                // Mở Form gửi thông báo
                GuiThongBao frm = new GuiThongBao(this.kn);
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở Form Gửi Thông báo: " + ex.Message);
            }
        }
        // Định dạng hiển thị cho Thông báo
        private void DinhDangDGVThongBao(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;

            // Màu sắc và Font chữ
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

            dgv.AutoResizeColumns();
            dgv.Columns["ID"].Visible = false; // ID ẩn, dùng để xóa
            dgv.Columns["TieuDe"].HeaderText = "Tiêu đề";
            dgv.Columns["TieuDe"].Width = 150;
            dgv.Columns["NoiDung"].HeaderText = "Nội dung Tóm tắt";
            dgv.Columns["NoiDung"].Width = 700;
            dgv.Columns["NoiDung"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.Columns["LoaiTB"].HeaderText = "Loại Thông Báo";
            dgv.Columns["LoaiTB"].Width = 120;
            dgv.Columns["NgayDang"].HeaderText = "Ngày Đăng";
            dgv.Columns["NgayDang"].Width = 150;
            dgv.Columns["DoiTuongNhan"].HeaderText = "Gửi đến";
            dgv.Columns["DoiTuongNhan"].Width = 70;
        }

        // Định dạng cho danh sách Học sinh       
        private void btnXoaHoatDong_Click(object sender, EventArgs e)
        {
            if (dgvHoatDong.CurrentRow == null || dgvHoatDong.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn một thông báo để thu hồi.", "Thông báo");
                return;
            }

            try
            {
                string idThongBao = dgvHoatDong.CurrentRow.Cells["ID"].Value.ToString();
                string tieuDe = dgvHoatDong.CurrentRow.Cells["TieuDe"].Value.ToString();

                if (MessageBox.Show($"Bạn có chắc chắn muốn **THU HỒI (xóa)** thông báo: '{tieuDe}'? " +
                                    "Sau khi thu hồi, Giáo viên và Học sinh sẽ không còn thấy thông báo này.",
                                    "Xác nhận Thu hồi Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    string sqlDelete = $"DELETE FROM ThongBao WHERE ID = {idThongBao}";
                    kn.ThucThi(sqlDelete);

                    MessageBox.Show("Đã thu hồi thông báo thành công.", "Thành công");

                    // Tải lại DataGridView
                    LoadThongBaoDaGui();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thu hồi thông báo: " + ex.Message, "Lỗi SQL");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;

            // Lấy tọa độ góc trên trái của nút so với màn hình
            Point screenPoint = pic.PointToScreen(Point.Empty);

            // Dịch chuyển điểm mục tiêu vào CHÍNH GIỮA nút (chiều ngang)
            screenPoint.X += pic.Width / 2;

            // Gọi Helper
            Helper.ToggleChatbot(screenPoint);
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
        private void ExportToXLSX_NPOI(DataGridView dgv, string defaultFileName)
        {
            if (dgv.DataSource == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = defaultFileName + "_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx",
                Title = "Lưu file Excel (NPOI)"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Lấy nguồn dữ liệu thực tế (DataTable)
                    DataTable dtSource = (DataTable)dgv.DataSource;

                    // 1. Khởi tạo Workbook (Đối tượng đại diện cho file Excel)
                    IWorkbook workbook = new XSSFWorkbook(); // Dành cho định dạng .xlsx
                    ISheet sheet = workbook.CreateSheet("Báo cáo");

                    // 2. Ghi Header Row
                    IRow headerRow = sheet.CreateRow(0);
                    for (int i = 0; i < dtSource.Columns.Count; i++)
                    {
                        // Sử dụng tên cột từ DataTable (đã được định dạng tiếng Việt)
                        headerRow.CreateCell(i).SetCellValue(dtSource.Columns[i].ColumnName);
                    }

                    // 3. Ghi Data Rows
                    for (int i = 0; i < dtSource.Rows.Count; i++)
                    {
                        IRow dataRow = sheet.CreateRow(i + 1);
                        for (int j = 0; j < dtSource.Columns.Count; j++)
                        {
                            // Chèn giá trị vào ô
                            dataRow.CreateCell(j).SetCellValue(dtSource.Rows[i][j].ToString());
                        }
                    }

                    // 4. Lưu file qua FileStream
                    using (var fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write))
                    {
                        workbook.Write(fs);
                    }

                    MessageBox.Show("✅ Đã xuất dữ liệu thành công ra file XLSX (NPOI).", "Hoàn tất");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btnXuatEx_Click(object sender, EventArgs e)
        {
            if (pnlGiaoVien.Visible)
            {
                ExportToXLSX_NPOI(dgvGiaoVien, "DanhSachGiaoVien");
            }
            // 2. Kiểm tra Panel Học sinh (dùng chung dgvDSHocSinh)
            else if (pnlThongTinHocSinh.Visible)
            {
                string fileName = "";

                // Phân biệt chế độ hiển thị dựa trên biến cheDoHienThi
                switch (cheDoHienThi)
                {
                    case "HocSinh":
                        fileName = "ThongTinChiTietHocSinh";
                        break;
                    case "Diem":
                        fileName = "BangDiemTongHop";
                        break;
                    case "KhoanPhi":
                        fileName = "DanhSachCacKhoanPhi";
                        break;
                    default:
                        // Trường hợp mặc định nếu biến không xác định (nên kiểm tra lỗi)
                        fileName = "DanhSachHocSinh_KhongXacDinh";
                        break;
                }

                // Gọi hàm xuất cho dgvDSHocSinh với tên file tương ứng
                ExportToXLSX_NPOI(dgvDSHocSinh, fileName);
            }
            // 3. Không có Panel nào được nhận diện
            else
            {
                MessageBox.Show("Vui lòng chọn một danh sách (Học sinh hoặc Giáo viên) để xuất dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ExportToXLSX_NPOI(dgvGiaoVien, "DanhSachGiaoVien");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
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
    }
}
