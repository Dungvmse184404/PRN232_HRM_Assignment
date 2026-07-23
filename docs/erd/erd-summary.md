# HRM ERD - tóm tắt (nguồn: HRM_ERD.drawio)

Sinh tự động từ `HRM_ERD.drawio` bằng script parse XML (giữ nguyên tên bảng/cột/PK-FK/quan hệ, bỏ style & geometry). File gốc 2622 dòng XML, bản này ~55 dòng - dùng file này để tham chiếu nhanh, sửa `.drawio` bằng draw.io rồi generate lại nếu ERD đổi.

## Identity

- **users**: PK id : uuid, email : varchar (partial unique WHERE is_active), password_hash : varchar, full_name : varchar, phone : varchar, roles : int  (bitmask [Flags]), status : smallint  (Active/Locked), is_active : bool  (soft delete), created_at : timestamptz, updated_at : timestamptz
- **roles  (optional)**: PK id : smallint  (1,2,4,8,16), name : varchar, description : varchar
- **permissions  (optional)**: PK id : smallint, code : varchar, description : varchar
- **role_permissions  (optional)**: FK role_id : smallint -> roles.id, FK permission_id : smallint -> permissions.id
- **refresh_tokens**: PK id : uuid, FK user_id : uuid -> users.id, token : varchar, expires_at : timestamptz, revoked_at : timestamptz, created_at : timestamptz

  Quan hệ trong service: users → refresh_tokens; roles (optional) → role_permissions (optional); permissions (optional) → role_permissions (optional)

## Horse

- **horses**: PK id : uuid, owner_user_id : uuid  (ref Identity), name : varchar, gender : smallint  (HorseGender), date_of_birth : date, breed : varchar, color : varchar, weight_kg : numeric, height_cm : numeric, status : smallint  (Active/Retired), is_active : bool  (soft delete, cascade), created_at : timestamptz, updated_at : timestamptz
- **horse_documents**: PK id : uuid, FK horse_id : uuid -> horses.id, doc_type : varchar, file_url : varchar, uploaded_at : timestamptz

  Quan hệ trong service: horses → horse_documents

## Racing

- **tournaments**: PK id : uuid, name : varchar, description : varchar, location : varchar, start_date : date, end_date : date  (>= start_date), status : smallint  (TournamentStatus), total_prize_pool : numeric, created_by : uuid  (ref Identity), created_at : timestamptz, updated_at : timestamptz
- **tracks**: PK id : uuid, name : varchar, length_m : int, surface_type : varchar, location : varchar
- **races**: PK id : uuid, FK tournament_id : uuid -> tournaments.id, FK track_id : uuid -> tracks.id, name : varchar, scheduled_start : timestamptz, scheduled_end : timestamptz, distance_m : int, max_horses : int, registration_deadline : timestamptz, status : smallint  (RaceStatus), created_at : timestamptz
- **race_rounds**: PK id : uuid, FK race_id : uuid -> races.id, round_number : int, name : varchar, scheduled_time : timestamptz, status : smallint  (RoundStatus)
- **jockeys**: PK id : uuid, user_id : uuid  (ref Identity), full_name : varchar, license_no : varchar, experience_years : int, weight_kg : numeric, status : smallint  (JockeyStatus), total_races : int, total_wins : int, created_at : timestamptz
- **race_entries**: PK id : uuid, FK race_id : uuid -> races.id, FK jockey_id : uuid -> jockeys.id, horse_id : uuid  (ref Horse), owner_user_id : uuid  (ref Identity), lane_no : int, status : smallint  (EntryStatus), registered_at : timestamptz, confirmed_at : timestamptz
- **jockey_invitations**: PK id : uuid, FK race_id : uuid -> races.id, horse_id : uuid  (ref Horse), owner_user_id : uuid  (ref Identity), FK jockey_id : uuid -> jockeys.id, status : smallint  (InvitationStatus), message : varchar, invited_at : timestamptz, responded_at : timestamptz
- **referee_assignments**: PK id : uuid, FK race_id : uuid -> races.id, referee_user_id : uuid  (ref Identity), assigned_by : uuid  (ref Identity), status : smallint  (AssignmentStatus), assigned_at : timestamptz
- **horse_inspections**: PK id : uuid, FK race_entry_id : uuid -> race_entries.id, referee_user_id : uuid  (ref Identity), result : smallint  (InspectionResult), note : varchar, inspected_at : timestamptz
- **violations**: PK id : uuid, FK race_id : uuid -> races.id, FK race_entry_id : uuid -> race_entries.id, FK jockey_id : uuid -> jockeys.id, type : varchar, severity : smallint  (ViolationSeverity), penalty : varchar, note : varchar, recorded_by : uuid  (ref Identity), recorded_at : timestamptz
- **race_results**: PK id : uuid, FK race_id : uuid -> races.id, FK race_entry_id : uuid -> race_entries.id, FK jockey_id : uuid -> jockeys.id, horse_id : uuid  (ref Horse), finish_position : int, finish_time_ms : int, status : smallint  (ResultStatus), confirmed_by : uuid  (ref Identity), confirmed_at : timestamptz, published_at : timestamptz
- **race_reports**: PK id : uuid, FK race_id : uuid -> races.id, referee_user_id : uuid  (ref Identity), summary : text, created_at : timestamptz
- **prizes**: PK id : uuid, FK tournament_id : uuid -> tournaments.id, FK race_id : uuid -> races.id, FK race_entry_id : uuid -> race_entries.id, horse_id : uuid  (ref Horse), owner_user_id : uuid  (ref Identity), rank : int, amount : numeric, currency : varchar, status : smallint  (PrizeStatus), awarded_at : timestamptz
- **tournament_standings**: PK id : uuid, FK tournament_id : uuid -> tournaments.id, FK jockey_id : uuid -> jockeys.id, horse_id : uuid  (ref Horse), points : int, wins : int, rank : int, updated_at : timestamptz

  Quan hệ trong service: tournaments → races; tracks → races; races → race_rounds; races → race_entries; jockeys → race_entries; races → jockey_invitations; jockeys → jockey_invitations; races → referee_assignments; race_entries → horse_inspections; races → violations; race_entries → violations; jockeys → violations; races → race_results; race_entries → race_results; jockeys → race_results; races → race_reports; tournaments → prizes; races → prizes; race_entries → prizes; tournaments → tournament_standings; jockeys → tournament_standings

## Prediction

- **prediction_configs**: PK id : uuid, race_id : uuid  (ref Racing), rules : varchar, reward_type : smallint  (RewardType), reward_value : numeric, prediction_deadline : timestamptz, is_active : bool, created_by : uuid  (ref Identity), created_at : timestamptz
- **predictions**: PK id : uuid, race_id : uuid  (ref Racing), spectator_user_id : uuid  (ref Identity), predicted_winner_horse_id : uuid  (ref Horse), status : smallint  (PredictionStatus), created_at : timestamptz, locked_at : timestamptz
- **prediction_rewards**: PK id : uuid, FK prediction_id : uuid -> predictions.id, spectator_user_id : uuid  (ref Identity), reward_type : smallint  (RewardType), amount : numeric, status : smallint  (RewardStatus), created_at : timestamptz

  Quan hệ trong service: predictions → prediction_rewards

## Ghi chú kiến trúc liên quan (xem ADR-0006, ADR-0007)

Mọi cột `(ref Identity)` / `(ref Horse)` / `(ref Racing)` ở trên là Guid trần, **không có FK xuyên service** (đúng ADR-0001). Hiện chỉ `jockeys.full_name` được cache lại qua integration event khi tạo - `horse_id`/`owner_user_id` ở Racing và Prediction thì không có tên cache, cũng không có gRPC nào để enrich. Đây là gap đang được thiết kế lại theo ADR-0006 (revised) - dùng gRPC Query để lấy tên khi cần, thay vì để trống hoặc bắt FE tự join.
