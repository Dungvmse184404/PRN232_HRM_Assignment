# 0002 — Gán role bằng bitmask

**Status:** Accepted

## Bối cảnh
Có 5 role cố định (Admin, HorseOwner, Jockey, Spectator, RaceReferee), một user có thể nhiều role. Hệ thống chạy local, dữ liệu nhỏ, ưu tiên đơn giản để học.

## Quyết định
Lưu role bằng **bitmask** trong một cột `users.roles` kiểu `int`, dùng `[Flags] enum`:
`Admin=1, HorseOwner=2, Jockey=4, Spectator=8, RaceReferee=16`.
Bỏ bảng nối `user_roles`.

- Gán: `roles |= Role.Jockey` · Gỡ: `roles &= ~Role.Jockey` · Kiểm tra: `(roles & Role.Jockey) != 0`.
- Bảng `roles`/`permissions`/`role_permissions` là **tùy chọn**, chỉ thêm nếu cần phân quyền chi tiết.

## Hệ quả
- (+) Đơn giản, không join, đủ cho 5 role.
- (−) Không lưu lịch sử ai gán/khi nào.
- (−) Tìm user theo role không dùng được index (chấp nhận ở quy mô nhỏ).

## Thay thế nếu cần
Quay lại bảng nối `user_roles` khi cần audit phân quyền hoặc phân quyền chi tiết.
