namespace Bài2_QLSV1
{
    public partial class FormChiTietSinhVien : Form
    {
        private readonly bool laCheDoSua;
        private readonly List<string> danhSachMaSVHienCo;

        // Form cha đọc property này SAU KHI ShowDialog() trả về DialogResult.OK
        public SinhVien? SinhVienKetQua { get; private set; }

        // Constructor dùng cho chế độ THÊM MỚI
        public FormChiTietSinhVien(List<string> danhSachMaSVHienCo)
        {
            InitializeComponent();
            KhoiTaoComboBoxKhoa();

            this.laCheDoSua = false;
            this.danhSachMaSVHienCo = danhSachMaSVHienCo ?? new List<string>();
            this.Text = "Thêm sinh viên mới";

            txtMaSV.Enabled = true;
            rdoNam.Checked = true;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
        }

        // Constructor dùng cho chế độ SỬA
        public FormChiTietSinhVien(SinhVien svCanSua)
        {
            InitializeComponent();
            KhoiTaoComboBoxKhoa();

            this.laCheDoSua = true;
            this.danhSachMaSVHienCo = new List<string>();
            this.Text = "Sửa thông tin sinh viên";

            txtMaSV.Text = svCanSua.MaSV;
            txtMaSV.Enabled = false;   // Không cho sửa Mã SV (khóa định danh)
            txtHoTen.Text = svCanSua.HoTen;
            dtpNgaySinh.Value = svCanSua.NgaySinh;
            rdoNam.Checked = svCanSua.GioiTinh == "Nam";
            rdoNu.Checked = svCanSua.GioiTinh == "Nữ";
            cboKhoa.SelectedItem = svCanSua.Khoa;
            txtDiemTB.Text = svCanSua.DiemTB.HasValue ? svCanSua.DiemTB.Value.ToString() : "";
        }

        private void KhoiTaoComboBoxKhoa()
        {
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Items.Clear();
            cboKhoa.Items.Add("Công nghệ thông tin");
            cboKhoa.Items.Add("Quản trị kinh doanh");
            cboKhoa.Items.Add("Kỹ thuật Công trình");
            cboKhoa.Items.Add("Ngôn ngữ Anh");
            cboKhoa.Items.Add("Dược");
            cboKhoa.SelectedIndex = 0;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            // 1. Validate Mã SV và Họ tên không trống
            if (string.IsNullOrWhiteSpace(maSV))
            {
                MessageBox.Show("Vui lòng nhập Mã SV!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập Họ và tên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            // 2. Nếu Thêm mới: kiểm tra trùng Mã SV
            if (!laCheDoSua && danhSachMaSVHienCo.Any(m => m.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Mã SV \"{maSV}\" đã tồn tại!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            // 3. Validate Khoa
            if (cboKhoa.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return;
            }

            // 4. Validate Điểm TB (cho phép để trống -> null; nếu nhập phải là số 0-10)
            double? diemTB = null;
            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ trong khoảng 0 - 10!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return;
                }
                diemTB = diem;
            }

            // 5. Đóng gói kết quả trả về cho Form cha
            SinhVienKetQua = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                Khoa = cboKhoa.SelectedItem.ToString()!,
                DiemTB = diemTB
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
