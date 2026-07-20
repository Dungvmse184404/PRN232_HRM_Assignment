# Architecture Decision Records (ADR)

Mỗi file ghi lại **một quyết định kiến trúc**: bối cảnh, quyết định, hệ quả. Mục đích: để sau này (và AI) hiểu *tại sao* làm vậy, tránh đảo ngược nhầm.

Quy ước: file đặt tên `NNNN-tieu-de.md`, status = Proposed / Accepted / Superseded.

## Danh sách
- [0001 — Microservices, database-per-service](./0001-microservices-db-per-service.md)
- [0002 — Gán role bằng bitmask](./0002-role-bitmask.md)
- [0003 — Không phê duyệt tài khoản](./0003-no-account-approval.md)
- [0004 — Soft delete bằng is_active](./0004-soft-delete-is-active.md)
- [0005 — RabbitMQ (MassTransit) thay cho Kafka](./0005-rabbitmq-thay-cho-kafka.md)
- [0006 — gRPC cho gọi đồng bộ giữa service (hybrid với RabbitMQ)](./0006-grpc-goi-dong-bo.md)
