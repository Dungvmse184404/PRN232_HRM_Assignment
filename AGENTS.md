# CLAUDE.md

Hướng dẫn cho Claude Code khi làm việc trong repo này.

## Dự án
**HRM - Horse Racing Management**: hệ thống quản lý (đăng ký, tổ chức) đua ngựa.
Backend: **.NET 8**, **microservices**, **Clean Architecture + DDD**. Chỉ chạy **local**.

## Repositories
- Backend: https://github.com/Dungvmse184404/PRN232_HRM_Assignment.git
- Frontend: https://github.com/Dungvmse184404/PRN232_HRM_Assignment_FE.git

## Kiến trúc
- **4 service, database-per-service (PostgreSQL riêng từng service):**
  - `Identity` - tài khoản, role/phân quyền, đăng nhập (FR-01..05)
  - `Horse` - hồ sơ ngựa, giấy tờ (FR-06..08)
  - `Racing` - giải/lịch/cuộc đua, đăng ký, jockey & lời mời, trọng tài, kết quả, xếp hạng, thưởng (FR-09..32). *Nằm ở thư mục `Services/Racing` (đã đổi tên từ `Catalog`).*
  - `Prediction` - dự đoán của khán giả, thưởng (FR-33..36)
- **Giao tiếp giữa service: hybrid, 2 kênh** (ADR-0006, "gRPC + CQRS nhẹ"):
  - **RabbitMQ** (qua **MassTransit**) - bất đồng bộ, publish/subscribe `IntegrationEvent` (fire-and-forget, eventual consistency). Kênh chính, dùng khi caller không cần chờ kết quả ngay. Cũng dùng cho notification tới user (ADR-0005, đang làm).
  - **gRPC Query** - đồng bộ, chỉ đọc (không có gRPC Command xuyên service - đổi state ở service khác phải qua RabbitMQ hoặc REST/Gateway). Dùng khi cần enrich dữ liệu chéo service ngay trong luồng đọc (vd hiện tên ngựa/tên chủ thay vì Guid trần). Mỗi bên expose 1 `<X>Lookup` gRPC service cho phần đọc, port riêng tách khỏi REST. Hiện có:
    - `UserLookup` (server: Identity :6001) - gọi bởi Horse, Racing.
    - `HorseLookup` (server: Horse :6003) - gọi bởi Identity (`CountActiveHorsesByOwner`), Racing (`GetHorsesByIds`).
    - Contract (`.proto`) đặt ở `BuildingBlocks.Contracts/Grpc/`, `GrpcServices="Both"` (sinh cả client lẫn server stub).
    - Racing/Prediction chưa expose gRPC server của riêng mình (chưa có service khác cần đọc dữ liệu của chúng) - chỉ đóng vai client hiện tại.
  - Đây KHÔNG phải mô hình gọi trực tiếp REST/HttpClient giữa các service - REST chỉ dùng cho client-facing (qua Gateway).
- **KHÔNG có FK xuyên service** - tham chiếu chéo lưu bằng `Guid` (vd `owner_user_id`); đồng bộ dữ liệu qua RabbitMQ (event), tra cứu/validate tức thời qua gRPC.
- **API Gateway** đứng trước các service.
- **Frontend**: React 18 + Vite + TypeScript + Tailwind v4 + React Router (`HRM_Assignment_FE`, repo/thư mục riêng - xem `HRM_Assignment_FE/README.md`).

## Cấu trúc solution (`src/`)
- `BuildingBlocks/`
  - `HRM.Assignment.BuildingBlocks.Domain` - base entity dùng chung: `Entity<TId>` (identity equality), `AggregateRoot<TId>` (domain events), `AuditableAggregateRoot<TId>` (+ `CreatedAtUtc`/`UpdatedAtUtc`, `MarkUpdated()`), interface `IAuditableEntity` / `ISoftDeletable`; `Result`/`Error`, `IDomainEvent`
  - `HRM.Assignment.BuildingBlocks.Contracts` - `ApiResponse`, `PagedResult`, `IntegrationEvent`; `Grpc/Identity/*.proto`, `Grpc/Horse/*.proto` (contract gRPC, `GrpcServices="Both"` - cả server lẫn client codegen từ cùng file)
  - `HRM.Assignment.BuildingBlocks.EventBus` - `IEventBus`, `IIntegrationEventHandler`
- `Services/<Tên>/` mỗi service 4 project: `.API`, `.Application`, `.Domain`, `.Infrastructure`
- `ApiGateways/HRM.Assignment.ApiGateway`
- Solution: `HRM.Assignment.Microservices.slnx`
- **Root namespace: `HRM.Assignment.*`**

## Quy ước code
- **Strongly-typed IDs** (`Entity<TId>`, so sánh theo định danh). Aggregate kế thừa `AuditableAggregateRoot<TId>` (audit + domain event, commit xong mới dispatch); audit set tự động trong ctor + `MarkUpdated()`. Bảng có xóa mềm thì implement `ISoftDeletable`.
- **CQRS** ở tầng Application; EF Core ở Infrastructure.
- Mapping DB: bảng `snake_case` số nhiều; PK `uuid`; enum lưu `smallint`; thời gian `timestamptz`; audit `created_at`/`updated_at`.
- **Soft delete bằng `is_active`** (không xóa cứng). Field cần duy nhất dùng **partial unique index** (vd `email WHERE is_active = true`) thay cho UNIQUE thuần.
- **Role bằng bitmask** `[Flags]` enum trên cột `users.roles` (KHÔNG dùng bảng `user_roles`): Admin=1, HorseOwner=2, Jockey=4, Spectator=8, RaceReferee=16. Nguồn sự thật: `Identity.Domain.Users.Enums.Role`. Service khác nhận bitmask này qua integration event (`UserRegisteredIntegrationEvent.Roles`, `UserRoleAssignedIntegrationEvent.Roles`, kiểu `int`) - **không** hard-code số ma thuật (vd `roles & 4`), dùng `BuildingBlocks.Contracts.Common.RoleFlags` (mirror của enum trên, dùng chung cho mọi service consume event).
- **Integration event**: đặt tên thì quá khứ (vd `UserRegisteredIntegrationEvent`), publish qua `IEventBus` (RabbitMQ/MassTransit).
- **gRPC client**: định nghĩa interface phía Application (vd `IUserLookupClient`, gRPC-agnostic), implement ở Infrastructure (`Grpc/GrpcXxxClient.cs`) - giữ đúng dependency rule, Application không biết tới `Grpc.Net.Client`. Client luôn best-effort/fail theo hướng an toàn (không làm sập luồng chính nếu service kia down) - xem ADR-0006.

## Luật nghiệp vụ hiện tại (quan trọng)
- Tài khoản **tự đăng ký → Active ngay**. Admin **KHÔNG** duyệt việc tạo tài khoản; chỉ khóa/mở tài khoản (FR-04).
- Admin **chỉ duyệt việc đăng ký tham gia cuộc đua** (`race_entries`), không duyệt tài khoản, không duyệt hồ sơ ngựa.
- Horse Owner: tạo ngựa → tạo `race_entry` → mời jockey (`jockey_invitations`) → Jockey nhận/từ chối → Owner xác nhận.
- **Không có duyệt hồ sơ ngựa** (đã bỏ bảng `horse_reviews`).
- Xóa ngựa = xóa mềm (`is_active=false`), cascade sang các bản ghi liên quan ở Racing qua RabbitMQ (`HorseDeletedIntegrationEvent`).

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
- `docs/HRM_Database_Design_v3.docx` - ERD + đặc tả bảng/cột/enum + integration events (đã đổi Kafka → RabbitMQ, xem ADR-0005).
- `docs/erd/HRM_ERD.drawio` - sơ đồ ERD (crow's foot), 4 trang theo 4 service.
- `docs/erd/erd-summary.md` - tóm tắt text của file `.drawio` trên (sinh tự động bằng script parse XML, ~55 dòng thay vì 2622 dòng gốc) - đọc file này trước khi cần tra cứu nhanh bảng/cột/quan hệ, chỉ mở `.drawio` khi cần sửa sơ đồ.

## Lưu ý
- Khi đổi schema, cập nhật **đồng thời** code (EF config) và tài liệu thiết kế ở trên.
- Tầng Domain/Application không phụ thuộc Infrastructure (giữ đúng Clean Architecture).
