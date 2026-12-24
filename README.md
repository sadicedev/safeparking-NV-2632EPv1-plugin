# NV-2632EPv1 — plugin barrier cho SafeParking

Plugin phần cứng (barrier) cho bo **NV-2632EPv1** (ESP32, 2 relay). Làn gửi `OPEN1` / `OPEN2` qua cổng COM; bo kích relay tương ứng 0,3 giây rồi trả `OK1` / `OK2`.

| Mục | Giá trị |
|---|---|
| Cổng | COM, mặc định 115200 8N1 (đổi `BaudRate` trong cấu hình làn), không bật DTR/RTS |
| Máy tính → bo | `OPEN1\n` hoặc `OPEN2\n` |
| Bo → máy tính | `OK1\n` / `OK2\n`. Nhận OK → `Acknowledged`; không nhận trong `TimeoutMs` → `Unknown` (`NO_ACK`) |
| Đóng / dừng / trạng thái | Không có (ném `NotSupportedException`) |
| Id plugin | `NV2632EPV1` (chọn trong cài đặt làn) |

## Cấu trúc
- `src/SafeParking.Hardware.Contracts/Barrier`: **bản chép** contract barrier từ SPL (cùng tên assembly và namespace). SPL nạp plugin theo tên assembly và dùng contract của chính nó lúc chạy. SPL đổi giao diện barrier thì phải chép lại.
- `src/SafeParking.Barrier.NV2632EPv1`: plugin.
- `tests/`: xUnit (cần NuGet): `dotnet test`.
- `Deploy/`: `Build-Release.ps1` + `NV2632EPv1-Plugin.iss` → `Deploy\out\NV-2632EPv1-Plugin-Setup.exe`.

## Cài vào máy làn
Chạy `NV-2632EPv1-Plugin-Setup.exe` (tự tìm thư mục cài SafeParking). Cài lần đầu không cần tắt SPL; xong thì **tắt và mở lại SPL** để nạp plugin. Cài đè phiên bản mới thì phải tắt SPL trước. Sau đó chọn plugin `NV-2632EPv1` trong cài đặt barrier của làn.

## Trạng thái kiểm chứng
Biên dịch và logic đã thử ngoài Windows với bản giả của SerialPort. CHƯA chạy `dotnet test` (không tải được NuGet), CHƯA build Inno, CHƯA thử trên bo thật.
