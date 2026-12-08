# Revit API 05 - GeometryObject & Adjacent Elements (Slide 6 - Slide 14)

## 3 lệnh trong `RevitAPI_05_Geometry.dll`

1. **`F002_WallGeometry`** *(Slide 7–9)*
   - Chọn 1 hoặc nhiều `Wall` trên mô hình -> bấm **Run** -> hiển thị số cạnh (`Edges`) và số mặt (`Faces`) của tường thông qua `GeometryElement` và `Solid`.
2. **`F003_FindAdjacentElement`** *(Slide 10–12)*
   - Chọn 1 đối tượng (ví dụ `Structural Column`) -> bấm **Run** -> lấy `BoundingBoxXYZ`, tạo `BoundingBoxIntersectsFilter` và liệt kê toàn bộ đối tượng nằm lân cận.
3. **`F003_FindAdjacentElement_Filtered`** *(Slide 13–14)*
   - Mở rộng từ `F003`: lọc chỉ giữ lại **Dầm** (`OST_StructuralFraming`), **Cột** (`OST_StructuralColumns`), **Sàn** (`OST_Floors`) nằm lân cận và tự loại bỏ chính đối tượng đang chọn.

## Build & Chạy

1. Mở `RevitAPI_05_Geometry.sln` bằng Visual Studio 2022 (để nguyên cấu hình `AutoDetect`).
2. Nhấn **Ctrl + Shift + B** để build ra `RevitAPI_05_Geometry\bin\AutoDetect\net8.0-windows\RevitAPI_05_Geometry.dll`.
3. Nạp file `.dll` bằng **Add-In Manager 2025 (Manual Mode)** -> chọn đối tượng trên mô hình trước -> bấm **Run**.
