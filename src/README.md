# HRM Assignment - Microservices (.NET 8)

Backend dựng theo kiến trúc **microservices**, mỗi service tự áp dụng **Clean Architecture**
(Domain → Application → Infrastructure → API). Code dùng chung nằm ở `BuildingBlocks`,
một `ApiGateway` đứng trước định tuyến request tới từng service.

## Cấu trúc thư mục

```
src/
├── HRM.Assignment.Microservices.slnx     # Solution
├── Directory.Build.props                 # TargetFramework + setting chung cho mọi project
│
├── BuildingBlocks/                       # Thư viện dùng chung giữa các service
│   ├── HRM.Assignment.BuildingBlocks.Domain/       # Entity, AggregateRoot, IDomainEvent, Result, Error
│   ├── HRM.Assignment.BuildingBlocks.Contracts/    # PagedResult, ApiResponse, IntegrationEvent, RoleFlags, Grpc/*.proto
│   └── HRM.Assignment.BuildingBlocks.EventBus/     # IEventBus, IIntegrationEventHandler (abstraction message bus)
│
├── ApiGateways/
│   └── HRM.Assignment.ApiGateway/        # Reverse proxy (YARP) - định tuyến /api/{service}/...
│
└── Services/                             # Mỗi service = 1 bounded context, 4 layer
    ├── Identity/
    │   ├── HRM.Assignment.Identity.Domain/          # Entities, Enums, Events, Common
    │   ├── HRM.Assignment.Identity.Application/     # Features (feature-sliced), Mappings, Common, DependencyInjection
    │   ├── HRM.Assignment.Identity.Infrastructure/  # Persistence (DbContext, Repositories, Migrations, Seeding), Grpc
    │   └── HRM.Assignment.Identity.API/             # Controllers, Middleware, Grpc (server), Program.cs
    ├── Horse/                                       # ... cùng cấu trúc 4 layer (FR-06..08)
    ├── Racing/                                      # ... cùng cấu trúc 4 layer (FR-09..32)
    └── Prediction/                                  # ... cùng cấu trúc 4 layer (FR-33..36)
```

### Luật phụ thuộc (dependency rule) trong mỗi service
```
API ──> Application ──> Domain
 │           │
 └──> Infrastructure ──┘        (Infrastructure tham chiếu Application + EventBus)
```
Domain không phụ thuộc gì ngoài `BuildingBlocks.Domain`. Mọi mũi tên hướng vào trong.

## Cổng (port) mặc định
| Thành phần          | HTTP | HTTPS | gRPC | gRPC dùng để làm gì                              |
|---------------------|------|-------|------|---------------------------------------------------|
| ApiGateway          | 5000 | 7000  | -    | -                                                   |
| Identity.API        | 5001 | 7001  | 6001 | server `UserLookup` (Horse, Racing gọi vào)         |
| Racing.API          | 5002 | 7002  | -    | client (gọi `UserLookup` + `HorseLookup`), chưa serve |
| Horse.API           | 5003 | 7003  | 6003 | server `HorseLookup` (Identity, Racing gọi vào)     |
| Prediction.API      | 5004 | 7004  | -    | chưa có                                             |

Cổng gRPC (6001/6003) = nơi Identity/Horse expose gRPC Query cho service khác đọc dữ liệu
đồng bộ (`UserLookup`/`HorseLookup`), tách khỏi REST. Racing hiện chỉ đóng vai **client** gọi
2 cổng này (pilot enrich `race_entries`), chưa tự expose gRPC server. Chi tiết: ADR-0006.

Healthcheck: `GET /api/identity/health`, `GET /api/horse/health`, `GET /api/racing/health`,
`GET /api/prediction/health` (Prediction chưa có route ở Gateway - gọi thẳng `:5004`).

## Chạy thử
```bash
docker compose up -d                                                    # Postgres + RabbitMQ
dotnet build HRM.Assignment.Microservices.slnx
dotnet run --project Services/Identity/HRM.Assignment.Identity.API      # :5001
dotnet run --project Services/Horse/HRM.Assignment.Horse.API            # :5003
dotnet run --project Services/Racing/HRM.Assignment.Racing.API          # :5002
dotnet run --project Services/Prediction/HRM.Assignment.Prediction.API  # :5004
dotnet run --project ApiGateways/HRM.Assignment.ApiGateway              # :5000 (gom các service)
```
> Hướng dẫn chạy đầy đủ (cấu hình appsettings, frontend, tài khoản admin): xem [`../README.md`](../README.md).

## Thêm một service mới (vd: Ordering)
1. Copy thư mục `Services/Identity` thành `Services/Ordering`.
2. Đổi tên 4 project + namespace `Identity` → `Ordering`.
3. Thêm 4 project vào `HRM.Assignment.Microservices.slnx`.
4. Khai báo route mới trong `ApiGateway/appsettings.json`.

## Việc cần làm tiếp
- **Gateway**: thiếu route/cluster cho Prediction trong `ApiGateways/HRM.Assignment.ApiGateway/appsettings.json` (chỉ có identity/horse/racing) - cần thêm để FE/Postman gọi Prediction qua origin `:5000` như 3 service kia.
- **Message bus (RabbitMQ)**: publish thật qua **MassTransit** (`MassTransitEventBus`), cả 4 service đều dùng (ADR-0005). Đang mở rộng thêm mục đích notification cho user (chưa làm - xem ADR-0005).
- **gRPC Query** (ADR-0006, "gRPC + CQRS nhẹ"): Identity ↔ Horse có đủ 2 chiều (`UserLookup`, `HorseLookup`). Racing đã pilot gọi cả 2 (enrich `GetHorseScheduleQuery` - `race_entries` trả thêm `horseName`/`ownerFullName`). Còn thiếu: các handler khác của Racing (`jockey_invitations`, `referee_assignments`, `violations`, `race_results`, `race_reports`, `prizes`, `tournament_standings`) và toàn bộ Prediction (`predicted_winner_horse_id`, `spectator_user_id`) chưa enrich - áp dụng cùng khuôn mẫu 2 port đã có sẵn ở Racing (`IHorseLookupClient`, `IUserLookupClient`).
- **Notification**: chưa có bảng `notifications` hay consumer nào gửi thông báo (vd thưởng dự đoán) - thiết kế ở ADR-0005, chưa code.

> Cả 4 service (Identity, Horse, Racing, Prediction) đã hiện thực đầy đủ EF Core + Npgsql,
> MediatR (CQRS) + FluentValidation; JWT dùng chung 1 secret validate độc lập ở từng service.
