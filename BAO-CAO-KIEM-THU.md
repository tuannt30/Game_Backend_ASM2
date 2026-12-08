# BÁO CÁO KIỂM THỬ — ASM 2 (GAM106)

- **Project Unity:** `C:\backend\backend` (Unity 6000.3.24f1, URP 2D)
- **Back-End API:** `http://localhost:5254`
- **Scene kiểm thử:** `Assets/Scenes/Main.unity`
- **Script chính:** `Assets/Scripts/ApiClient.cs`, `Assets/Scripts/GameUI.cs`, `Assets/Scripts/Models.cs`
- **Ngày kiểm thử:** 08/12/2026
- **Phương thức:** Play Mode trong Unity Editor, thao tác qua UGUI (nhập liệu/bấm nút), đối chiếu HTTP status + JSON trả về từ BE.
- **Tài khoản test:** `player01` / `Test@1234` (id 85) và `pony171554` / `Test@1234` (id 86, tạo trong lúc test).

## 1. Tổng hợp kết quả

| Mã TC | Nội dung | Kết quả mong đợi | Kết quả thực tế | Kết luận |
|-------|----------|------------------|-----------------|----------|
| TC-C01 | Đăng nhập đúng thông tin | Vào Game Panel, hiển thị thông tin tài khoản | GamePanel hiện, meText = `ID 85 · player01 · Player · GAGFLG7U · balance 0` | **PASS** |
| TC-C02 | Đăng nhập sai mật khẩu | Báo lỗi 401, ở lại Auth Panel | authStatus = `Lỗi 401: Sai tên đăng nhập hoặc mật khẩu`, authPanel vẫn hiện | **PASS** |
| TC-C03 | Đăng ký tài khoản mới | 201, thông báo đăng ký thành công | authStatus = `Đăng ký thành công (201). Hãy đăng nhập.` | **PASS** |
| TC-C04 | Đăng ký trùng tên đăng nhập | 409, báo tên đã tồn tại | authStatus = `Lỗi 409: Tên đăng nhập đã tồn tại` | **PASS** |
| TC-C05 | Lấy thông tin tài khoản (`/api/accounts/me`) | Hiển thị id, username, role, accountCode, balance | meText = `ID 86 · pony171554 · Player · GAFBSW7G · balance 0` | **PASS** |
| TC-C06 | Lấy danh sách lớp nhân vật (`/api/classes`) | 3 nút lớp: Warrior / Mage / Archer | 3 nút hiện đúng, chọn được, `selectedClassId` đổi theo | **PASS** |
| TC-C07 | Tạo nhân vật hợp lệ | Nhân vật mới xuất hiện trong danh sách với stat theo lớp | `#57 PonyKnight · Mage · Lv1 · HP90/ATK18/DEF4`, status `Có 2 nhân vật` | **PASS** |
| TC-C08 | Tạo nhân vật tên rỗng | 400, không tạo nhân vật | status hiện body problem-details: `"errors":{"Name":["The Name field is required."]}`, danh sách không đổi | **PASS** |
| TC-C09 | Level-up nhân vật | Cấp +1, stat tăng theo hệ số lớp | `#57 PonyKnight · Mage · Lv2 · HP100/ATK23/DEF5` | **PASS** |
| TC-C10 | Xoá nhân vật | 204, nhân vật biến mất, danh sách cập nhật đúng | status `Có 1 nhân vật`, danh sách còn 1 dòng (`Row_55`) | **PASS** |
| TC-C11 | Gọi API khi token không hợp lệ | 401, xử lý lỗi không crash | 401 `Phiên đăng nhập không hợp lệ hoặc đã hết hạn.` | **PASS** |

**Kết quả: 11/11 PASS.**

## 2. Ca kiểm thử bổ sung (ngoài 11 TC)

| Nội dung | Kết quả thực tế | Kết luận |
|----------|-----------------|----------|
| Level-up id không tồn tại (`id=999999`) | `Lỗi 404: Không tìm thấy nhân vật của bạn` | PASS |
| Xoá id không tồn tại (`id=999999`) | `Lỗi 404: Không tìm thấy nhân vật của bạn` | PASS |
| Đăng xuất | authPanel hiện lại, gamePanel ẩn, token bị xoá (`tokenLen=0`) | PASS |
| Đăng nhập tài khoản chưa có nhân vật | gamePanel hiện, status `Có 0 nhân vật`, danh sách rỗng | PASS |
| Tạo nhân vật khi chưa chọn lớp | Chặn ở client, không gửi request | PASS |

## 3. Bug phát hiện và đã sửa

| # | Mô tả | Nguyên nhân | Cách sửa | Trạng thái |
|---|-------|-------------|----------|-----------|
| 1 | Danh sách nhân vật bị **cộng dồn** dòng sau mỗi lần refresh/tạo/xoá (1 nhân vật hiện 2-3 dòng) | `Destroy()` bị Unity hoãn tới cuối frame, row mới được `AddRow` ngay trong cùng frame nên `childCount` cũ vẫn còn | Đổi `ClearRows()`/`ClearChildren()` sang `DestroyImmediate()` | **Đã sửa, verify PASS** (trước fix: 3 dòng; sau fix: 1 dòng) |
| 2 | Bấm nút UI không ăn, console báo `InvalidOperationException` từ `StandaloneInputModule` | Project dùng Input System package, module cũ không tương thích | Thay bằng `InputSystemUIInputModule` | **Đã sửa** |

## 4. Ghi chú về Back-End (quan sát được khi test)

1. **Không kiểm tra trùng tên nhân vật:** BE cho phép tạo nhiều nhân vật cùng tên trên một tài khoản; chỉ chặn tên rỗng/ngắn hơn 2 ký tự (400).
2. **Level-up miễn phí:** không trừ `balance`, chỉ tính lại stat theo `base*` + `perLevel*` của lớp, chặn ở cấp 100 (409).
3. **Định dạng lỗi không đồng nhất:** lỗi validate 400 trả nguyên body problem-details JSON (hiển thị thô trên UI), còn 401/404/409 trả `{message}` gọn. Nếu cần UI đẹp hơn thì parse riêng nhánh 400.
4. **Id nhân vật không tái sử dụng:** sau khi xoá id 56, lần tạo kế tiếp cấp id 57.
5. **`GET /api/classes` và `GET /api/characters` trả mảng gốc** (không bọc trong object) → client phải wrap trước khi dùng `JsonUtility`.

## 5. Hình ảnh minh chứng

| File | Nội dung |
|------|----------|
| `Assets/Screenshots/screenshot-20261208-170912.png` | Màn hình đăng nhập |
| `Assets/Screenshots/layout-v2.png` | Game Panel sau khi chỉnh layout (không tràn/đè) |
| `Assets/Screenshots/final-game.png` | Game Panel sau khi đăng nhập, có danh sách nhân vật |
