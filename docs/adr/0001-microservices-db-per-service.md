# 0001 - Microservices, database-per-service

**Status:** Accepted

## Bối cảnh
Hệ thống có nhiều miền nghiệp vụ tách biệt (tài khoản, ngựa, thi đấu, dự đoán). Yêu cầu môn học dùng microservices + message broker.

## Quyết định
Chia thành 4 service: Identity, Horse, Racing, Prediction. **Mỗi service sở hữu một database PostgreSQL riêng** (database-per-service). Không truy cập DB của service khác.

- Tham chiếu chéo service chỉ lưu bằng `Guid` (vd `owner_user_id`), **KHÔNG đặt FOREIGN KEY** xuyên service.
- Đồng bộ dữ liệu cần dùng chung qua **integration events** trên message broker (**RabbitMQ** - xem ADR-0005).

## Hệ quả
- (+) Mỗi service triển khai/triển khai schema độc lập, ranh giới rõ.
- (−) Không join xuyên service; phải đồng bộ qua event và chấp nhận eventual consistency.
- (−) Một số dữ liệu bị nhân bản (vd tên jockey cache ở Racing).
