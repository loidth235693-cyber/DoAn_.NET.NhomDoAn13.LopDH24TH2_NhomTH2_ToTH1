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
    public partial class FormDangNhap : Form
    {
        Ketnoi kn = new Ketnoi();
        public FormDangNhap()
        {
            System.Drawing.Icon.FromHandle(Properties.Resources.logoreal.GetHicon());
            InitializeComponent();
            txtMK.PasswordChar = '*';
            this.AcceptButton = btnDangNhap;
        }

        private void FormDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDN = txtTDN.Text.Trim().ToUpper();
            string matKhau = txtMK.Text.Trim();

            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @tdn AND MatKhau = @mk";
                string[] paramNames = { "@tdn", "@mk" };
                object[] paramValues = { tenDN, matKhau };

                DataTable dt = kn.LayDuLieu(sql, paramNames, paramValues);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ✅ Nếu tìm thấy tài khoản
                string vaiTro = dt.Rows[0]["VaiTro"].ToString();
                this.Hide();

                // 1️⃣ Admin → Form1
                if (tenDN.Equals("admin", StringComparison.OrdinalIgnoreCase))
                {
                    Form1 f = new Form1();
                    f.ShowDialog();
                }
                // 2️⃣ Giáo viên → formGV
                else if (vaiTro == "GiaoVien" || tenDN.StartsWith("GV", StringComparison.OrdinalIgnoreCase))
                {
                    FormGVcs f = new FormGVcs(tenDN); // truyền mã GV nếu cần
                    f.ShowDialog();
                }
                // 3️⃣ Học sinh → formHocSinh
                else if (vaiTro == "HocSinh" || tenDN.StartsWith("HS", StringComparison.OrdinalIgnoreCase))
                {
                    FormHocSinh f = new FormHocSinh(tenDN); // truyền mã HS nếu cần
                    f.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Không xác định được vai trò người dùng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Show();
                }

                this.Show();
                txtMK.Clear(); // Xóa mật khẩu để an toàn
                txtTDN.Clear();
                txtTDN.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }
        private void txtTDN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // 1. Chặn tiếng "ding" khó chịu của Windows
                e.SuppressKeyPress = true;

                // 2. Chuyển con trỏ chuột xuống ô Mật khẩu
                txtMK.Focus();
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
            FormDangNhap frmLogin = new FormDangNhap();
            frmLogin.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
