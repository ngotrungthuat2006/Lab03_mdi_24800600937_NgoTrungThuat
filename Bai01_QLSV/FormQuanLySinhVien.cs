namespace Bai01_QLSV
{
    public partial class FormQuanLySinhVien : Form
    {
        // Danh sách luôn chứa đầy đủ sinh viên
        private List<SinhVien> danhSachSV = new List<SinhVien>();
        private string? maSVDangSua = null;

        public FormQuanLySinhVien()
        {
            InitializeComponent();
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

        private void KhoiTaoCotDataGridView()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.Columns.Clear();

            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaSV",
                DataPropertyName = "MaSV",
                HeaderText = "Mã SV",
                FillWeight = 70
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHoTen",
                DataPropertyName = "HoTen",
                HeaderText = "Họ và Tên",
                FillWeight = 135
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNgaySinh",
                DataPropertyName = "NgaySinh",
                HeaderText = "Ngày sinh",
                FillWeight = 85,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGioiTinh",
                DataPropertyName = "GioiTinh",
                HeaderText = "Giới tính",
                FillWeight = 65
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colKhoa",
                DataPropertyName = "Khoa",
                HeaderText = "Khoa",
                FillWeight = 135
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemTB",
                DataPropertyName = "DiemTB",
                HeaderText = "Điểm TB",
                FillWeight = 70
            });
        }

        private void FormQuanLySinhVien_Load(object? sender, EventArgs e)
        {
            KhoiTaoComboBoxKhoa();
            KhoiTaoCotDataGridView();
            rdoNam.Checked = true;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            CapNhatDataGridView();
        }

        private void CapNhatDataGridView(List<SinhVien>? danhSachHienThi = null)
        {
            List<SinhVien> nguonDuLieu;
            if (danhSachHienThi != null)
            {
                nguonDuLieu = danhSachHienThi;
            }
            else if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                nguonDuLieu = danhSachSV
                    .Where(sv =>
                        sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        sv.Khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            else
            {
                nguonDuLieu = danhSachSV.ToList();
            }

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = nguonDuLieu;
            dgvSinhVien.ClearSelection();

            lblTongSo.Text = $"Tổng số sinh viên: {nguonDuLieu.Count}";
            CapNhatThongKeKhoa();
        }

        private void CapNhatThongKeKhoa()
        {
            if (danhSachSV.Count == 0)
            {
                lblThongKeKhoa.Text = "";
                return;
            }

            var thongKe = danhSachSV
                .GroupBy(sv => sv.Khoa)
                .Select(g => $"{g.Key}: {g.Count()}");
            lblThongKeKhoa.Text = "Thống kê theo Khoa: " + string.Join(" | ", thongKe);
        }

        private void LamMoiO_Nhap()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;

            txtMaSV.Enabled = true;
            maSVDangSua = null;
            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        private bool ValidateDuLieu(bool kiemTraTrungMa, out double? diemTB)
        {
            diemTB = null;
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSV))
            {
                MessageBox.Show("Vui lòng nhập Mã SV!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập Họ và tên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (kiemTraTrungMa && danhSachSV.Any(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Mã SV \"{maSV}\" đã tồn tại!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (cboKhoa.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ trong khoảng 0 - 10!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return false;
                }
                diemTB = diem;
            }

            return true;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!ValidateDuLieu(kiemTraTrungMa: true, out double? diemTB))
                return;

            SinhVien svMoi = new SinhVien
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                Khoa = cboKhoa.SelectedItem!.ToString()!,
                DiemTB = diemTB
            };

            danhSachSV.Add(svMoi);
            CapNhatDataGridView();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiO_Nhap();
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            if (maSVDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateDuLieu(kiemTraTrungMa: false, out double? diemTB))
                return;

            SinhVien? sv = danhSachSV.FirstOrDefault(x => x.MaSV == maSVDangSua);
            if (sv == null) return;

            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value;
            sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            sv.Khoa = cboKhoa.SelectedItem!.ToString()!;
            sv.DiemTB = diemTB;

            CapNhatDataGridView();
            MessageBox.Show("Cập nhật thông tin sinh viên thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiO_Nhap();
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            SinhVien? svCanXoa = null;

            if (dgvSinhVien.CurrentRow != null)
            {
                svCanXoa = dgvSinhVien.CurrentRow.DataBoundItem as SinhVien;
            }
            if (svCanXoa == null && maSVDangSua != null)
            {
                svCanXoa = danhSachSV.FirstOrDefault(x => x.MaSV == maSVDangSua);
            }

            if (svCanXoa == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ketQua = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{svCanXoa.HoTen}\" ({svCanXoa.MaSV})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                danhSachSV.Remove(svCanXoa);
                CapNhatDataGridView();
                LamMoiO_Nhap();
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiO_Nhap();
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            SinhVien? sv = dgvSinhVien.Rows[e.RowIndex].DataBoundItem as SinhVien;
            if (sv == null) return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            cboKhoa.SelectedItem = sv.Khoa;
            txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString() : "";

            maSVDangSua = sv.MaSV;
            txtMaSV.Enabled = false;
        }

        private void dgvSinhVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSinhVien.Columns[e.ColumnIndex].DataPropertyName == "DiemTB" && e.Value == null)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                CapNhatDataGridView(danhSachSV.ToList());
                return;
            }

            var ketQua = danhSachSV
                .Where(sv =>
                    sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.Khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase))
                .ToList();

            CapNhatDataGridView(ketQua);
        }
    }
}
