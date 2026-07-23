# 0004 - Soft delete bằng is_active

**Status:** Accepted

## Bối cảnh
Xóa cứng (cascade delete) sẽ mất lịch sử và phá vỡ tham chiếu chéo service. Cần giữ dữ liệu nhưng ẩn khỏi truy vấn thông thường.

## Quyết định
- Dùng cột **`is_active boolean`** để xóa mềm thay cho DELETE. Mọi truy vấn nghiệp vụ thêm điều kiện `is_active = true`.
- Xóa ngựa → `horses.is_active = false`, và **cascade mềm** sang các bản ghi liên quan ở Racing (race_entries, results, invitations...) qua event `HorseDeletedIntegrationEvent`.
- Với field cần duy nhất (vd `email`), KHÔNG dùng UNIQUE thuần (sẽ chặn đăng ký lại sau khi xóa mềm) mà dùng **partial unique index**:
  `CREATE UNIQUE INDEX ... ON users (email) WHERE is_active = true;`

## Hệ quả
- (+) Giữ lịch sử; cho phép tái sử dụng email sau khi xóa mềm.
- (−) Phải nhớ thêm `is_active = true` ở mọi query (cân nhắc EF Core global query filter).
- (−) Dữ liệu tích lũy theo thời gian (chấp nhận ở quy mô bài tập).
