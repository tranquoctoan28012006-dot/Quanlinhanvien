using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace QuanLyNhanVien
{
    public static class DuLieuRepository
    {
        private static readonly string TepDuLieu = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Data", "QuanLyNhanVien.xml");

        public static KhoDuLieu Nap()
        {
            if (!File.Exists(TepDuLieu)) return null;
            try
            {
                var serializer = new XmlSerializer(typeof(KhoDuLieu));
                using (var stream = File.OpenRead(TepDuLieu))
                    return (KhoDuLieu)serializer.Deserialize(stream);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Không thể đọc cơ sở dữ liệu tại: " + TepDuLieu +
                    ". Hãy sao lưu tệp bị lỗi trước khi khởi động lại. Chi tiết: " + ex.Message, ex);
            }
        }

        public static void Luu(KhoDuLieu kho)
        {
            try
            {
                string thuMuc = Path.GetDirectoryName(TepDuLieu);
                if (!Directory.Exists(thuMuc)) Directory.CreateDirectory(thuMuc);
                var serializer = new XmlSerializer(typeof(KhoDuLieu));
                string tepTam = TepDuLieu + ".tmp";
                using (var stream = File.Create(tepTam)) serializer.Serialize(stream, kho);
                if (File.Exists(TepDuLieu))
                    File.Replace(tepTam, TepDuLieu, null);
                else
                    File.Move(tepTam, TepDuLieu);
            }
            catch (Exception ex)
            {
                throw new IOException(
                    "Không thể lưu cơ sở dữ liệu. Kiểm tra quyền ghi thư mục Data. " + ex.Message, ex);
            }
        }
    }
}
