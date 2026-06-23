# Assignment — Microservices (.NET 8)

Backend dựng theo kiến trúc **microservices**, mỗi service tự áp dụng **Clean Architecture**
(Domain → Application → Infrastructure → API). Code dùng chung nằm ở `BuildingBlocks`,
một `ApiGateway` đứng trước định tuyến request tới từng service.

## Cấu trúc thư mục

```
src/
├── Assignment.Microservices.slnx     # Solution
├── Directory.Build.props             # TargetFramework + setting chung cho mọi project
│
├── BuildingBlocks/                   # Thư viện dùng chung giữa các service
│   ├── Assignment.BuildingBlocks.Domain/       # Entity, AggregateRoot, IDomainEvent, Result, Error
│   ├── Assignment.BuildingBlocks.Contracts/    # PagedResult, ApiResponse, IntegrationEvent
│   └── Assignment.BuildingBlocks.EventBus/     # IEventBus, IIntegrationEventHandler (abstraction message bus)
│
├── ApiGateways/
│   └── Assignment.ApiGateway/        # Reverse proxy (YARP) — định tuyến /api/{service}/...
│
└── Services/                         # Mỗi service = 1 bounded context, 4 layer
    ├── Identity/
    │   ├── Assignment.Identity.Domain/          # Entities, Enums, Events, Common
    │   ├── Assignment.Identity.Application/     # Features (feature-sliced), Mappings, Common, DependencyInjection
    │   ├── Assignment.Identity.Infrastructure/  # Persistence (DbContext, Repositories, Migrations, Seeding), ExternalServices
    │   └── Assignment.Identity.API/             # Controllers, Middleware, Program.cs
    ├── Horse/                                   # ... cùng cấu trúc 4 layer (FR-06..08)
    └── Racing/                                  # ... cùng cấu trúc 4 layer (FR-09..32, scaffold)
```

### Luật phụ thuộc (dependency rule) trong mỗi service
```
API ──> Application ──> Domain
 │           │
 └──> Infrastructure ──┘        (Infrastructure tham chiếu Application + EventBus)
```
Domain không phụ thuộc gì ngoài `BuildingBlocks.Domain`. Mọi mũi tên hướng vào trong.

## Cổng (port) mặc định
| Thành phần          | HTTP | HTTPS |
|---------------------|------|-------|
| ApiGateway          | 5000 | 7000  |
| Identity.API        | 5001 | 7001  |
| Racing.API          | 5002 | 7002  |
| Horse.API           | 5003 | 7003  |

Healthcheck: `GET /api/identity/health`, `GET /api/horse/health`, `GET /api/racing/health`.

## Chạy thử
```bash
docker compose up -d                                                 # Postgres + RabbitMQ
dotnet build HRM.Assignment.Microservices.slnx
dotnet run --project Services/Identity/HRM.Assignment.Identity.API    # :5001
dotnet run --project Services/Horse/HRM.Assignment.Horse.API          # :5003
dotnet run --project Services/Racing/HRM.Assignment.Racing.API        # :5002
dotnet run --project ApiGateways/HRM.Assignment.ApiGateway            # :5000 (gom các service)
```
> Hướng dẫn chạy đầy đủ (cấu hình appsettings, frontend, tài khoản admin): xem [`../README.md`](../README.md).

## Thêm một service mới (vd: Ordering)
1. Copy thư mục `Services/Identity` thành `Services/Ordering`.
2. Đổi tên 4 project + namespace `Identity` → `Ordering`.
3. Thêm 4 project vào `Assignment.Microservices.slnx`.
4. Khai báo route mới trong `ApiGateway/appsettings.json`.

## Việc cần làm tiếp
- **Gateway**: `dotnet add package Yarp.ReverseProxy`, bật phần code/config đã comment.
- **Message bus (RabbitMQ)**: hiện `IEventBus` mới có `LoggingEventBus` (chỉ ghi log, CHƯA publish thật). Cần hiện thực bằng **RabbitMQ** qua **MassTransit** (`MassTransit.RabbitMQ`) — broker đã chọn (xem ADR-0005, đổi từ Kafka để giảm workload).
- **Racing service**: mới ở mức scaffold; cần build domain/CQRS/EF như Identity & Horse, và subscribe các event `HorseRegistered`/`HorseDeleted`, `UserRegistered`…

> Identity & Horse đã hiện thực đầy đủ (EF Core + Npgsql, MediatR + FluentValidation, JWT).
