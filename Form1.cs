using System;
using System.Windows.Forms;

namespace QLXETNGHIEM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Code khi form load
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            // Xử lý khi nhấn nút Tìm
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            // Xử lý khi nhấn nút Cập nhật
        }

        private void cboCongTy_Enter(object sender, EventArgs e)
        {
            // Xử lý khi focus vào ComboBox Công ty
        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Xử lý khi click vào cell DataGridView
        }
    }
}
