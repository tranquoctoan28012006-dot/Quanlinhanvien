using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Label = System.Windows.Forms.Label;

namespace QuanLyNhanVien
{
    public class TrangBangLuong : TrangCon
    {
        private readonly NumericUpDown numThang = GiaoDien.TaoSo(1, 12, 1, 70);
        private readonly NumericUpDown numNam = GiaoDien.TaoSo(2000, 2100, 1, 90);
        private readonly DataGridView grid = GiaoDien.TaoBang(
            "MaNV|Mã NV", "HoTen|Họ tên", "PhongBan|Phòng ban", "NgayCong|Ngày công",
            "LuongNgay|Lương theo ngày công", "PhuCap|Phụ cấp", "Thuong|Thưởng", "Phat|Phạt", "ThucLinh|Thực lĩnh");
        private readonly Label lblTong = new Label
        {
            Dock = DockStyle.Bottom, Height = 60, TextAlign = ContentAlignment.MiddleLeft,
            Font = GiaoDien.FontDam, ForeColor = GiaoDien.MauChu
        };
        private List<KetQuaLuong> ketQua = new List<KetQuaLuong>();

        public TrangBangLuong() : base("Bảng lương")
        {
            GiaoDien.CanPhai(grid, "LuongNgay", "PhuCap", "Thuong", "Phat", "ThucLinh");

            numThang.Value = DateTime.Today.Month;
            numNam.Value = DateTime.Today.Year;

            var btnXuat = GiaoDien.TaoNut("Xuất file CSV", GiaoDien.MauXanh, 140);

            var thanhCongCu = GiaoDien.TaoThanhCongCu();
            thanhCongCu.Controls.AddRange(new Control[]
            {
                GiaoDien.TaoNhan("Tháng:"), numThang, GiaoDien.TaoNhan("Năm:"), numNam, btnXuat
            });

            NoiDung.Controls.Add(grid);
            NoiDung.Controls.Add(thanhCongCu);
            NoiDung.Controls.Add(lblTong);
            grid.BringToFront();

            numThang.ValueChanged += (s, e) => LamMoi();
            numNam.ValueChanged += (s, e) => LamMoi();
            btnXuat.Click += (s, e) => XuatCsv();

            LamMoi();
        }

        private void LamMoi()
        {
            ketQua = DuLieu.TinhBangLuong((int)numThang.Value, (int)numNam.Value);

            grid.DataSource = ketQua
                .Select(k => new
                {
                    k.MaNV,
                    k.HoTen,
                    k.PhongBan,
                    k.NgayCong,
                    LuongNgay = GiaoDien.Tien(k.LuongNgay),
                    PhuCap = GiaoDien.Tien(k.PhuCap),
                    Thuong = GiaoDien.Tien(k.Thuong),
                    Phat = GiaoDien.Tien(k.Phat),
                    ThucLinh = GiaoDien.Tien(k.ThucLinh)
                })
                .ToList();

            lblTong.Text = "Tổng quỹ lương: " + GiaoDien.Tien(ketQua.Sum(k => k.ThucLinh))
                         + "   (" + ketQua.Count + " nhân viên)\n"
                         + "Thực lĩnh = Lương cơ bản / " + DuLieu.NgayCongChuan + " x ngày công + phụ cấp chức vụ + thưởng - phạt";
        }

        private void XuatCsv()
        {
            using (var hop = new SaveFileDialog())
            {
                hop.Filter = "File CSV (*.csv)|*.csv";
                hop.FileName = "BangLuong_" + numThang.Value + "_" + numNam.Value + ".csv";
                if (hop.ShowDialog() != DialogResult.OK) return;

                var sb = new StringBuilder();
                sb.AppendLine("Mã NV,Họ tên,Phòng ban,Ngày công,Lương theo ngày công,Phụ cấp,Thưởng,Phạt,Thực lĩnh");
                foreach (var k in ketQua)
                {
                    sb.AppendLine(string.Join(",", k.MaNV, "\"" + k.HoTen + "\"", "\"" + k.PhongBan + "\"",
                                              k.NgayCong, k.LuongNgay, k.PhuCap, k.Thuong, k.Phat, k.ThucLinh));
                }
                File.WriteAllText(hop.FileName, sb.ToString(), new UTF8Encoding(true));
                GiaoDien.ThongBao("Đã xuất file:\n" + hop.FileName);
            }
        }
    }

    public class TrangThuongPhat : TrangCon
    {
        private readonly ComboBox cboNhanVien = GiaoDien.TaoCombo(240);
        private readonly ComboBox cboLoai = GiaoDien.TaoCombo(110, new[] { "Thưởng", "Phạt" });
        private readonly NumericUpDown numTien = GiaoDien.TaoSo(0, 1000000000, 100000, 150);
        private readonly NumericUpDown numThang = GiaoDien.TaoSo(1, 12, 1, 60);
        private readonly NumericUpDown numNam = GiaoDien.TaoSo(2000, 2100, 1, 80);
        private readonly TextBox txtLyDo = GiaoDien.TaoOChu(250);
        private readonly DataGridView grid = GiaoDien.TaoBang(
            "Id|Mã", "NhanVien|Nhân viên", "Ky|Kỳ", "Loai|Loại", "SoTien|Số tiền", "LyDo|Lý do");

        public TrangThuongPhat() : base("Thưởng / Phạt")
        {
            GiaoDien.CanPhai(grid, "SoTien");

            GiaoDien.NapCombo(cboNhanVien, DuLieu.NhanViens.Select(n => new MucChon(n.Ma, n.Ma + " - " + n.HoTen)));
            cboLoai.SelectedIndex = 0;
            numThang.Value = DateTime.Today.Month;
            numNam.Value = DateTime.Today.Year;

            var btnThem = GiaoDien.TaoNut("Thêm", GiaoDien.MauChinh, 90);
            var btnXoa = GiaoDien.TaoNut("Xóa dòng chọn", GiaoDien.MauDo, 140);

            var thanhCongCu = GiaoDien.TaoThanhCongCu();
            thanhCongCu.Controls.AddRange(new Control[]
            {
                GiaoDien.TaoNhan("Nhân viên:"), cboNhanVien,
                GiaoDien.TaoNhan("Loại:"), cboLoai,
                GiaoDien.TaoNhan("Số tiền:"), numTien,
                GiaoDien.TaoNhan("Tháng:"), numThang,
                GiaoDien.TaoNhan("Năm:"), numNam,
                GiaoDien.TaoNhan("Lý do:"), txtLyDo,
                btnThem, btnXoa
            });

            NoiDung.Controls.Add(grid);
            NoiDung.Controls.Add(thanhCongCu);
            grid.BringToFront();

            grid.CellFormatting += (s, e) =>
            {
                if (e.Value != null && grid.Columns[e.ColumnIndex].Name == "Loai")
                    e.CellStyle.ForeColor = e.Value.ToString() == "Thưởng" ? GiaoDien.MauXanh : GiaoDien.MauDo;
            };

            btnThem.Click += (s, e) => Them();
            btnXoa.Click += (s, e) => Xoa();

            LamMoi();
        }

        private void LamMoi()
        {
            grid.DataSource = DuLieu.ThuongPhats
                .OrderByDescending(t => t.Nam).ThenByDescending(t => t.Thang).ThenByDescending(t => t.Id)
                .Select(t =>
                {
                    var nv = DuLieu.TimNhanVien(t.MaNV);
                    return new
                    {
                        t.Id,
                        NhanVien = nv == null ? t.MaNV : nv.HoTen,
                        Ky = t.Thang.ToString("00") + "/" + t.Nam,
                        t.Loai,
                        SoTien = GiaoDien.Tien(t.SoTien),
                        t.LyDo
                    };
                })
                .ToList();
        }

        private void Them()
        {
            if (GiaoDien.LayMa(cboNhanVien) == null) { GiaoDien.Loi("Chưa có nhân viên để chọn."); return; }
            if (numTien.Value <= 0) { GiaoDien.Loi("Số tiền phải lớn hơn 0."); return; }

            int idMoi = DuLieu.ThuongPhats.Count == 0 ? 1 : DuLieu.ThuongPhats.Max(t => t.Id) + 1;
            DuLieu.ThuongPhats.Add(new ThuongPhat
            {
                Id = idMoi,
                MaNV = GiaoDien.LayMa(cboNhanVien),
                Loai = (string)cboLoai.SelectedItem,
                SoTien = numTien.Value,
                Thang = (int)numThang.Value,
                Nam = (int)numNam.Value,
                LyDo = txtLyDo.Text.Trim()
            });
            DuLieu.Luu();

            numTien.Value = 0;
            txtLyDo.Clear();
            LamMoi();
        }

        private void Xoa()
        {
            string ma = GiaoDien.MaDangChon(grid);
            int id;
            if (!int.TryParse(ma, out id)) { GiaoDien.Loi("Vui lòng chọn một dòng trong bảng."); return; }
            if (!GiaoDien.XacNhan("Xóa bản ghi thưởng/phạt này?")) return;

            DuLieu.ThuongPhats.RemoveAll(t => t.Id == id);
            DuLieu.Luu();
            LamMoi();
        }
    }

    public class TrangThongKe : TrangCon
    {
        public TrangThongKe() : base("Tổng quan")
        {
            var homNay = DateTime.Today;
            int diLamHomNay = DuLieu.ChamCongs.Count(c => c.Ngay.Date == homNay && (c.TrangThai == "Đi làm" || c.TrangThai == "Đi muộn"));
            var bangLuong = DuLieu.TinhBangLuong(homNay.Month, homNay.Year);

            var hangThe = new TableLayoutPanel { Dock = DockStyle.Top, Height = 104, ColumnCount = 4, RowCount = 1 };
            for (int i = 0; i < 4; i++) hangThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            hangThe.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            hangThe.Controls.Add(TaoThe("Tổng nhân viên", DuLieu.NhanViens.Count.ToString(), GiaoDien.MauChinh), 0, 0);
            hangThe.Controls.Add(TaoThe("Số phòng ban", DuLieu.PhongBans.Count.ToString(), GiaoDien.MauTim), 1, 0);
            hangThe.Controls.Add(TaoThe("Đi làm hôm nay", diLamHomNay.ToString(), GiaoDien.MauXanh), 2, 0);
            hangThe.Controls.Add(TaoThe("Quỹ lương tháng " + homNay.Month, GiaoDien.Tien(bangLuong.Sum(k => k.ThucLinh)), GiaoDien.MauCam), 3, 0);

            var bieuDo = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            var vung = new ChartArea();
            vung.AxisX.MajorGrid.Enabled = false;
            vung.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            bieuDo.ChartAreas.Add(vung);

            var cot = new Series { ChartType = SeriesChartType.Column, Color = GiaoDien.MauChinh, IsValueShownAsLabel = true };
            foreach (var pb in DuLieu.PhongBans)
                cot.Points.AddXY(pb.Ten, DuLieu.NhanViens.Count(n => n.MaPhongBan == pb.Ma));
            bieuDo.Series.Add(cot);
            bieuDo.Titles.Add(new Title("Số nhân viên theo phòng ban", Docking.Top, GiaoDien.FontDam, GiaoDien.MauChu));

            var gridTop = GiaoDien.TaoBang("HoTen|Họ tên", "PhongBan|Phòng ban", "ThucLinh|Thực lĩnh");
            GiaoDien.CanPhai(gridTop, "ThucLinh");
            gridTop.DataSource = bangLuong
                .OrderByDescending(k => k.ThucLinh).Take(5)
                .Select(k => new { k.HoTen, k.PhongBan, ThucLinh = GiaoDien.Tien(k.ThucLinh) })
                .ToList();

            var lblTop = new Label
            {
                Text = "Top 5 thực lĩnh tháng " + homNay.Month, Dock = DockStyle.Top, Height = 36,
                Font = GiaoDien.FontDam, ForeColor = GiaoDien.MauChu, TextAlign = ContentAlignment.MiddleLeft
            };
            var khungTop = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 0, 0) };
            khungTop.Controls.Add(gridTop);
            khungTop.Controls.Add(lblTop);
            gridTop.BringToFront();

            var hangDuoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            hangDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            hangDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            hangDuoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            hangDuoi.Controls.Add(bieuDo, 0, 0);
            hangDuoi.Controls.Add(khungTop, 1, 0);

            NoiDung.Controls.Add(hangDuoi);
            NoiDung.Controls.Add(hangThe);
            hangDuoi.BringToFront();
        }

        private static Panel TaoThe(string tieuDe, string giaTri, Color mau)
        {
            var the = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 250, 252), Margin = new Padding(0, 0, 12, 12) };
            var vach = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = mau };
            var lblGia = new Label
            {
                Text = giaTri, Dock = DockStyle.Top, Height = 48, ForeColor = mau,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft, Padding = new Padding(14, 0, 0, 0)
            };
            var lblTen = new Label
            {
                Text = tieuDe, Dock = DockStyle.Fill, ForeColor = GiaoDien.MauXam,
                TextAlign = ContentAlignment.TopLeft, Padding = new Padding(14, 4, 0, 0)
            };
            the.Controls.Add(lblTen);
            the.Controls.Add(lblGia);
            the.Controls.Add(vach);
            return the;
        }
    }
}
