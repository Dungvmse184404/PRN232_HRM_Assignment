# HRM Assignment - Backend

Hệ thống quản lý (đăng ký, tổ chức) đua ngựa. Backend .NET 8, microservices, Clean Architecture + DDD, chạy local.

> Thiết kế CSDL: [`docs/HRM_Database_Design_v3.docx`](./docs/HRM_Database_Design_v3.docx), [`docs/erd/HRM_ERD.drawio`](./docs/erd/HRM_ERD.drawio) và bản tóm tắt text [`docs/erd/erd-summary.md`](./docs/erd/erd-summary.md).
> Quyết định kiến trúc: [`docs/adr/`](./docs/adr).

## Repositories
- Backend: https://github.com/Dungvmse184404/PRN232_HRM_Assignment.git
- Frontend: https://github.com/Dungvmse184404/PRN232_HRM_Assignment_FE.git

## Yêu cầu môi trường
- .NET 8 SDK
- PostgreSQL (mỗi service 1 database riêng)
- RabbitMQ (message broker **bất đồng bộ** giữa các service, dùng qua MassTransit)
- gRPC (gọi **đồng bộ, chỉ đọc** giữa các service - không cần cài thêm gì, chạy trên cổng riêng của chính service phục vụ; xem ADR-0006)
- Docker / Docker Compose (khuyến nghị để chạy Postgres + RabbitMQ local)

## Cấu trúc
```
src/
├─ BuildingBlocks/      # Domain base, Contracts, EventBus (dùng chung)
├─ Services/
│  ├─ Identity/         # Tài khoản, role, đăng nhập (FR-01..05) - đầy đủ (API+CQRS)
│  ├─ Horse/            # Hồ sơ ngựa, giấy tờ (FR-06..08) - đầy đủ (API+CQRS)
│  ├─ Racing/           # Giải/cuộc đua/jockey/trọng tài/kết quả/thưởng (FR-09..32) - đầy đủ (API+CQRS)
│  └─ Prediction/       # Dự đoán của khán giả, thưởng (FR-33..36) - đầy đủ (API+CQRS)
├─ ApiGateways/         # Cổng API (YARP)
└─ HRM.Assignment.Microservices.slnx
```
Mỗi service gồm 4 project: `.API`, `.Application`, `.Domain`, `.Infrastructure`. Root namespace: `HRM.Assignment.*`.

> Ghi chú: cả 4 service đều có đầy đủ API + CQRS (MediatR Command/Query handler). Đang refactor tiếp phần
> enrich dữ liệu chéo service qua gRPC Query (ADR-0006) - Racing → Horse/Identity đã có pilot ở
> `GetHorseScheduleQuery` (trả thêm `horseName`/`ownerFullName`), các handler còn lại của Racing và
> toàn bộ Prediction chưa làm.

## Cổng (port) các thành phần
| Thành phần     | HTTP | HTTPS | gRPC | Health                             |
| -------------- | ---- | ----- | ---- | ---------------------------------- |
| API Gateway    | 5000 | 7000  | -    | `GET http://localhost:5000/health` |
| Identity.API   | 5001 | 7001  | 6001 | `GET /api/identity/health`         |
| Racing.API     | 5002 | 7002  | -    | `GET /api/racing/health`           |
| Horse.API      | 5003 | 7003  | 6003 | `GET /api/horse/health`            |
| Prediction.API | 5004 | 7004  | -    | `GET /api/prediction/health`       |
| Frontend       | 5174 | -     | -    | http://localhost:5174              |

Cổng gRPC (6001/6003) là endpoint HTTP/2 riêng, tách khỏi cổng REST - nơi Identity và Horse
expose gRPC Query cho service khác đọc (`UserLookup`, `HorseLookup`; xem ADR-0006). Racing gọi
CẢ HAI cổng này (client, chưa tự expose gRPC server của mình vì chưa service nào cần đọc dữ liệu
của nó). Client bên ngoài (Postman, frontend) không cần quan tâm cổng này - chỉ service gọi lẫn
nhau qua đó.

Gateway (YARP) gom mọi service về **một origin `http://localhost:5000`**, route theo prefix
`/api/identity`, `/api/horse`, `/api/racing` sang đúng service.

## Chạy hệ thống (local)

### 1. Hạ tầng - Postgres + RabbitMQ
```bash
cd src
docker compose up -d           # postgres:16 (5432) + rabbitmq:3-management (5672, UI 15672)
docker compose ps              # xem trạng thái container
```

**RabbitMQ Management UI:** http://localhost:15672 - đăng nhập **guest / guest** (xem exchange/queue, message, consumer). App kết nối AMQP qua `amqp://guest:guest@localhost:5672`.

> Không có Docker? Dùng PostgreSQL cài sẵn trên máy và sửa `ConnectionStrings:Default`
> trong `appsettings.json` của từng service (xem bước 2).

### 2. Cấu hình (mỗi service lần đầu)
`appsettings.json` **không commit** (gitignore). Mỗi service có file mẫu `appsettings.json.example` -
copy thành `appsettings.json` rồi chỉnh nếu cần:
```bash
# ví dụ cho Identity (làm tương tự cho Horse, Racing, ApiGateway)
cp Services/Identity/HRM.Assignment.Identity.API/appsettings.json.example \
   Services/Identity/HRM.Assignment.Identity.API/appsettings.json
```
- Mặc định file mẫu trỏ tới Postgres của Docker (`assignment/assignment`).
- Dùng Postgres native → đổi `Username/Password/Database` trong `appsettings.json`.
- **Jwt** của Identity và Horse/Racing phải **giống nhau** (Issuer/Audience/SecretKey) để token dùng chung.
- DB tự tạo + migration tự áp khi service khởi động (không cần `dotnet ef database update`).

#### Cấu hình RabbitMQ (message broker)
**UI (web):** http://localhost:15672/ 
**Cridential:** username: guest / password: guest
**Vị trí:** thêm section `"RabbitMq"` vào `appsettings.json` **và** `appsettings.json.example` của mỗi service dùng bus
(Identity, Horse; sau này Racing, Prediction), đặt ngang hàng với `ConnectionStrings` và `Jwt`.

Ví dụ `Services/Identity/HRM.Assignment.Identity.API/appsettings.json` (chú thích từng mục):
```jsonc
"RabbitMq": {
  "Host": "localhost",   // địa chỉ broker. Docker chạy local -> "localhost". Nếu app chạy trong cùng docker compose -> "rabbitmq" (tên service trong compose)
  "VirtualHost": "/",    // vhost: "phòng" cô lập riêng exchange/queue/quyền trong cùng 1 broker. Mặc định "/" (vhost gốc)
  "Username": "guest",   // tài khoản đăng nhập broker. Image rabbitmq:3-management mặc định là guest
  "Password": "guest"    // mật khẩu broker. guest/guest CHỈ kết nối được từ localhost; deploy thật phải đổi
}
```
> `//` trong appsettings: provider JSON của .NET có chấp nhận, nhưng nên giữ file sạch (không comment). Bản dán thực tế:
```json
"RabbitMq": { "Host": "localhost", "VirtualHost": "/", "Username": "guest", "Password": "guest" }
```
- Giá trị khớp `docker-compose.yml` (rabbitmq:3-management, guest/guest, cổng 5672).
- Ánh xạ vào class `RabbitMqOptions` (trong `BuildingBlocks.EventBus`); tên section phải trùng `SectionName = "RabbitMq"`.
- Deploy thật: override bằng biến môi trường `RabbitMq__Password=...` (dùng `__` cho cấp lồng), **không** commit mật khẩu thật.

#### Cấu hình gRPC (gọi đồng bộ, chỉ đọc)
Không cần cài broker/hạ tầng gì thêm - gRPC chạy ngay trên chính service phục vụ (Identity,
Horse), chỉ thêm 1 cổng HTTP/2 riêng cho mỗi service đó. Racing chỉ đóng vai **client** (gọi
sang Identity :6001 và Horse :6003), không cần mở cổng gRPC riêng cho chính nó. Đã có sẵn trong
`appsettings.json.example` của từng service:

```jsonc
// Identity.API - mở thêm cổng gRPC 6001, và biết địa chỉ gRPC của Horse để gọi HorseLookup
"Kestrel": {
  "Endpoints": {
    "Http":  { "Url": "http://localhost:5001",  "Protocols": "Http1" },
    "Https": { "Url": "https://localhost:7001", "Protocols": "Http1" },
    "Grpc":  { "Url": "http://localhost:6001",  "Protocols": "Http2" }
  }
},
"Grpc": { "HorseLookupUrl": "http://localhost:6003" }
```
```jsonc
// Horse.API - mở thêm cổng gRPC 6003, và biết địa chỉ gRPC của Identity để gọi UserLookup
"Kestrel": {
  "Endpoints": {
    "Http":  { "Url": "http://localhost:5003",  "Protocols": "Http1" },
    "Https": { "Url": "https://localhost:7003", "Protocols": "Http1" },
    "Grpc":  { "Url": "http://localhost:6003",  "Protocols": "Http2" }
  }
},
"Grpc": { "IdentityUserLookupUrl": "http://localhost:6001" }
```
```jsonc
// Racing.API - chỉ đóng vai client, không mở cổng gRPC riêng, biết địa chỉ Horse + Identity
"Grpc": {
  "HorseLookupUrl": "http://localhost:6003",
  "IdentityUserLookupUrl": "http://localhost:6001"
}
```
- Chạy đúng cả 3 service (Identity + Horse + Racing) thì tính năng dùng gRPC mới đủ dữ liệu:
  `GET /api/horse/horses` trả thêm `ownerEmail`/`ownerFullName`; `GET /api/identity/users/{id}`
  trả thêm `horseCount`; `DELETE /api/identity/users/{id}` sẽ từ chối nếu tài khoản còn ngựa
  active; `GET /api/racing/entries` trả thêm `horseName`/`ownerEmail`/`ownerFullName` (pilot,
  dùng ở màn "Duyệt đăng ký tham gia" của FE). Nếu thiếu 1 service, các field/guard tương ứng
  tự bỏ qua (fail-safe, xem ADR-0006) chứ không làm sập service đang chạy.
- Contract: `.proto` ở `src/BuildingBlocks/HRM.Assignment.BuildingBlocks.Contracts/Grpc/`.
- Còn lại của việc migrate sang gRPC + CQRS: các handler khác của Racing (`jockey_invitations`,
  `referee_assignments`, `violations`, `race_results`, `race_reports`, `prizes`,
  `tournament_standings`) và toàn bộ Prediction chưa enrich - xem ghi chú "Pilot" trong ADR-0006.

### 3. Build
```bash
cd src
dotnet build HRM.Assignment.Microservices.slnx
```

### 4. Chạy các service (mỗi lệnh một terminal)
```bash
cd src
dotnet run --project Services/Identity/HRM.Assignment.Identity.API     # :5001
dotnet run --project Services/Horse/HRM.Assignment.Horse.API           # :5003
dotnet run --project Services/Racing/HRM.Assignment.Racing.API         # :5002
dotnet run --project Services/Prediction/HRM.Assignment.Prediction.API # :5004
dotnet run --project ApiGateways/HRM.Assignment.ApiGateway             # :5000  (cần các service trên đã chạy)
```
> Có thể bỏ qua Gateway khi chỉ test bằng frontend (FE proxy thẳng tới từng service qua Vite).
> Tài khoản admin seed sẵn: **`admin@hrm.local` / `Admin@123`**.

### 5. Frontend
```bash
cd ../HRM_Assignment_FE   # (repo/thư mục FE riêng)
npm install
npm run dev               # http://localhost:5174
```

### Kiểm tra nhanh
```bash
curl http://localhost:5000/health                 # gateway
curl http://localhost:5000/api/identity/health    # qua gateway -> Identity
curl http://localhost:5000/api/horse/health       # qua gateway -> Horse
curl http://localhost:5000/api/racing/health      # qua gateway -> Racing
curl http://localhost:5004/api/prediction/health  # Prediction CHƯA có route ở gateway, gọi thẳng cổng 5004
```
> Gateway (`ApiGateways/HRM.Assignment.ApiGateway/appsettings.json`) hiện thiếu cluster/route cho
> Prediction - cần thêm nếu muốn FE/Postman gọi Prediction qua origin `:5000` như 3 service kia.

### Dừng hệ thống
```bash
# Service .NET: nhấn Ctrl+C ở từng terminal đang dotnet run

cd src
docker compose stop            # dừng Postgres + RabbitMQ (giữ container, bật lại nhanh)
docker compose down            # dừng + xóa container (data vẫn còn trong volume)
docker compose down -v         # dừng + xóa container + XÓA volume (mất sạch data DB/queue)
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
- Database-per-service; **không FK xuyên service**, tham chiếu chéo bằng `Guid`. Đồng bộ dữ liệu
  (bất đồng bộ) qua RabbitMQ; tra cứu/kiểm tra tức thời (đồng bộ) qua gRPC - xem ADR-0006.
- Soft delete bằng `is_active`; role bằng bitmask `[Flags]` trên `users.roles`.
- Tài khoản tự đăng ký (Active ngay); Admin chỉ duyệt **đăng ký tham gia cuộc đua**.

Xem chi tiết quy ước & luật nghiệp vụ trong [`CLAUDE.md`](./CLAUDE.md).
