using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyHocSinh
{
    public partial class BaoCaoThongKe : Form
    {
        private Ketnoi dataAccess;

        // Khai báo các Controls

        private Chart chartMain;
        public BaoCaoThongKe()
        {
            dataAccess = new Ketnoi();
            InitializeComponent();

        }

        private void BaoCaoThongKe_Load(object sender, EventArgs e)
        {
            SetupComboBoxes();

            // 2. Thiết lập Chart Control
            SetupChartControl();

            // 3. Tải dữ liệu mặc định lần đầu tiên (Giống như nhấn nút "Làm mới")
            GenerateReport();
        }
        private void SetupComboBoxes()
        {
            cboLoaiBaoCao.Items.AddRange(new string[] { "Xếp loại học lực", "Thu phí: Học phí", "Thu phí: BHYT", "Thu phí: BHTN" });
            cboLoaiBaoCao.SelectedIndex = 0;

            // CẬP NHẬT: Thêm biểu đồ Đường và Vùng
            cboChonBieuDo.Items.AddRange(new string[] {
                "Biểu đồ Tròn (Pie)",
                "Biểu đồ Cột (Column)",
                "Biểu đồ Đường (Line)",
                "Biểu đồ Miền (Area)"
            });
            cboChonBieuDo.SelectedIndex = 0;

            DataTable dtLop = GetClassList();
            DataRow defaultRow = dtLop.NewRow();
            if (dtLop.Columns.Contains("MaLop"))
            {
                defaultRow["MaLop"] = DBNull.Value;
                defaultRow["TenLop"] = "--- Toàn trường ---";
                dtLop.Rows.InsertAt(defaultRow, 0);

                cboChonLop.DataSource = dtLop;
                cboChonLop.DisplayMember = "TenLop";
                cboChonLop.ValueMember = "MaLop";
            }
        }
        private void SetupChartControl()
        {
            chartMain = new Chart
            {
                Dock = DockStyle.Fill,
                Palette = ChartColorPalette.SemiTransparent,
                BackColor = Color.White,
            };
            panelBaoCao.Controls.Add(chartMain);
            chartMain.ChartAreas.Add(new ChartArea("MainArea"));
            chartMain.Legends.Add(new Legend("MainLegend") { Docking = Docking.Bottom });
        }

        // =========================================================================
        // CÁC CHỨC NĂNG CHÍNH (LOGIC BÁO CÁO)
        // =========================================================================




        /// <summary>
        /// [DAL] Lấy danh sách Lớp học để điền vào ComboBox.
        /// </summary>
        private DataTable GetClassList()
        {
            string query = "SELECT MaLop, TenLop FROM LOP ORDER BY TenLop";
            return dataAccess.LayDuLieu(query);
        }

        /// <summary>
        /// [BLL/DAL] Lấy dữ liệu thống kê xếp loại học lực.
        /// </summary>
        private DataTable GetAcademicRankingStats(string maLop)
        {
            // Logic truy vấn CSDL (DAL)
            string query = @"
                SELECT 
                    ISNULL(XepLoai, N'Chưa xếp loại') AS XepLoai, 
                    COUNT(MaHS) AS SoLuong
                FROM HOCSINH 
                WHERE 
                    (@MaLop IS NULL OR Lop = @MaLop) AND
                    (XepLoai IS NOT NULL)
                GROUP BY XepLoai
                ORDER BY SoLuong DESC";

            string[] paramNames = { "@MaLop" };
            object[] paramValues = { string.IsNullOrEmpty(maLop) ? (object)DBNull.Value : maLop };

            return dataAccess.LayDuLieu(query, paramNames, paramValues);
        }

        /// <summary>
        /// [BLL/DAL] Lấy dữ liệu thống kê Thu chi (Đã đóng/Chưa đóng).
        /// </summary>
        private DataTable GetFeeStats(string feeType, string maLop)
        {
            string statusColumn = "";
            switch (feeType)
            {
                case "Học phí": statusColumn = "DaDong_HocPhi"; break;
                case "BHYT": statusColumn = "DaDong_BHYT"; break;
                case "BHTN": statusColumn = "DaDong_BHTN"; break;
                default: return new DataTable();
            }

            // Dùng CAST({statusColumn} AS INT) để chuyển đổi rõ ràng từ BIT sang số (1/0)
            string query = $@"
                SELECT
                    CASE 
                        WHEN CAST(KP.{statusColumn} AS INT) = 1 THEN N'Đã đóng' 
                        ELSE N'Chưa đóng' 
                    END AS TrangThai,
                    COUNT(KP.MaHS) AS SoLuong
                FROM KHOANPHI KP
                INNER JOIN HOCSINH HS ON KP.MaHS = HS.MaHS
                WHERE 
                    (@MaLop IS NULL OR HS.Lop = @MaLop)
                GROUP BY KP.{statusColumn}";

            string[] paramNames = { "@MaLop" };
            object[] paramValues = { string.IsNullOrEmpty(maLop) ? (object)DBNull.Value : maLop };

            return dataAccess.LayDuLieu(query, paramNames, paramValues);
        }

        /// <summary>
        /// Hàm điều phối logic chính: Lấy dữ liệu và vẽ biểu đồ.
        /// </summary>
        private void GenerateReport()
        {
            if (cboChonLop.SelectedValue == null || cboLoaiBaoCao.SelectedItem == null || cboChonBieuDo.SelectedItem == null)
            {
                // Có thể bị null nếu chưa chọn lớp
                chartMain.Series.Clear();
                chartMain.Titles.Clear();
                return;
            }

            string loaiBaoCao = cboLoaiBaoCao.SelectedItem?.ToString();
            string maLop = cboChonLop.SelectedValue?.ToString();
            string dangBieuDo = cboChonBieuDo.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(loaiBaoCao)) return;

            DataTable dtResult = new DataTable();
            string chartTitle = "";
            string xValueMember = "";

            // 1. LẤY DỮ LIỆU
            if (loaiBaoCao == "Xếp loại học lực")
            {
                dtResult = GetAcademicRankingStats(maLop);
                chartTitle = $"Thống kê XẾP LOẠI HỌC LỰC{(string.IsNullOrEmpty(maLop) ? " Toàn Trường" : $" Lớp {cboChonLop.Text}")}";
                xValueMember = "XepLoai";
            }
            else // Thống kê Thu phí
            {
                string feeType = loaiBaoCao.Split(':')[1].Trim();
                dtResult = GetFeeStats(feeType, maLop);
                chartTitle = $"Thống kê Thu phí {feeType}{(string.IsNullOrEmpty(maLop) ? " Toàn Trường" : $" Lớp {cboChonLop.Text}")}";
                xValueMember = "TrangThai";
            }

            // 2. VẼ BIỂU ĐỒ (Presentation Logic)
            if (dtResult.Rows.Count > 0)
            {
                DrawChart(dtResult, chartTitle, xValueMember, "SoLuong", dangBieuDo);
            }
            else
            {
                // Nếu không có dữ liệu, xóa biểu đồ và hiển thị thông báo
                chartMain.Series.Clear();
                chartMain.Titles.Clear();
                chartMain.Titles.Add(new Title($"Không có dữ liệu thống kê cho {loaiBaoCao.ToLower()} (hoặc không có học sinh nào trong lớp này).", Docking.Top, new Font("Segoe UI", 12f), Color.Red));
            }
        }

        /// <summary>
        /// Hàm vẽ biểu đồ (Presentation Logic).
        /// </summary>
        private void DrawChart(DataTable dt, string title, string xMember, string yMember, string chartTypeString)
        {
            chartMain.Series.Clear();
            chartMain.Titles.Clear();

            chartMain.Titles.Add(new Title(title, Docking.Top, new Font("Segoe UI", 14f, FontStyle.Bold), Color.Navy));

            var series = new Series("DataSeries")
            {
                XValueMember = xMember,
                YValueMembers = yMember,
                IsValueShownAsLabel = false, // Chỉ hiển thị nhãn giá trị cho Pie và Column
                LegendText = "#VALX",
            };

            if (chartTypeString.Contains("Tròn"))
            {
                series.ChartType = SeriesChartType.Pie;
                series["PieLabelStyle"] = "Outside";
                series.Label = "#VALX (#PERCENT{P1})";
                series.IsValueShownAsLabel = true;
            }
            else if (chartTypeString.Contains("Cột"))
            {
                series.ChartType = SeriesChartType.Column;
                series.Label = "#VALY";
                series.IsValueShownAsLabel = true;
            }
            else if (chartTypeString.Contains("Đường"))
            {
                series.ChartType = SeriesChartType.Line;
                series.BorderWidth = 3; // Làm cho đường kẻ rõ hơn
                series.MarkerStyle = MarkerStyle.Circle; // Thêm điểm đánh dấu
            }
            else if (chartTypeString.Contains("Vùng"))
            {
                series.ChartType = SeriesChartType.Area;
                series.BorderWidth = 1;
            }

            series.Points.DataBind(dt.DefaultView, xMember, yMember, "");
            chartMain.Series.Add(series);

            // Cập nhật tên trục cho biểu đồ Cột, Đường, Vùng
            if (series.ChartType == SeriesChartType.Column || series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Area)
            {
                chartMain.ChartAreas["MainArea"].AxisX.Title = xMember;
                chartMain.ChartAreas["MainArea"].AxisY.Title = yMember;

                // Đảm bảo trục X hiển thị nhãn category rõ ràng
                chartMain.ChartAreas["MainArea"].AxisX.Interval = 1;
                chartMain.ChartAreas["MainArea"].AxisX.IsLabelAutoFit = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GenerateReport();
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
    }
}
