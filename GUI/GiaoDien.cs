using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public static class GiaoDien
    {
        public static readonly Color MauChinh   = Color.FromArgb(37, 99, 235);
        public static readonly Color MauXanh    = Color.FromArgb(22, 163, 74);
        public static readonly Color MauDo      = Color.FromArgb(220, 38, 38);
        public static readonly Color MauCam     = Color.FromArgb(234, 88, 12);
        public static readonly Color MauTim     = Color.FromArgb(124, 58, 237);
        public static readonly Color MauXam     = Color.FromArgb(100, 116, 139);
        public static readonly Color MauNen     = Color.FromArgb(241, 245, 249);
        public static readonly Color MauSidebar = Color.FromArgb(30, 41, 59);
        public static readonly Color MauChu     = Color.FromArgb(30, 41, 59);

        public static readonly Font FontThuong = new Font("Segoe UI", 10F);
        public static readonly Font FontDam    = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font FontTieuDe = new Font("Segoe UI", 18F, FontStyle.Bold);

        private static readonly CultureInfo viVN = new CultureInfo("vi-VN");

        public static Label TaoNhan(string text)
        {
            return new Label { Text = text, AutoSize = true, Font = FontThuong, ForeColor = MauChu, Margin = new Padding(12, 10, 4, 0) };
        }

        public static TextBox TaoOChu(int rong)
        {
            return new TextBox { Width = rong, Font = FontThuong, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(3, 6, 3, 3) };
        }

        public static ComboBox TaoCombo(int rong, IEnumerable<string> muc = null, bool coTatCa = false)
        {
            var cb = new ComboBox { Width = rong, Font = FontThuong, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(3, 6, 3, 3) };
            if (muc != null)
            {
                var ds = new List<string>();
                if (coTatCa) ds.Add("Tất cả");
                ds.AddRange(muc);
                cb.Items.AddRange(ds.ToArray());
                if (cb.Items.Count > 0) cb.SelectedIndex = 0;
            }
            return cb;
        }

        public static void NapCombo(ComboBox cb, IEnumerable<MucChon> ds)
        {
            cb.Items.Clear();
            cb.Items.AddRange(ds.ToArray());
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
        }

        public static void ChonTheoMa(ComboBox cb, string ma)
        {
            foreach (MucChon m in cb.Items)
                if (m.Ma == ma) { cb.SelectedItem = m; return; }
        }

        public static string LayMa(ComboBox cb)
        {
            var m = cb.SelectedItem as MucChon;
            return m == null ? null : m.Ma;
        }

        public static NumericUpDown TaoSo(decimal min, decimal max, decimal buoc, int rong = 150)
        {
            return new NumericUpDown
            {
                Minimum = min, Maximum = max, Increment = buoc, Width = rong, Font = FontThuong,
                ThousandsSeparator = max >= 100000, TextAlign = HorizontalAlignment.Right, Margin = new Padding(3, 6, 3, 3)
            };
        }

        public static DateTimePicker TaoNgay()
        {
            return new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 140, Font = FontThuong, Margin = new Padding(3, 6, 3, 3) };
        }

        public static Button TaoNut(string text, Color mau, int rong = 110)
        {
            var nut = new Button
            {
                Text = text, Width = rong, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = mau,
                ForeColor = Color.White, Font = FontDam, Cursor = Cursors.Hand, Margin = new Padding(8, 3, 0, 3)
            };
            nut.FlatAppearance.BorderSize = 0;
            return nut;
        }

        public static FlowLayoutPanel TaoThanhCongCu()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true, Padding = new Padding(0, 0, 0, 12)
            };
        }

        public static DataGridView TaoBang(params string[] cot)
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(226, 232, 240),
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 42,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = FontThuong
            };
            g.RowTemplate.Height = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = MauNen;
            g.ColumnHeadersDefaultCellStyle.ForeColor = MauChu;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = MauNen;
            g.ColumnHeadersDefaultCellStyle.Font = FontDam;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = MauChu;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            foreach (var c in cot)
            {
                var p = c.Split('|');
                g.Columns.Add(new DataGridViewTextBoxColumn { Name = p[0], DataPropertyName = p[0], HeaderText = p[1] });
            }
            return g;
        }

        public static void CanPhai(DataGridView g, params string[] tenCot)
        {
            foreach (var t in tenCot)
                g.Columns[t].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        public static string MaDangChon(DataGridView g)
        {
            // Chỉ thao tác trên dòng người dùng thực sự chọn, tránh xóa nhầm dòng đầu tiên.
            if (g == null || g.SelectedRows.Count == 0) return null;
            return Convert.ToString(g.SelectedRows[0].Cells[0].Value);
        }

        public static TableLayoutPanel TaoBangNhap()
        {
            var b = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 4, Padding = new Padding(10) };
            b.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            b.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            b.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            b.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            return b;
        }

        public static void ThemDong(TableLayoutPanel b, string nhan1, Control o1, string nhan2 = null, Control o2 = null)
        {
            int dong = b.RowCount;
            b.RowCount = dong + 1;
            b.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            ThemODong(b, nhan1, o1, 0, dong);
            if (o2 != null) ThemODong(b, nhan2, o2, 2, dong);
            DatChieuCao(b);
        }

        private static void ThemODong(TableLayoutPanel b, string nhan, Control o, int cot, int dong)
        {
            var lbl = new Label { Text = nhan, AutoSize = true, Font = FontThuong, ForeColor = MauChu, Anchor = AnchorStyles.Left };
            o.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            o.Margin = new Padding(0, 0, 30, 0);
            b.Controls.Add(lbl, cot, dong);
            b.Controls.Add(o, cot + 1, dong);
        }

        public static void ThemHangNut(TableLayoutPanel b, params Button[] nuts)
        {
            int dong = b.RowCount;
            b.RowCount = dong + 1;
            b.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            var flow = new FlowLayoutPanel { AutoSize = true, Anchor = AnchorStyles.Left };
            flow.Controls.AddRange(nuts);
            b.Controls.Add(flow, 1, dong);
            b.SetColumnSpan(flow, 3);
            DatChieuCao(b);
        }

        private static void DatChieuCao(TableLayoutPanel b)
        {
            b.Height = b.Padding.Vertical + b.RowStyles.Cast<RowStyle>().Sum(r => (int)r.Height);
        }

        public static string Tien(decimal soTien)
        {
            return soTien.ToString("N0", viVN) + " đ";
        }

        public static string BoDau(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder();
            foreach (char c in s.Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            return sb.ToString().Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
        }

        public static void ThongBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Quản lý nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Loi(string noiDung)
        {
            MessageBox.Show(noiDung, "Quản lý nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool XacNhan(string noiDung)
        {
            return MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }

    public class MucChon
    {
        public string Ma { get; private set; }
        public string Ten { get; private set; }
        public MucChon(string ma, string ten) { Ma = ma; Ten = ten; }
        public override string ToString() { return Ten; }
    }

    [DesignerCategory("Code")]
    public abstract class TrangCon : UserControl
    {
        protected readonly Panel NoiDung;

        protected TrangCon(string tieuDe)
        {
            Dock = DockStyle.Fill;
            BackColor = GiaoDien.MauNen;
            Padding = new Padding(24);

            var lblTieuDe = new Label
            {
                Text = tieuDe, Font = GiaoDien.FontTieuDe, ForeColor = GiaoDien.MauChu,
                Dock = DockStyle.Top, Height = 56, TextAlign = ContentAlignment.MiddleLeft
            };
            NoiDung = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };

            Controls.Add(lblTieuDe);
            Controls.Add(NoiDung);
            NoiDung.BringToFront();
        }
    }
}
