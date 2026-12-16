namespace Bài2_QLSV1
{
    public partial class FormDanhSachSinhVien : Form
    {
        private List<SinhVien> danhSachSV = new List<SinhVien>();

        public FormDanhSachSinhVien()
        {
            InitializeComponent();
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

        private void FormDanhSachSinhVien_Load(object? sender, EventArgs e)
        {
            KhoiTaoCotDataGridView();
            CapNhatDataGridView();
        }

        private void CapNhatDataGridView()
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = danhSachSV.ToList();
            dgvSinhVien.ClearSelection();
            dgvSinhVien.CurrentCell = null;

            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            List<string> danhSachMaHienCo = danhSachSV.Select(sv => sv.MaSV).ToList();
            using FormChiTietSinhVien formCon = new FormChiTietSinhVien(danhSachMaHienCo);

            if (formCon.ShowDialog(this) == DialogResult.OK && formCon.SinhVienKetQua != null)
            {
                danhSachSV.Add(formCon.SinhVienKetQua);
                CapNhatDataGridView();
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SinhVien? svDangChon = dgvSinhVien.SelectedRows[0].DataBoundItem as SinhVien;
            if (svDangChon == null) return;

            using FormChiTietSinhVien formCon = new FormChiTietSinhVien(svDangChon);

            if (formCon.ShowDialog(this) == DialogResult.OK && formCon.SinhVienKetQua != null)
            {
                svDangChon.HoTen = formCon.SinhVienKetQua.HoTen;
                svDangChon.NgaySinh = formCon.SinhVienKetQua.NgaySinh;
                svDangChon.GioiTinh = formCon.SinhVienKetQua.GioiTinh;
                svDangChon.Khoa = formCon.SinhVienKetQua.Khoa;
                svDangChon.DiemTB = formCon.SinhVienKetQua.DiemTB;

                CapNhatDataGridView();
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SinhVien? svCanXoa = dgvSinhVien.SelectedRows[0].DataBoundItem as SinhVien;
            if (svCanXoa == null) return;

            var ketQua = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{svCanXoa.HoTen}\" ({svCanXoa.MaSV})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                danhSachSV.Remove(svCanXoa);
                CapNhatDataGridView();
            }
        }

        private void dgvSinhVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSinhVien.Columns[e.ColumnIndex].DataPropertyName == "DiemTB" && e.Value == null)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
        }
    }
}
