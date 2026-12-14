using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public class DongNhanVien
    {
        public string Ma { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public string NgaySinh { get; set; }
        public string PhongBan { get; set; }
        public string ChucVu { get; set; }
        public string SDT { get; set; }
        public string LuongCB { get; set; }

        public static DongNhanVien Tu(NhanVien n)
        {
            return new DongNhanVien
            {
                Ma = n.Ma,
                HoTen = n.HoTen,
                GioiTinh = n.GioiTinh,
                NgaySinh = n.NgaySinh.ToString("dd/MM/yyyy"),
                PhongBan = DuLieu.TenPhongBan(n.MaPhongBan),
                ChucVu = DuLieu.TenChucVu(n.MaChucVu),
                SDT = n.SoDienThoai,
                LuongCB = GiaoDien.Tien(n.LuongCoBan)
            };
        }

        public static DataGridView TaoBang()
        {
            var g = GiaoDien.TaoBang("Ma|Mã NV", "HoTen|Họ tên", "GioiTinh|Giới tính", "NgaySinh|Ngày sinh",
                                     "PhongBan|Phòng ban", "ChucVu|Chức vụ", "SDT|Điện thoại", "LuongCB|Lương cơ bản");
            GiaoDien.CanPhai(g, "LuongCB");
            return g;
        }
    }

    public class TrangDanhSachNhanVien : TrangCon
    {
        private readonly TextBox txtTim = GiaoDien.TaoOChu(200);
        private readonly ComboBox cboPhongBan;
        private readonly DataGridView grid = DongNhanVien.TaoBang();
        private readonly Label lblSoLuong = GiaoDien.TaoNhan("");

        public TrangDanhSachNhanVien() : base("Danh sách nhân viên")
        {
            cboPhongBan = GiaoDien.TaoCombo(180, DuLieu.PhongBans.Select(p => p.Ten), true);

            var btnThem = GiaoDien.TaoNut("+ Thêm mới", GiaoDien.MauChinh);
            var btnSua = GiaoDien.TaoNut("Sửa", GiaoDien.MauXanh, 90);
            var btnXoa = GiaoDien.TaoNut("Xóa", GiaoDien.MauDo, 90);

            var thanhCongCu = GiaoDien.TaoThanhCongCu();
            thanhCongCu.Controls.AddRange(new Control[]
            {
                GiaoDien.TaoNhan("Tìm kiếm:"), txtTim,
                GiaoDien.TaoNhan("Phòng ban:"), cboPhongBan,
                btnThem, btnSua, btnXoa, lblSoLuong
            });

            NoiDung.Controls.Add(grid);
            NoiDung.Controls.Add(thanhCongCu);
            grid.BringToFront();

            txtTim.TextChanged += (s, e) => LamMoi();
            cboPhongBan.SelectedIndexChanged += (s, e) => LamMoi();
            btnThem.Click += (s, e) => MainForm.Hien.MoTrang(new TrangThemSuaNhanVien());
            btnSua.Click += (s, e) => SuaNhanVien();
            btnXoa.Click += (s, e) => XoaNhanVien();
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) SuaNhanVien(); };

            LamMoi();
        }

        private void LamMoi()
        {
            string tuKhoa = GiaoDien.BoDau(txtTim.Text.Trim());
            string phongBan = (string)cboPhongBan.SelectedItem;

            var ds = DuLieu.NhanViens
                .Where(n => tuKhoa == "" || GiaoDien.BoDau(n.HoTen).Contains(tuKhoa) || GiaoDien.BoDau(n.Ma).Contains(tuKhoa))
                .Where(n => phongBan == "Tất cả" || DuLieu.TenPhongBan(n.MaPhongBan) == phongBan)
                .Select(DongNhanVien.Tu)
                .ToList();

            grid.DataSource = ds;
            lblSoLuong.Text = "Tổng: " + ds.Count + " nhân viên";
        }

        private void SuaNhanVien()
        {
            var nv = DuLieu.TimNhanVien(GiaoDien.MaDangChon(grid));
            if (nv == null) { GiaoDien.Loi("Vui lòng chọn một nhân viên trong bảng."); return; }
            MainForm.Hien.MoTrang(new TrangThemSuaNhanVien(nv));
        }

        private void XoaNhanVien()
        {
            var nv = DuLieu.TimNhanVien(GiaoDien.MaDangChon(grid));
            if (nv == null) { GiaoDien.Loi("Vui lòng chọn một nhân viên trong bảng."); return; }

            if (GiaoDien.XacNhan("Xóa nhân viên " + nv.HoTen + "?\nChấm công, thưởng/phạt của nhân viên này cũng sẽ bị xóa."))
            {
                DuLieu.XoaNhanVien(nv.Ma);
                LamMoi();
            }
        }
    }

    public class TrangThemSuaNhanVien : TrangCon
    {
        private readonly NhanVien dangSua;

        private readonly TextBox txtMa = GiaoDien.TaoOChu(200);
        private readonly TextBox txtHoTen = GiaoDien.TaoOChu(200);
        private readonly DateTimePicker dtpNgaySinh = GiaoDien.TaoNgay();
        private readonly ComboBox cboGioiTinh = GiaoDien.TaoCombo(200, new[] { "Nam", "Nữ", "Khác" });
        private readonly TextBox txtSDT = GiaoDien.TaoOChu(200);
        private readonly TextBox txtEmail = GiaoDien.TaoOChu(200);
        private readonly TextBox txtDiaChi = GiaoDien.TaoOChu(200);
        private readonly DateTimePicker dtpNgayVao = GiaoDien.TaoNgay();
        private readonly ComboBox cboPhongBan = GiaoDien.TaoCombo(200);
        private readonly ComboBox cboChucVu = GiaoDien.TaoCombo(200);
        private readonly NumericUpDown numLuong = GiaoDien.TaoSo(0, 1000000000, 500000, 200);

        public TrangThemSuaNhanVien() : this(null) { }

        public TrangThemSuaNhanVien(NhanVien nv) : base(nv == null ? "Thêm nhân viên mới" : "Cập nhật nhân viên")
        {
            dangSua = nv;

            GiaoDien.NapCombo(cboPhongBan, DuLieu.PhongBans.Select(p => new MucChon(p.Ma, p.Ten)));
            GiaoDien.NapCombo(cboChucVu, DuLieu.ChucVus.Select(c => new MucChon(c.Ma, c.Ten)));

            txtMa.ReadOnly = true;
            txtMa.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);

            var bang = GiaoDien.TaoBangNhap();
            GiaoDien.ThemDong(bang, "Mã nhân viên", txtMa, "Họ và tên", txtHoTen);
            GiaoDien.ThemDong(bang, "Ngày sinh", dtpNgaySinh, "Giới tính", cboGioiTinh);
            GiaoDien.ThemDong(bang, "Điện thoại", txtSDT, "Email", txtEmail);
            GiaoDien.ThemDong(bang, "Địa chỉ", txtDiaChi, "Ngày vào làm", dtpNgayVao);
            GiaoDien.ThemDong(bang, "Phòng ban", cboPhongBan, "Chức vụ", cboChucVu);
            GiaoDien.ThemDong(bang, "Lương cơ bản", numLuong);

            var btnLuu = GiaoDien.TaoNut("Lưu", GiaoDien.MauChinh);
            var btnHuy = GiaoDien.TaoNut("Hủy", GiaoDien.MauXam);
            GiaoDien.ThemHangNut(bang, btnLuu, btnHuy);
            NoiDung.Controls.Add(bang);

            btnLuu.Click += (s, e) => Luu();
            btnHuy.Click += (s, e) => MainForm.Hien.MoTrang(new TrangDanhSachNhanVien());

            if (nv == null)
            {
                txtMa.Text = DuLieu.TaoMa("NV", DuLieu.NhanViens.Select(x => x.Ma), 3);
                dtpNgaySinh.Value = new DateTime(2000, 1, 1);
                dtpNgayVao.Value = DateTime.Today;
                cboGioiTinh.SelectedIndex = 0;
                numLuong.Value = 8000000;
            }
            else
            {
                txtMa.Text = nv.Ma;
                txtHoTen.Text = nv.HoTen;
                dtpNgaySinh.Value = nv.NgaySinh;
                cboGioiTinh.SelectedItem = nv.GioiTinh;
                txtSDT.Text = nv.SoDienThoai;
                txtEmail.Text = nv.Email;
                txtDiaChi.Text = nv.DiaChi;
                dtpNgayVao.Value = nv.NgayVaoLam;
                GiaoDien.ChonTheoMa(cboPhongBan, nv.MaPhongBan);
                GiaoDien.ChonTheoMa(cboChucVu, nv.MaChucVu);
                numLuong.Value = nv.LuongCoBan;
            }
        }

        private void Luu()
        {
            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (hoTen == "") { GiaoDien.Loi("Vui lòng nhập họ và tên."); txtHoTen.Focus(); return; }
            if (sdt != "" && (!sdt.All(char.IsDigit) || sdt.Length < 9 || sdt.Length > 11))
            { GiaoDien.Loi("Số điện thoại phải gồm 9 đến 11 chữ số."); txtSDT.Focus(); return; }
            if (email != "" && !email.Contains("@")) { GiaoDien.Loi("Email không hợp lệ."); txtEmail.Focus(); return; }
            if (GiaoDien.LayMa(cboPhongBan) == null || GiaoDien.LayMa(cboChucVu) == null)
            { GiaoDien.Loi("Cần có ít nhất 1 phòng ban và 1 chức vụ. Hãy tạo ở mục Tổ chức."); return; }
            if (numLuong.Value <= 0) { GiaoDien.Loi("Lương cơ bản phải lớn hơn 0."); return; }

            var nv = dangSua ?? new NhanVien { Ma = txtMa.Text };
            nv.HoTen = hoTen;
            nv.NgaySinh = dtpNgaySinh.Value.Date;
            nv.GioiTinh = (string)cboGioiTinh.SelectedItem;
            nv.SoDienThoai = sdt;
            nv.Email = email;
            nv.DiaChi = txtDiaChi.Text.Trim();
            nv.NgayVaoLam = dtpNgayVao.Value.Date;
            nv.MaPhongBan = GiaoDien.LayMa(cboPhongBan);
            nv.MaChucVu = GiaoDien.LayMa(cboChucVu);
            nv.LuongCoBan = numLuong.Value;

            if (dangSua == null) DuLieu.NhanViens.Add(nv);
            DuLieu.Luu();

            GiaoDien.ThongBao(dangSua == null ? "Đã thêm nhân viên mới." : "Đã cập nhật thông tin nhân viên.");
            MainForm.Hien.MoTrang(new TrangDanhSachNhanVien());
        }
    }

    public class TrangTimKiemNhanVien : TrangCon
    {
        private readonly TextBox txtTuKhoa = GiaoDien.TaoOChu(200);
        private readonly ComboBox cboPhongBan;
        private readonly ComboBox cboChucVu;
        private readonly ComboBox cboGioiTinh = GiaoDien.TaoCombo(100, new[] { "Nam", "Nữ", "Khác" }, true);
        private readonly NumericUpDown numTu = GiaoDien.TaoSo(0, 1000000000, 1000000, 130);
        private readonly NumericUpDown numDen = GiaoDien.TaoSo(0, 1000000000, 1000000, 130);
        private readonly DataGridView grid = DongNhanVien.TaoBang();
        private readonly Label lblKetQua = GiaoDien.TaoNhan("");

        public TrangTimKiemNhanVien() : base("Tìm kiếm nhân viên nâng cao")
        {
            cboPhongBan = GiaoDien.TaoCombo(170, DuLieu.PhongBans.Select(p => p.Ten), true);
            cboChucVu = GiaoDien.TaoCombo(150, DuLieu.ChucVus.Select(c => c.Ten), true);
            numDen.Value = 100000000;

            var btnTim = GiaoDien.TaoNut("Tìm kiếm", GiaoDien.MauChinh);
            var btnDatLai = GiaoDien.TaoNut("Đặt lại", GiaoDien.MauXam, 90);

            var thanhCongCu = GiaoDien.TaoThanhCongCu();
            thanhCongCu.Controls.AddRange(new Control[]
            {
                GiaoDien.TaoNhan("Từ khóa (tên, mã, SĐT):"), txtTuKhoa,
                GiaoDien.TaoNhan("Phòng ban:"), cboPhongBan,
                GiaoDien.TaoNhan("Chức vụ:"), cboChucVu,
                GiaoDien.TaoNhan("Giới tính:"), cboGioiTinh,
                GiaoDien.TaoNhan("Lương từ:"), numTu,
                GiaoDien.TaoNhan("đến:"), numDen,
                btnTim, btnDatLai, lblKetQua
            });

            NoiDung.Controls.Add(grid);
            NoiDung.Controls.Add(thanhCongCu);
            grid.BringToFront();

            btnTim.Click += (s, e) => Tim();
            btnDatLai.Click += (s, e) => DatLai();
            txtTuKhoa.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Tim(); };

            Tim();
        }

        private void Tim()
        {
            string tuKhoa = GiaoDien.BoDau(txtTuKhoa.Text.Trim());
            string phongBan = (string)cboPhongBan.SelectedItem;
            string chucVu = (string)cboChucVu.SelectedItem;
            string gioiTinh = (string)cboGioiTinh.SelectedItem;

            var ds = DuLieu.NhanViens
                .Where(n => tuKhoa == ""
                            || GiaoDien.BoDau(n.HoTen).Contains(tuKhoa)
                            || GiaoDien.BoDau(n.Ma).Contains(tuKhoa)
                            || n.SoDienThoai.Contains(tuKhoa))
                .Where(n => phongBan == "Tất cả" || DuLieu.TenPhongBan(n.MaPhongBan) == phongBan)
                .Where(n => chucVu == "Tất cả" || DuLieu.TenChucVu(n.MaChucVu) == chucVu)
                .Where(n => gioiTinh == "Tất cả" || n.GioiTinh == gioiTinh)
                .Where(n => n.LuongCoBan >= numTu.Value && n.LuongCoBan <= numDen.Value)
                .Select(DongNhanVien.Tu)
                .ToList();

            grid.DataSource = ds;
            lblKetQua.Text = "Tìm thấy " + ds.Count + " kết quả";
        }

        private void DatLai()
        {
            txtTuKhoa.Clear();
            cboPhongBan.SelectedIndex = 0;
            cboChucVu.SelectedIndex = 0;
            cboGioiTinh.SelectedIndex = 0;
            numTu.Value = 0;
            numDen.Value = 100000000;
            Tim();
        }
    }
}
