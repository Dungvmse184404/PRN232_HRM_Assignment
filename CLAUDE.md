# CLAUDE.md

Hướng dẫn cho Claude Code khi làm việc trong repo này.

## Dự án
**HRM — Horse Racing Management**: hệ thống quản lý (đăng ký, tổ chức) đua ngựa.
Backend: **.NET 8**, **microservices**, **Clean Architecture + DDD**. Chỉ chạy **local**.

## Kiến trúc
- **4 service, database-per-service (PostgreSQL riêng từng service):**
  - `Identity` — tài khoản, role/phân quyền, đăng nhập (FR-01..05)
  - `Horse` — hồ sơ ngựa, giấy tờ (FR-06..08)
  - `Racing` — giải/lịch/cuộc đua, đăng ký, jockey & lời mời, trọng tài, kết quả, xếp hạng, thưởng (FR-09..32). *Hiện nằm ở thư mục `Services/Catalog`.*
  - `Prediction` — dự đoán của khán giả, thưởng (FR-33..36)
- **Kafka** cho integration events giữa các service.
- **KHÔNG có FK xuyên service** — tham chiếu chéo lưu bằng `Guid` (vd `owner_user_id`), đồng bộ qua Kafka.
- **API Gateway** đứng trước các service.
- **Frontend**: Node.js (`HRM_Assignment_FE`, repo/thư mục riêng — framework chưa chọn).

## Cấu trúc solution (`src/`)
- `BuildingBlocks/`
  - `HRM.Assignment.BuildingBlocks.Domain` — `Entity<TId>`, `AggregateRoot<TId>`, `Result`, `IDomainEvent`
  - `HRM.Assignment.BuildingBlocks.Contracts` — `ApiResponse`, `PagedResult`, `IntegrationEvent`
  - `HRM.Assignment.BuildingBlocks.EventBus` — `IEventBus`, `IIntegrationEventHandler`
- `Services/<Tên>/` mỗi service 4 project: `.API`, `.Application`, `.Domain`, `.Infrastructure`
- `ApiGateways/HRM.Assignment.ApiGateway`
- Solution: `HRM.Assignment.Microservices.slnx`
- **Root namespace: `HRM.Assignment.*`**

## Quy ước code
- **Strongly-typed IDs** (`Entity<TId>`); `AggregateRoot` phát domain event, commit xong mới dispatch.
- **CQRS** ở tầng Application; EF Core ở Infrastructure.
- Mapping DB: bảng `snake_case` số nhiều; PK `uuid`; enum lưu `smallint`; thời gian `timestamptz`; audit `created_at`/`updated_at`.
- **Soft delete bằng `is_active`** (không xóa cứng). Field cần duy nhất dùng **partial unique index** (vd `email WHERE is_active = true`) thay cho UNIQUE thuần.
- **Role bằng bitmask** `[Flags]` enum trên cột `users.roles` (KHÔNG dùng bảng `user_roles`): Admin=1, HorseOwner=2, Jockey=4, Spectator=8, RaceReferee=16.
- **Integration event**: đặt tên thì quá khứ (vd `UserRegisteredIntegrationEvent`), publish qua `IEventBus` (Kafka).

## Luật nghiệp vụ hiện tại (quan trọng)
- Tài khoản **tự đăng ký → Active ngay**. Admin **KHÔNG** duyệt việc tạo tài khoản; chỉ khóa/mở tài khoản (FR-04).
- Admin **chỉ duyệt việc đăng ký tham gia cuộc đua** (`race_entries`), không duyệt tài khoản, không duyệt hồ sơ ngựa.
- Horse Owner: tạo ngựa → tạo `race_entry` → mời jockey (`jockey_invitations`) → Jockey nhận/từ chối → Owner xác nhận.
- **Không có duyệt hồ sơ ngựa** (đã bỏ bảng `horse_reviews`).
- Xóa ngựa = xóa mềm (`is_active=false`), cascade sang các bản ghi liên quan ở Racing qua Kafka (`HorseDeletedIntegrationEvent`).

## Build / chạy (cần .NET SDK trên máy)
```bash
dotnet restore HRM.Assignment.Microservices.slnx
dotnet build
# chạy 1 service
dotnet run --project Services/Identity/HRM.Assignment.Identity.API
# EF Core migration (ví dụ Identity)
dotnet ef migrations add Init \
  --project Services/Identity/HRM.Assignment.Identity.Infrastructure \
  --startup-project Services/Identity/HRM.Assignment.Identity.API
```

## Tài liệu thiết kế (nguồn sự thật cho schema)
- `../Documents/HRM_Database_Design_v3.docx` — ERD + đặc tả bảng/cột/enum + Kafka events.
- `../Documents/HRM_ERD.drawio` — sơ đồ ERD (crow's foot), 4 trang theo 4 service.

## Lưu ý
- Khi đổi schema, cập nhật **đồng thời** code (EF config) và tài liệu thiết kế ở trên.
- Tầng Domain/Application không phụ thuộc Infrastructure (giữ đúng Clean Architecture).
