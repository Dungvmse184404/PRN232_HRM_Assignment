# 0005 — RabbitMQ (MassTransit) thay cho Kafka

**Status:** Accepted (thay cho lựa chọn Kafka ở bản thiết kế v3)

## Bối cảnh
Thiết kế ban đầu (`HRM_Database_Design_v3.docx`, ADR-0001) chọn **Apache Kafka** làm message broker cho integration events. Dự án chỉ chạy **local** cho mục đích học, quy mô nhỏ, không cần thông lượng/log-retention/partition của Kafka. Vận hành Kafka local (Zookeeper/KRaft, tạo topic, client `Confluent.Kafka` nhiều boilerplate) làm tăng workload không cần thiết.

## Quyết định
Dùng **RabbitMQ** làm broker, truy cập qua **MassTransit** (`MassTransit.RabbitMQ`).

- `IEventBus` (BuildingBlocks) hiện thực bằng một wrapper mỏng quanh MassTransit `IPublishEndpoint`.
- Subscriber dùng MassTransit `IConsumer<TEvent>` cho từng integration event.
- Chạy local bằng Docker: image `rabbitmq:3-management` (cổng 5672 + UI 15672).
- Hiện tại trong code `IEventBus` mới chỉ có `LoggingEventBus` (ghi log, chưa publish thật); sẽ thay bằng bản MassTransit/RabbitMQ khi cần đồng bộ thật (vd khi build Racing để consume `HorseRegistered`/`HorseDeleted`/`UserRegistered`).

## Hệ quả
- (+) Cài đặt & vận hành local đơn giản hơn; MassTransit lo retry/serialize/routing, ít boilerplate.
- (+) Có Management UI để quan sát queue/exchange khi debug.
- (−) Lệch với chữ "Kafka" trong bản `.docx` v3 (chưa cập nhật) — các tài liệu `.md` và ADR này là nguồn cập nhật hơn.
- (−) Không có log-retention/replay như Kafka (không cần ở quy mô này).

## Thay thế nếu cần
Quay lại Kafka (`Confluent.Kafka` hoặc MassTransit.Kafka rider) nếu sau này cần event streaming/replay hoặc yêu cầu môn học bắt buộc Kafka.
