using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public class TrangPhongBan : TrangCon
    {
        private readonly TextBox txtTen = GiaoDien.TaoOChu(220);
        private readonly TextBox txtMoTa = GiaoDien.TaoOChu(320);
        private readonly DataGridView grid = GiaoDien.TaoBang("Ma|Mã", "Ten|Tên phòng ban", "MoTa|Mô tả", "SoNV|Số nhân viên");
        private string maDangChon;

        public TrangPhongBan() : base("Quản lý phòng ban")
        {
            var btnThem = GiaoDien.TaoNut("Thêm mới", GiaoDien.MauChinh);
            var btnSua = GiaoDien.TaoNut("Cập nhật", GiaoDien.MauXanh);
            var btnXoa = GiaoDien.TaoNut("Xóa", GiaoDien.MauDo, 90);
            var btnMoi = GiaoDien.TaoNut("Nhập lại", GiaoDien.MauXam, 100);

            var thanhCongCu = GiaoDien.TaoThanhCongCu();
            thanhCongCu.Controls.AddRange(new Control[]
            {
                GiaoDien.TaoNhan("Tên phòng ban:"), txtTen,
                GiaoDien.TaoNhan("Mô tả:"), txtMoTa,
                btnThem, btnSua, btnXoa, btnMoi
            });

            NoiDung.Controls.Add(grid);
            NoiDung.Controls.Add(thanhCongCu);
            grid.BringToFront();

            grid.CellClick += (s, e) => ChonDong(e.RowIndex);
            btnThem.Click += (s, e) => Them();
            btnSua.Click += (s, e) => CapNhat();
            btnXoa.Click += (s, e) => Xoa();
            btnMoi.Click += (s, e) => NhapLai();

            LamMoi();
        }

        private void LamMoi()
        {
            grid.DataSource = DuLieu.PhongBans
                .Select(p => new
                {
                    p.Ma,
                    p.Ten,
                    p.MoTa,
                    SoNV = DuLieu.NhanViens.Count(n => n.MaPhongBan == p.Ma)
                })
                .ToList();
        }

        private void NhapLai()
        {
            maDangChon = null;
            txtTen.Clear();
            txtMoTa.Clear();
            LamMoi();
            txtTen.Focus();
        }

        private void ChonDong(int chiSoDong)
        {
            if (chiSoDong < 0) return;
            maDangChon = Convert.ToString(grid.Rows[chiSoDong].Cells["Ma"].Value);
            var pb = DuLieu.PhongBans.FirstOrDefault(p => p.Ma == maDangChon);
            if (pb == null) return;
            txtTen.Text = pb.Ten;
            txtMoTa.Text = pb.MoTa;
        }

        private bool HopLe(string maBoQua)
        {
            string ten = txtTen.Text.Trim();
            if (ten == "") { GiaoDien.Loi("Vui lòng nhập tên phòng ban."); return false; }
            if (DuLieu.PhongBans.Any(p => p.Ma != maBoQua && p.Ten.ToLower() == ten.ToLower()))
            { GiaoDien.Loi("Tên phòng ban đã tồn tại."); return false; }
            return true;
        }

        private void Them()
        {
            if (!HopLe(null)) return;
            DuLieu.PhongBans.Add(new PhongBan
            {
                Ma = DuLieu.TaoMa("PB", DuLieu.PhongBans.Select(p => p.Ma), 2),
                Ten = txtTen.Text.Trim(),
                MoTa = txtMoTa.Text.Trim()
            });
            DuLieu.Luu();
            NhapLai();
        }

        private void CapNhat()
        {
            var pb = DuLieu.PhongBans.FirstOrDefault(p => p.Ma == maDangChon);
            if (pb == null) { GiaoDien.Loi("Hãy bấm chọn một dòng trong bảng trước."); return; }
            if (!HopLe(pb.Ma)) return;
            pb.Ten = txtTen.Text.Trim();
            pb.MoTa = txtMoTa.Text.Trim();
            DuLieu.Luu();
            NhapLai();
        }

        private void Xoa()
        {
            var pb = DuLieu.PhongBans.FirstOrDefault(p => p.Ma == maDangChon);
            if (pb == null) { GiaoDien.Loi("Hãy bấm chọn một dòng trong bảng trước."); return; }
            if (DuLieu.NhanViens.Any(n => n.MaPhongBan == pb.Ma))
            { GiaoDien.Loi("Không thể xóa: vẫn còn nhân viên thuộc phòng ban này."); return; }
            if (!GiaoDien.XacNhan("Xóa phòng ban " + pb.Ten + "?")) return;
            DuLieu.PhongBans.Remove(pb);
            DuLieu.Luu();
            NhapLai();
        }
    }

    public class TrangChucVu : TrangCon
    {
        private readonly TextBox txtTen = GiaoDien.TaoOChu(220);
        private readonly NumericUpDown numPhuCap = GiaoDien.TaoSo(0, 100000000, 500000, 150);
        private readonly DataGridView grid = GiaoDien.TaoBang("Ma|Mã", "Ten|Tên chức vụ", "PhuCap|Phụ cấp", "SoNV|Số nhân viên");
        private string maDangChon;

        public TrangChucVu() : base("Quản lý chức vụ")
        {
            GiaoDien.CanPhai(grid, "PhuCap");

            var btnThem = GiaoDien.TaoNut("Thêm mới", GiaoDien.MauChinh);
            var btnSua = GiaoDien.TaoNut("Cập nhật", GiaoDien.MauXanh);
            var btnXoa = GiaoDien.TaoNut("Xóa", GiaoDien.MauDo, 90);
            var btnMoi = GiaoDien.TaoNut("Nhập lại", GiaoDien.MauXam, 100);

            var thanhCongCu = GiaoDien.TaoThanhCongCu();
            thanhCongCu.Controls.AddRange(new Control[]
            {
                GiaoDien.TaoNhan("Tên chức vụ:"), txtTen,
                GiaoDien.TaoNhan("Phụ cấp (đ):"), numPhuCap,
                btnThem, btnSua, btnXoa, btnMoi
            });

            NoiDung.Controls.Add(grid);
            NoiDung.Controls.Add(thanhCongCu);
            grid.BringToFront();

            grid.CellClick += (s, e) => ChonDong(e.RowIndex);
            btnThem.Click += (s, e) => Them();
            btnSua.Click += (s, e) => CapNhat();
            btnXoa.Click += (s, e) => Xoa();
            btnMoi.Click += (s, e) => NhapLai();

            LamMoi();
        }

        private void LamMoi()
        {
            grid.DataSource = DuLieu.ChucVus
                .Select(c => new
                {
                    c.Ma,
                    c.Ten,
                    PhuCap = GiaoDien.Tien(c.PhuCap),
                    SoNV = DuLieu.NhanViens.Count(n => n.MaChucVu == c.Ma)
                })
                .ToList();
        }

        private void NhapLai()
        {
            maDangChon = null;
            txtTen.Clear();
            numPhuCap.Value = 0;
            LamMoi();
            txtTen.Focus();
        }

        private void ChonDong(int chiSoDong)
        {
            if (chiSoDong < 0) return;
            maDangChon = Convert.ToString(grid.Rows[chiSoDong].Cells["Ma"].Value);
            var cv = DuLieu.ChucVus.FirstOrDefault(c => c.Ma == maDangChon);
            if (cv == null) return;
            txtTen.Text = cv.Ten;
            numPhuCap.Value = cv.PhuCap;
        }

        private bool HopLe(string maBoQua)
        {
            string ten = txtTen.Text.Trim();
            if (ten == "") { GiaoDien.Loi("Vui lòng nhập tên chức vụ."); return false; }
            if (DuLieu.ChucVus.Any(c => c.Ma != maBoQua && c.Ten.ToLower() == ten.ToLower()))
            { GiaoDien.Loi("Tên chức vụ đã tồn tại."); return false; }
            return true;
        }

        private void Them()
        {
            if (!HopLe(null)) return;
            DuLieu.ChucVus.Add(new ChucVu
            {
                Ma = DuLieu.TaoMa("CV", DuLieu.ChucVus.Select(c => c.Ma), 2),
                Ten = txtTen.Text.Trim(),
                PhuCap = numPhuCap.Value
            });
            DuLieu.Luu();
            NhapLai();
        }

        private void CapNhat()
        {
            var cv = DuLieu.ChucVus.FirstOrDefault(c => c.Ma == maDangChon);
            if (cv == null) { GiaoDien.Loi("Hãy bấm chọn một dòng trong bảng trước."); return; }
            if (!HopLe(cv.Ma)) return;
            cv.Ten = txtTen.Text.Trim();
            cv.PhuCap = numPhuCap.Value;
            DuLieu.Luu();
            NhapLai();
        }

        private void Xoa()
        {
            var cv = DuLieu.ChucVus.FirstOrDefault(c => c.Ma == maDangChon);
            if (cv == null) { GiaoDien.Loi("Hãy bấm chọn một dòng trong bảng trước."); return; }
            if (DuLieu.NhanViens.Any(n => n.MaChucVu == cv.Ma))
            { GiaoDien.Loi("Không thể xóa: vẫn còn nhân viên giữ chức vụ này."); return; }
            if (!GiaoDien.XacNhan("Xóa chức vụ " + cv.Ten + "?")) return;
            DuLieu.ChucVus.Remove(cv);
            DuLieu.Luu();
            NhapLai();
        }
    }

    public class TrangChamCong : TrangCon
    {
        private static readonly string[] CacTrangThai = { "Chưa điểm danh", "Đi làm", "Đi muộn", "Nghỉ phép", "Nghỉ không phép" };

        private readonly DateTimePicker dtpNgay = GiaoDien.TaoNgay();
        private readonly DataGridView grid = GiaoDien.TaoBang("Ma|Mã NV", "HoTen|Họ tên", "PhongBan|Phòng ban");
        private readonly Label lblTongKet = new Label
        {
            Dock = DockStyle.Bottom, Height = 40, TextAlign = ContentAlignment.MiddleLeft,
            Font = GiaoDien.FontDam, ForeColor = GiaoDien.MauChu
        };
        private bool dangTai;

        public TrangChamCong() : base("Chấm công hằng ngày")
        {
            var btnHomNay = GiaoDien.TaoNut("Hôm nay", GiaoDien.MauXam, 100);
            var btnTatCa = GiaoDien.TaoNut("Tất cả đi làm", GiaoDien.MauXanh, 150);

            var thanhCongCu = GiaoDien.TaoThanhCongCu();
            thanhCongCu.Controls.AddRange(new Control[] { GiaoDien.TaoNhan("Ngày:"), dtpNgay, btnHomNay, btnTatCa });

            grid.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "TrangThai", HeaderText = "Trạng thái",
                DataSource = CacTrangThai, FlatStyle = FlatStyle.Flat
            });
            grid.ReadOnly = false;
            grid.Columns["Ma"].ReadOnly = true;
            grid.Columns["HoTen"].ReadOnly = true;
            grid.Columns["PhongBan"].ReadOnly = true;
            grid.EditMode = DataGridViewEditMode.EditOnEnter;

            NoiDung.Controls.Add(grid);
            NoiDung.Controls.Add(thanhCongCu);
            NoiDung.Controls.Add(lblTongKet);
            grid.BringToFront();

            dtpNgay.Value = DateTime.Today;
            dtpNgay.ValueChanged += (s, e) => TaiDuLieu();
            btnHomNay.Click += (s, e) => dtpNgay.Value = DateTime.Today;
            btnTatCa.Click += (s, e) =>
            {
                foreach (DataGridViewRow dong in grid.Rows)
                    dong.Cells["TrangThai"].Value = CacTrangThai[1];
            };

            grid.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (grid.IsCurrentCellDirty) grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            grid.CellValueChanged += (s, e) => LuuDong(e.RowIndex, e.ColumnIndex);
            grid.DataError += (s, e) => e.ThrowException = false;

            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            dangTai = true;
            grid.Rows.Clear();
            foreach (var nv in DuLieu.NhanViens)
            {
                var cc = DuLieu.TimChamCong(nv.Ma, dtpNgay.Value);
                grid.Rows.Add(nv.Ma, nv.HoTen, DuLieu.TenPhongBan(nv.MaPhongBan),
                              cc == null ? CacTrangThai[0] : cc.TrangThai);
            }
            dangTai = false;
            CapNhatTongKet();
        }

        private void LuuDong(int chiSoDong, int chiSoCot)
        {
            if (dangTai || chiSoDong < 0 || grid.Columns[chiSoCot].Name != "TrangThai") return;

            var dong = grid.Rows[chiSoDong];
            string ma = Convert.ToString(dong.Cells["Ma"].Value);
            string trangThai = Convert.ToString(dong.Cells["TrangThai"].Value);

            DuLieu.DatChamCong(ma, dtpNgay.Value, trangThai == CacTrangThai[0] ? null : trangThai);
            CapNhatTongKet();
        }

        private int Dem(string trangThai)
        {
            return grid.Rows.Cast<DataGridViewRow>().Count(r => Convert.ToString(r.Cells["TrangThai"].Value) == trangThai);
        }

        private void CapNhatTongKet()
        {
            lblTongKet.Text = "Đi làm: " + Dem("Đi làm") + "   |   Đi muộn: " + Dem("Đi muộn")
                            + "   |   Nghỉ phép: " + Dem("Nghỉ phép") + "   |   Nghỉ không phép: " + Dem("Nghỉ không phép")
                            + "   |   Chưa điểm danh: " + Dem(CacTrangThai[0]);
        }
    }
}
