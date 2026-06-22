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
- Apache Kafka (message broker giữa các service)
- Docker / Docker Compose (khuyến nghị để chạy Postgres + Kafka local)

## Cấu trúc
```
src/
├─ BuildingBlocks/      # Domain base, Contracts, EventBus (dùng chung)
├─ Services/
│  ├─ Identity/         # Tài khoản, role, đăng nhập (FR-01..05)
│  └─ Catalog/          # = Racing core: giải/cuộc đua/đăng ký/kết quả (FR-09..32)
├─ ApiGateways/         # Cổng API
└─ HRM.Assignment.Microservices.slnx
```
Mỗi service gồm 4 project: `.API`, `.Application`, `.Domain`, `.Infrastructure`. Root namespace: `HRM.Assignment.*`.

> Ghi chú: các service Horse và Prediction trong thiết kế chưa scaffold; `Catalog` đang đóng vai Racing core.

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
- Database-per-service; **không FK xuyên service**, tham chiếu chéo bằng `Guid`, đồng bộ qua Kafka.
- Soft delete bằng `is_active`; role bằng bitmask `[Flags]` trên `users.roles`.
- Tài khoản tự đăng ký (Active ngay); Admin chỉ duyệt **đăng ký tham gia cuộc đua**.

Xem chi tiết quy ước & luật nghiệp vụ trong [`CLAUDE.md`](./CLAUDE.md).
