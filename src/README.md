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
    └── Catalog/                                 # ... cùng cấu trúc 4 layer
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
| Catalog.API         | 5002 | 7002  |

Healthcheck: `GET /api/identity/health`, `GET /api/catalog/health`.

## Chạy thử
```bash
dotnet build Assignment.Microservices.slnx
dotnet run --project Services/Identity/Assignment.Identity.API
dotnet run --project Services/Catalog/Assignment.Catalog.API
```

## Thêm một service mới (vd: Ordering)
1. Copy thư mục `Services/Identity` thành `Services/Ordering`.
2. Đổi tên 4 project + namespace `Identity` → `Ordering`.
3. Thêm 4 project vào `Assignment.Microservices.slnx`.
4. Khai báo route mới trong `ApiGateway/appsettings.json`.

## Việc cần làm tiếp (chưa cài để giữ scaffold không phụ thuộc package)
- **Gateway**: `dotnet add package Yarp.ReverseProxy`, bật phần code/config đã comment.
- **Persistence**: thêm EF Core (`Microsoft.EntityFrameworkCore` + provider, vd Npgsql) trong từng Infrastructure.
- **CQRS/Validation**: MediatR + FluentValidation trong từng Application.
- **Message bus**: MassTransit + RabbitMQ để hiện thực `IEventBus`.
