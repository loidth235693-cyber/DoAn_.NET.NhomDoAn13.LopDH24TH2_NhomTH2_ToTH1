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
    public partial class FormGVNhanXet : Form
    {
        public string KetQuaNhanXet { get; private set; }
        public FormGVNhanXet(string noiDungCu)
        {
            InitializeComponent();
            txtNoiDung.Text = noiDungCu;
            this.Text = "Đánh giá Học sinh: ";
        }

        private void FormGVNhanXet_Load(object sender, EventArgs e)
        {
            txtNoiDung.Focus();
            txtNoiDung.Select(txtNoiDung.Text.Length, 0);
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            this.KetQuaNhanXet = txtNoiDung.Text;

            this.DialogResult = DialogResult.OK; // Báo thành công
            this.Close();
        }
    }
}
