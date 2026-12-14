# Quanlinhanvien

# Phần 1: Thông tin sinh viên - đề tài đồ án

## Sinh viên thực hiện:
1. Trần Quốc Toản - 24810310450
2. Nguyễn Hữu Sơn - 24810310436
3. Phạm Anh Tiến - 24810310635
   
## Đề tài: Xây dựng phần mềm Quản lý nhân viên (C# .NET WinForms)

## Giới thiệu tổng quan:
1. Phần giao diện: Gồm khung giao diện chính (`MainForm` với thanh điều hướng bên trái) và tổng cộng **9 giao diện chức năng** chia thành 3 nhóm nghiệp vụ:
   - Nhóm **Nhân viên**: Danh sách nhân viên, Thêm / Sửa nhân viên, Tìm kiếm nâng cao (Do **Trần Quốc Toản** làm).
   - Nhóm **Tổ chức & Chấm công**: Phòng ban, Chức vụ, Chấm công (Do **Nguyễn Hữu Sơn** làm).
   - Nhóm **Lương & Báo cáo**: Bảng lương, Thưởng / Phạt, Thống kê tổng quan (Do **Phạm Anh Tiến** làm).
2. Phần cấu trúc thư mục và tệp mã nguồn:
   - `Models.cs`: Định nghĩa 6 lớp đối tượng dữ liệu (`PhongBan`, `ChucVu`, `NhanVien`, `ChamCong`, `ThuongPhat`, `KetQuaLuong`).
   - `DuLieu.cs`: Lưu trữ và khởi tạo sẵn dữ liệu mẫu (4 phòng ban, 4 chức vụ, 8 nhân viên, dữ liệu chấm công tháng hiện tại và thưởng/phạt) cùng các hàm xử lý nghiệp vụ và tính lương.
   - `GiaoDien.cs` & `MainForm.cs`: Chứa các thành phần giao diện dùng chung, định dạng tiền tệ (`vi-VN`), tìm kiếm không dấu và cửa sổ điều hướng chính.
   - Thư mục `Modules/`: Chứa mã nguồn chi tiết của 3 phân hệ (`NhanVienModule.cs`, `ToChucChamCongModule.cs`, `LuongBaoCaoModule.cs`).
   - `Program.cs` & `QuanLyNhanVien.csproj`: Điểm khởi chạy chương trình (.NET Framework 4.8, sử dụng thư viện `System.Windows.Forms.DataVisualization`).
3. Phần kết luận

# Phần 2: Hướng dẫn chạy và ảnh giao diện

## Cách chạy chương trình
<br>- Mở tệp `QuanLyNhanVien.sln` bằng Visual Studio (hỗ trợ .NET Framework 4.8).
<br>- Nhấn **F5** (hoặc nút **Start**) để chạy chương trình. Chương trình đã tích hợp sẵn dữ liệu mẫu trong bộ nhớ nên có thể thao tác và kiểm thử ngay mà không cần cài đặt cơ sở dữ liệu ngoài.

## Màn hình Thống kê tổng quan (Màn hình mặc định khi khởi chạy)
<br>Ngay khi khởi chạy chương trình, giao diện **Thống kê tổng quan** sẽ hiển thị mặc định cùng thanh sidebar **QUẢN LÝ NHÂN SỰ** bên trái chứa toàn bộ các nút điều hướng chức năng. Tại đây hiển thị các số liệu tổng hợp và biểu đồ trực quan về tình hình nhân sự, phòng ban và quỹ lương của công ty. 

<br> <img width="1262" height="767" alt="image" src="https://github.com/user-attachments/assets/d2853a93-00fd-4751-bdaa-0265f2ff9548" />


## Màn hình Danh sách nhân viên
<br>- Tại menu bên trái chọn **Danh sách nhân viên** trong nhóm **NHÂN VIÊN** để xem toàn bộ nhân sự hiện có (dữ liệu mẫu gồm 8 nhân viên từ `NV001` - Nguyễn Văn An đến `NV008` - Hoàng Thanh Mai).
<br>- Hiển thị đầy đủ các trường thông tin cơ bản (mã NV, họ tên, giới tính, phòng ban, chức vụ, lương cơ bản...) cùng các thao tác chọn sửa, xóa nhân viên. Lưu ý: khi xóa một nhân viên, dữ liệu chấm công và thưởng/phạt liên quan của nhân viên đó cũng sẽ được hệ thống tự động xóa theo.

<br> <img width="1265" height="770" alt="image" src="https://github.com/user-attachments/assets/c1a24169-283c-408d-8f50-4e2b249721d7" />


## Màn hình Thêm / Sửa nhân viên
<br>- Chọn chức năng **Thêm / Sửa nhân viên** để mở form nhập liệu thông tin chi tiết nhân sự gồm: Họ tên, Ngày sinh, Giới tính, Số điện thoại, Email, Địa chỉ, Phòng ban, Chức vụ, Lương cơ bản và Ngày vào làm.
<br>- Khi thêm mới, hệ thống tự động sinh mã nhân viên tăng dần (ví dụ tiếp theo dữ liệu mẫu là `NV009`). Sau khi điền thông tin và lưu, dữ liệu sẽ được cập nhật ngay vào danh sách.

<br> <img width="1262" height="770" alt="image" src="https://github.com/user-attachments/assets/e9c224e1-72aa-4e02-b149-b3f2fae20f83" />


## Màn hình Tìm kiếm nâng cao
<br>- Chọn **Tìm kiếm nâng cao** để tra cứu nhân viên nhanh chóng theo nhiều tiêu chí (tên, mã, phòng ban, chức vụ, khoảng lương...).
<br>- Chương trình hỗ trợ tìm kiếm linh hoạt không phân biệt dấu tiếng Việt (ví dụ có thể gõ `nguyen van an` hoặc `NV001` để tìm thử).

<br> <img width="1262" height="771" alt="image" src="https://github.com/user-attachments/assets/15f14d3b-b720-4895-a2ce-32d59f6640a9" />


## Màn hình Phòng ban
<br>- Trong nhóm **TỔ CHỨC & CHẤM CÔNG**, chọn **Phòng ban** để quản lý danh sách các đơn vị trong công ty.
<br>- Dữ liệu mẫu khởi tạo sẵn 4 phòng ban: `PB01` (Công nghệ thông tin), `PB02` (Nhân sự), `PB03` (Kế toán) và `PB04` (Kinh doanh). Người dùng có thể thêm, sửa hoặc xóa phòng ban kèm mô tả chi tiết.

<br> <img width="1262" height="767" alt="image" src="https://github.com/user-attachments/assets/dafe1687-5395-4f1c-ada7-24f47d242431" />


## Màn hình Chức vụ
<br>- Chọn mục **Chức vụ** để quản lý danh mục chức vụ kèm mức phụ cấp tương ứng.
<br>- Dữ liệu mẫu gồm 4 chức vụ: `CV01` (Nhân viên - phụ cấp 0 đ), `CV02` (Trưởng nhóm - 2.000.000 đ), `CV03` (Trưởng phòng - 5.000.000 đ), `CV04` (Giám đốc - 10.000.000 đ). Mức phụ cấp này sẽ được tự động cộng khi tính bảng lương.

<br> <img width="1257" height="767" alt="image" src="https://github.com/user-attachments/assets/90b64b51-63eb-49e0-9935-8eade200bf33" />


## Màn hình Chấm công
<br>- Chọn **Chấm công** để theo dõi và cập nhật tình trạng làm việc theo từng ngày của nhân viên với 4 trạng thái: **Đi làm**, **Đi muộn**, **Nghỉ phép** và **Nghỉ không phép**.
<br>- Hệ thống đã khởi tạo sẵn dữ liệu chấm công mẫu từ ngày 1 đến ngày hiện tại trong tháng (loại trừ ngày Chủ nhật) để tiện kiểm thử. Khi thay đổi trạng thái chấm công, số ngày công thực tế sẽ được cập nhật đồng bộ sang bảng lương.

<br> <img width="1265" height="767" alt="image" src="https://github.com/user-attachments/assets/58b98377-6210-4b68-ab0a-7d59d89f547c" />


## Màn hình Bảng lương
<br>- Trong nhóm **LƯƠNG & BÁO CÁO**, chọn **Bảng lương** để xem và tính lương chi tiết theo tháng/năm cho từng nhân viên.
<br>- Lương được tính tự động theo công thức chuẩn của chương trình (với ngày công chuẩn là **26 ngày/tháng**):
<br>  + **Ngày công**: Tổng số ngày chấm công trong tháng có trạng thái khác *"Nghỉ không phép"*.
<br>  + **Lương ngày**: `Làm tròn(Lương cơ bản / 26 * Ngày công)`.
<br>  + **Thực lĩnh**: `Lương ngày + Phụ cấp chức vụ + Thưởng - Phạt`.
<br> Ngoài ra còn có tính năng xuất file để có thể dễ dàng lưu lại và tra cứu về sau này.

<br> <img width="1262" height="766" alt="image" src="https://github.com/user-attachments/assets/4805acda-622f-4afd-b69a-4a898f21f807" />


## Màn hình Thưởng / Phạt
<br>- Chọn **Thưởng / Phạt** để ghi nhận các khoản khen thưởng hoặc kỷ luật theo tháng/năm cho từng nhân viên kèm số tiền và lý do cụ thể.
<br>- Dữ liệu mẫu tháng hiện tại có sẵn 2 bản ghi để kiểm tra: `NV003` - Lê Hoàng Cường (Thưởng 1.000.000 đ - *"Hoàn thành dự án sớm"*) và `NV006` - Đặng Quốc Huy (Phạt 200.000 đ - *"Đi muộn nhiều lần"*). Mọi khoản thưởng/phạt mới tạo sẽ được tự động cộng/trừ vào cột tương ứng tại màn hình Bảng lương.

<br> <img width="1262" height="772" alt="image" src="https://github.com/user-attachments/assets/94861840-a3f4-4d4f-9158-9bd89a5eee6b" />


# Phần 3: Tổng kết

<br>Trên đây là toàn bộ thông tin thực hiện đề tài và hướng dẫn chạy thử phần mềm Quản lý nhân viên kèm ảnh minh họa 9 màn hình chức năng. Bài làm đã tổng hợp các kiến thức lập trình C# .NET WinForms được học trên lớp kết hợp tự tìm hiểu thêm về tổ chức mã nguồn theo phân hệ và trực quan hóa dữ liệu để sản phẩm được hoàn chỉnh. Cảm ơn thầy/cô đã đọc và rất mong nhận được nhận xét để em/nhóm hoàn thiện hơn.
<br>
<br>Em/Chúng em xin cảm ơn!
