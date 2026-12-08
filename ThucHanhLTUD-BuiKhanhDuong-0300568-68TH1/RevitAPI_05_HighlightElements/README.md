# Revit API 05 - Highlight các Elements (Slide 3 - Slide 5)

Project triển khai đầy đủ phần **Highlight các elements** trong `Presentation 11_Revit API 05.pdf`, gồm cả bài mẫu cơ bản (Slide 4) và bài phát triển cộng điểm (Slide 5).

## 3 lệnh có sẵn trong `RevitAPI_05_Highlight.dll`

1. **`F001_HighlightWalls`** *(Slide 4)*
   - Chọn trước các đối tượng (có chứa tường) trên mô hình -> chạy lệnh -> Revit lọc các `Wall`, thêm vào `ElementSet elements` và trả về `Result.Failed` để hiện hộp thoại cảnh báo kèm highlight tường.
2. **`F001_HighlightColumnsAndBeams`** *(Bài cộng điểm Slide 5 - Tự động / Theo vùng chọn)*
   - Nếu **đã quét chọn** một vùng trên mô hình: tự động lọc giữ lại đúng **Cột** (`OST_StructuralColumns`, `OST_Columns`) và **Dầm** (`OST_StructuralFraming`), select và highlight chúng.
   - Nếu **chưa chọn đối tượng nào**: tự động chọn (Select) toàn bộ Cột và Dầm trong mô hình rồi highlight bằng `Result.Failed`.
3. **`F001_PickAndHighlightColumnsBeams`** *(Bài cộng điểm Slide 5 - Chọn trực tiếp bằng chuột)*
   - Khi chạy lệnh, Revit mở chế độ chọn nhưng **chỉ cho phép bấm vào Cột và Dầm** (nhờ `ISelectionFilter`), không chọn nhầm vào tường hay sàn. Chọn xong bấm **Finish** (góc trên bên trái vùng vẽ) -> Revit highlight toàn bộ Cột & Dầm vừa chọn.

## Cách Build & Chạy nhanh

1. Mở `RevitAPI_05_Highlight.sln` bằng **Visual Studio 2022** (mặc định ở `AutoDetect`, tự nhận diện Revit 2025 trên máy).
2. Nhấn **Ctrl + Shift + B** để build ra file `RevitAPI_05_Highlight.dll` trong `RevitAPI_05_Highlight\bin\AutoDetect\net8.0-windows\`.
3. Mở **Add-In Manager 2025 (Manual Mode)** trong Revit -> bấm **Load** chọn `RevitAPI_05_Highlight.dll` -> chọn lệnh cần chạy -> bấm **Run**.
