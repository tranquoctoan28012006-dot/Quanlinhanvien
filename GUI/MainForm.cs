using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    [DesignerCategory("Code")]
    public class MainForm : Form
    {
        public static MainForm Hien;

        private readonly Panel khuNoiDung = new Panel { Dock = DockStyle.Fill };
        private readonly FlowLayoutPanel menu = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        private readonly Dictionary<Type, Button> cacNut = new Dictionary<Type, Button>();

        private static readonly Color MauChuMenu = Color.FromArgb(203, 213, 225);

        public MainForm()
        {
            Hien = this;
            FormClosing += (s, e) => DuLieu.Luu();
            Text = "Phần mềm Quản lý nhân viên";
            Font = GiaoDien.FontThuong;
            BackColor = GiaoDien.MauNen;
            Size = new Size(1280, 780);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 250, BackColor = GiaoDien.MauSidebar };
            var logo = new Label
            {
                Text = "QUẢN LÝ NHÂN SỰ", Dock = DockStyle.Top, Height = 80, ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter
            };
            menu.BackColor = GiaoDien.MauSidebar;
            sidebar.Controls.Add(menu);
            sidebar.Controls.Add(logo);
            menu.BringToFront();

            ThemNhom("NHÂN VIÊN");
            ThemMenu<TrangDanhSachNhanVien>("Danh sách nhân viên");
            ThemMenu<TrangThemSuaNhanVien>("Thêm / Sửa nhân viên");
            ThemMenu<TrangTimKiemNhanVien>("Tìm kiếm nâng cao");

            ThemNhom("TỔ CHỨC & CHẤM CÔNG");
            ThemMenu<TrangPhongBan>("Phòng ban");
            ThemMenu<TrangChucVu>("Chức vụ");
            ThemMenu<TrangChamCong>("Chấm công");

            ThemNhom("LƯƠNG & BÁO CÁO");
            ThemMenu<TrangBangLuong>("Bảng lương");
            ThemMenu<TrangThuongPhat>("Thưởng / Phạt");
            ThemMenu<TrangThongKe>("Thống kê tổng quan");

            Controls.Add(khuNoiDung);
            Controls.Add(sidebar);
            khuNoiDung.BringToFront();

            MoTrang(new TrangThongKe());
        }

        private void ThemNhom(string ten)
        {
            menu.Controls.Add(new Label
            {
                Text = ten, Width = 250, Height = 40, Margin = new Padding(0),
                Padding = new Padding(16, 0, 0, 6), TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = GiaoDien.MauXam
            });
        }

        private void ThemMenu<T>(string ten) where T : TrangCon, new()
        {
            var nut = new Button
            {
                Text = ten, Width = 250, Height = 46, Margin = new Padding(0),
                Padding = new Padding(16, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat, BackColor = GiaoDien.MauSidebar, ForeColor = MauChuMenu,
                Font = GiaoDien.FontThuong, Cursor = Cursors.Hand
            };
            nut.FlatAppearance.BorderSize = 0;
            nut.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            nut.Click += (s, e) => MoTrang(new T());

            cacNut[typeof(T)] = nut;
            menu.Controls.Add(nut);
        }

        public void MoTrang(TrangCon trang)
        {
            var cu = khuNoiDung.Controls.Cast<Control>().ToList();
            khuNoiDung.Controls.Clear();
            foreach (var c in cu) c.Dispose();

            khuNoiDung.Controls.Add(trang);

            foreach (var kv in cacNut)
            {
                bool dangChon = kv.Key == trang.GetType();
                kv.Value.BackColor = dangChon ? GiaoDien.MauChinh : GiaoDien.MauSidebar;
                kv.Value.ForeColor = dangChon ? Color.White : MauChuMenu;
            }
        }
    }
}
