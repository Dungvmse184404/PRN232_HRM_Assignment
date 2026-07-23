# 0003 - Không phê duyệt tài khoản

**Status:** Accepted (thay cho FR-03 gốc)

## Bối cảnh
FR-03 ban đầu cho Admin "duyệt đăng ký tham gia hệ thống". Thực tế: tạo tài khoản là việc cá nhân, không cần admin duyệt. Việc cần duyệt là **đăng ký tham gia cuộc đua**.

## Quyết định
- Tài khoản **tự đăng ký và Active ngay** (HorseOwner / Jockey / Spectator). Bỏ trạng thái `Pending`, bỏ `approved_by` / `reject_reason`. `UserStatus` chỉ còn `Active` / `Locked`.
- Admin **không** duyệt tài khoản; chỉ **khóa/mở** tài khoản (FR-04).
- Việc Admin duyệt nằm ở **`race_entries`** (đăng ký ngựa tham gia cuộc đua) - `EntryStatus`: PendingApproval → Approved.
- Bỏ luôn **duyệt hồ sơ ngựa** (xóa bảng `horse_reviews`); Horse Owner tự quản lý ngựa.

## Hệ quả
- (+) Luồng đăng nhập đơn giản hơn; đúng nghiệp vụ thực tế.
- (−) Cần kiểm soát chất lượng ở khâu duyệt race_entry thay vì ở khâu tạo tài khoản/ngựa.
- Event đổi: `UserApproved...` → `UserRegistered...`, `HorseApproved...` → `HorseRegistered...`.
