namespace Bai01_QLSV
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
        }

        private void btnThemKhoaHoc_Click(object? sender, EventArgs e)
        {
            string maKhoaHoc = txtMaKhoaHoc.Text.Trim();
            string tenKhoaHoc = txtTenKhoaHoc.Text.Trim();

            if (string.IsNullOrWhiteSpace(maKhoaHoc))
            {
                MessageBox.Show("Vui lòng nhập Mã khóa học!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKhoaHoc.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tenKhoaHoc))
            {
                MessageBox.Show("Vui lòng nhập Tên khóa học!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoaHoc.Focus();
                return;
            }

            int soTinChi = (int)nudSoTinChi.Value;
            lstKhoaHoc.Items.Add($"{maKhoaHoc} - {tenKhoaHoc} ({soTinChi} tín chỉ)");

            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            nudSoTinChi.Value = 1;
            txtMaKhoaHoc.Focus();
        }

        private void txtTenKhoaHoc_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
