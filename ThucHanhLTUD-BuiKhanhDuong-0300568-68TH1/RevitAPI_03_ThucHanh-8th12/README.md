# Thực hành Revit API 03 - Parameters và Data Export (v2 - Fix lỗi thiếu Reference RevitAPI)

## Bản v2 đã sửa gì?
- **Tự động nhận diện phiên bản Revit trên máy (`AutoDetect`)**: Khi mở `RevitAPI_03_ThucHanh.sln`, project mặc định chạy ở cấu hình `AutoDetect`, tự quét các ổ `C:`, `D:`, `E:` để tìm `RevitAPI.dll` và `RevitAPIUI.dll` (từ Revit 2026 về 2019), đồng thời tự chọn đúng `.NET 8` (Revit 2025–2026) hoặc `.NET Framework 4.8` (Revit 2019–2024).
- **Dự phòng tải qua NuGet**: Nếu bạn cài Revit ở thư mục đặc biệt ngoài đường dẫn chuẩn, project tự động tải `Nice3point.Revit.Api.RevitAPI` và `Nice3point.Revit.Api.RevitAPIUI` từ NuGet để build không bao giờ gặp lỗi `CS0246`.
- **Tách riêng từng Configuration theo năm**: Có sẵn `AutoDetect`, `Revit2026`, `Revit2025`, `Revit2024`, `Revit2023`, `Revit2022`, `Revit2021`, `Revit2020`, `Revit2019` nếu bạn cài nhiều bản Revit cùng lúc.

## Cách Build & Chạy
1. Giải nén file ZIP mới (không ghi đè lẫn file cũ).
2. Mở `RevitAPI_03_ThucHanh.sln` bằng **Visual Studio 2022**.
3. Để nguyên cấu hình `AutoDetect` (hoặc chọn đúng năm Revit đang mở trên thanh toolbar trên cùng).
4. Kiểm tra trong **Solution Explorer -> Dependencies -> Assemblies (hoặc Packages)**: không còn tam giác vàng ở `RevitAPI` và `RevitAPIUI`.
5. Nhấn **Build -> Rebuild Solution (Ctrl+Shift+B)** -> lấy file `RevitAPI_03_ThucHanh.dll` trong thư mục `bin\AutoDetect\...` (hoặc `bin\Revit20xx\...`) nạp vào **Add-In Manager** của Revit.
