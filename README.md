# HRM Assignment — Backend

Hệ thống quản lý (đăng ký, tổ chức) đua ngựa. Backend .NET 8, microservices, Clean Architecture + DDD, chạy local.

> Hướng dẫn chi tiết cho AI (Claude Code): xem [`CLAUDE.md`](./CLAUDE.md).
> Thiết kế CSDL: `docs/design/HRM_Database_Design_v3.docx` và `docs/design/HRM_ERD.drawio`.
> Quyết định kiến trúc: [`docs/adr/`](./docs/adr).

## Repositories
- Backend: https://github.com/Dungvmse184404/PRN232_HRM_Assignment.git
- Frontend: https://github.com/Dungvmse184404/PRN232_HRM_Assignment_FE.git

## Yêu cầu môi trường
- .NET 8 SDK
- PostgreSQL (mỗi service 1 database riêng)
- RabbitMQ (message broker giữa các service, dùng qua MassTransit)
- Docker / Docker Compose (khuyến nghị để chạy Postgres + RabbitMQ local)

## Cấu trúc
```
src/
├─ BuildingBlocks/      # Domain base, Contracts, EventBus (dùng chung)
├─ Services/
│  ├─ Identity/         # Tài khoản, role, đăng nhập (FR-01..05) — đã hiện thực
│  ├─ Horse/            # Hồ sơ ngựa, giấy tờ (FR-06..08) — đã hiện thực
│  └─ Racing/           # Giải/cuộc đua/đăng ký/kết quả/thưởng (FR-09..32) — scaffold
├─ ApiGateways/         # Cổng API
└─ HRM.Assignment.Microservices.slnx
```
Mỗi service gồm 4 project: `.API`, `.Application`, `.Domain`, `.Infrastructure`. Root namespace: `HRM.Assignment.*`.

> Ghi chú: `Identity` và `Horse` đã hiện thực đầy đủ; `Racing` mới ở mức scaffold (vừa đổi tên từ `Catalog` cho khớp thiết kế); `Prediction` chưa scaffold.

## Build & chạy
```bash
cd src
dotnet restore HRM.Assignment.Microservices.slnx
dotnet build

# Chạy một service
dotnet run --project Services/Identity/HRM.Assignment.Identity.API
```

## EF Core migration (ví dụ Identity)
```bash
dotnet ef migrations add Init \
  --project Services/Identity/HRM.Assignment.Identity.Infrastructure \
  --startup-project Services/Identity/HRM.Assignment.Identity.API

dotnet ef database update \
  --project Services/Identity/HRM.Assignment.Identity.Infrastructure \
  --startup-project Services/Identity/HRM.Assignment.Identity.API
```

## Nguyên tắc cốt lõi
- Database-per-service; **không FK xuyên service**, tham chiếu chéo bằng `Guid`, đồng bộ qua RabbitMQ.
- Soft delete bằng `is_active`; role bằng bitmask `[Flags]` trên `users.roles`.
- Tài khoản tự đăng ký (Active ngay); Admin chỉ duyệt **đăng ký tham gia cuộc đua**.

Xem chi tiết quy ước & luật nghiệp vụ trong [`CLAUDE.md`](./CLAUDE.md).
