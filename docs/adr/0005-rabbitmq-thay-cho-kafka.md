# 0005 - RabbitMQ (MassTransit) thay cho Kafka

**Status:** Accepted (revised - mở rộng sang notification)

## Bối cảnh
Yêu cầu môn học dùng message broker cho giao tiếp bất đồng bộ giữa các service. Kafka nặng, cần Zookeeper/nhiều broker, quá mức cần cho quy mô đồ án (4 service, chạy local). Ngoài ra, khi rà lại theo `raw_requirement.txt`, Spectator có yêu cầu "Nhận thông báo thưởng dự đoán kết quả" - hiện chưa có cơ chế thông báo nào (không bảng `notifications`, không consumer nào bắn thông báo khi `prediction_rewards` được tạo).

## Quyết định
Dùng **RabbitMQ qua MassTransit** cho hai mục đích, cùng một hạ tầng:

1. **Integration events giữa service** (đã có từ trước): đồng bộ dữ liệu qua ranh giới database-per-service, ví dụ `UserRegisteredIntegrationEvent`, `UserRoleAssignedIntegrationEvent`, `RaceResultPublishedIntegrationEvent`.
2. **Notification cho user** (mới, đang làm): khi có sự kiện cần báo cho user (thưởng dự đoán, lời mời jockey, kết quả cuộc đua công bố...), publish một event notification lên RabbitMQ; Identity (hoặc một service Notification riêng nếu tách ra sau) consume rồi ghi vào bảng `notifications` để FE poll/hiển thị. Chưa cần realtime push (SignalR/WebSocket) ở giai đoạn này - poll là đủ cho quy mô đồ án.

Không dùng gRPC cho notification: notification vốn one-way, không cần phản hồi đồng bộ, và người nhận có thể offline - phù hợp với message queue hơn là request/response.

## Hệ quả
- (+) Một hạ tầng broker duy nhất cho cả đồng bộ dữ liệu lẫn thông báo, không phải học/verify thêm công nghệ mới.
- (+) Giải quyết gap "Nhận thông báo thưởng dự đoán" đã phát hiện khi review ERD so với raw requirement.
- (−) Notification qua poll chưa realtime; nếu cần realtime thật (đẩy ngay khi có thưởng) sẽ cần thêm SignalR ở bước sau - không nằm trong phạm vi quyết định này.
- Việc dùng gRPC hay RabbitMQ cho một tương tác cụ thể: xem ADR-0006 (gRPC dùng cho đọc dữ liệu đồng bộ, RabbitMQ dùng cho sự kiện/thông báo bất đồng bộ).
