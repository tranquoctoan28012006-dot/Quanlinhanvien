using System;

namespace QuanLyNhanVien
{

    public class PhongBan
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string MoTa { get; set; } = "";
    }

    public class ChucVu
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public decimal PhuCap { get; set; }
    }

    public class NhanVien
    {
        public string Ma { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; } = new DateTime(2000, 1, 1);
        public string GioiTinh { get; set; } = "Nam";
        public string SoDienThoai { get; set; } = "";
        public string Email { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string MaPhongBan { get; set; } = "";
        public string MaChucVu { get; set; } = "";
        public decimal LuongCoBan { get; set; }
        public DateTime NgayVaoLam { get; set; } = DateTime.Today;
    }

    public class ChamCong
    {
        public string MaNV { get; set; } = "";
        public DateTime Ngay { get; set; }
        public string TrangThai { get; set; } = "Đi làm";
    }

    public class ThuongPhat
    {
        public int Id { get; set; }
        public string MaNV { get; set; } = "";
        public int Thang { get; set; }
        public int Nam { get; set; }
        public string Loai { get; set; } = "Thưởng";
        public decimal SoTien { get; set; }
        public string LyDo { get; set; } = "";
    }

    public class KetQuaLuong
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string PhongBan { get; set; }
        public int NgayCong { get; set; }
        public decimal LuongNgay { get; set; }
        public decimal PhuCap { get; set; }
        public decimal Thuong { get; set; }
        public decimal Phat { get; set; }
        public decimal ThucLinh { get; set; }
    }
}
